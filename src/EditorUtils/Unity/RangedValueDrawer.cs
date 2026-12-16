#if UNITY_5_3_OR_NEWER && UNITY_EDITOR
using DCFApixels.DataMath.DisplayAttributes;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace DCFApixels.DataMath.Unity.Editors
{
    [CustomPropertyDrawer(typeof(intray1), true)]
    [CustomPropertyDrawer(typeof(ray1), true)]
    [CustomPropertyDrawer(typeof(intline1), true)]
    [CustomPropertyDrawer(typeof(line1), true)]
    public class RangedValueDrawer : PropertyDrawer
    {
        // EditorGUI.kSpacingSubLabel in Unity 6000.7.0a6, also used by MultiFloatField.
        private const float SPACING = 4f;
        private static readonly GUIContent[] RayLabels = { new GUIContent("src"), new GUIContent("dir") };
        private static readonly GUIContent[] LineLabels = { new GUIContent("a"), new GUIContent("b") };
        private static readonly GUIContent[] FromToLabels = { new GUIContent("from"), new GUIContent("to") };
        private static readonly GUIContent[] MinMaxLabels = { new GUIContent("min"), new GUIContent("max") };
        private static readonly GUIContent[] NoLabels = { GUIContent.none, GUIContent.none };

        private readonly int[] _ints = new int[2];
        private readonly float[] _floats = new float[2];
        private FieldInfo _field;
        private RangeValueDisplayModeAttribute _modeAttribute;
        private RangeValueDisplayMode Mode
        {
            get
            {
                if (_field != fieldInfo)
                {
                    _field = fieldInfo;
                    _modeAttribute = _field?.GetCustomAttribute<RangeValueDisplayModeAttribute>();
                }
                return _modeAttribute?.Mode ?? RangeValueDisplayMode.None;
            }
        }

        protected static GUIContent TmpLabel { get; } = new GUIContent();
        protected float Line => EditorGUIUtility.singleLineHeight;
        protected float Space => EditorGUIUtility.standardVerticalSpacing;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = EditorGUI.GetPropertyHeight(SerializedPropertyType.Vector2, label);
            if (Mode == RangeValueDisplayMode.Clamped && !EditorGUIUtility.wideMode)
                height += Line + Space;
            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // Array elements can share a drawer. Resolve children on the current property each time.
            using var first = property.FindPropertyRelative(nameof(ray1.src)) ?? property.FindPropertyRelative(nameof(line1.a));
            bool storesDirection = first != null && first.name == nameof(ray1.src);
            using var second = property.FindPropertyRelative(storesDirection ? nameof(ray1.dir) : nameof(line1.b));
            if (first == null || second == null)
            {
                EditorGUI.LabelField(position, label, new GUIContent("Unsupported range storage."));
                return;
            }

            using var scope = new EditorGUI.PropertyScope(position, label, property);
            label = scope.content;
            if (string.IsNullOrEmpty(label.tooltip) && !property.hasMultipleDifferentValues &&
                position.Contains(Event.current.mousePosition))
            {
                TmpLabel.text = label.text;
                TmpLabel.image = label.image;
                TmpLabel.tooltip = GetTooltip(first, second, storesDirection);
                label = TmpLabel;
            }

            var mode = Mode;
            if (mode == RangeValueDisplayMode.None || (mode == RangeValueDisplayMode.FromTo && !storesDirection))
            {
                var labels = mode == RangeValueDisplayMode.FromTo ? FromToLabels : storesDirection ? RayLabels : LineLabels;
                EditorGUI.MultiPropertyField(position, labels, first, label);
                return;
            }

            Rect field = DrawPrefix(position, label);
            using var indent = new EditorGUI.IndentLevelScope(-EditorGUI.indentLevel);
            // A computed endpoint depends on both stored values, which may differ per target.
            using var disabled = new EditorGUI.DisabledScope(property.hasMultipleDifferentValues);
            if (first.propertyType == SerializedPropertyType.Integer)
                DrawIntRange(field, first, second, storesDirection, mode);
            else
                DrawFloatRange(field, first, second, storesDirection, mode);
        }

        private static string GetTooltip(SerializedProperty first, SerializedProperty second, bool storesDirection)
        {
            if (first.propertyType == SerializedPropertyType.Integer)
                return storesDirection
                    ? new intray1(first.intValue, second.intValue).ToString()
                    : new intline1(first.intValue, second.intValue).ToString();

            return storesDirection
                ? new ray1(first.floatValue, second.floatValue).ToString()
                : new line1(first.floatValue, second.floatValue).ToString();
        }

        private Rect DrawPrefix(Rect position, GUIContent label)
        {
            position.height = Line;
            float height = EditorGUI.GetPropertyHeight(SerializedPropertyType.Vector2, label);
            if (height <= Line)
                return EditorGUI.PrefixLabel(position, label);

            EditorGUI.LabelField(position, label);
            position.y += height - Line;
            using (new EditorGUI.IndentLevelScope())
                return EditorGUI.IndentedRect(position);
        }

        private void DrawIntRange(Rect field, SerializedProperty first, SerializedProperty second,
            bool storesDirection, RangeValueDisplayMode mode)
        {
            int from = first.intValue;
            int to = storesDirection ? from + second.intValue : second.intValue;
            bool reversed = mode != RangeValueDisplayMode.FromTo && from > to;
            _ints[0] = reversed ? to : from;
            _ints[1] = reversed ? from : to;

            using var change = new EditorGUI.ChangeCheckScope();
            if (mode == RangeValueDisplayMode.Clamped && _modeAttribute is ClampedRangeAttribute limits)
            {
                int min = Mathf.CeilToInt(limits.Min);
                int max = Mathf.FloorToInt(limits.Max);
                if (min > max)
                {
                    EditorGUI.LabelField(field, "No integers within range.");
                    return;
                }
                float low = _ints[0], high = _ints[1];
                using (var slider = new EditorGUI.ChangeCheckScope())
                {
                    EditorGUI.MinMaxSlider(SliderRect(ref field), ref low, ref high, min, max);
                    if (slider.changed)
                    {
                        _ints[0] = Mathf.RoundToInt(low);
                        _ints[1] = Mathf.RoundToInt(high);
                    }
                }
                EditorGUI.MultiIntField(field, NoLabels, _ints);
                _ints[0] = Mathf.Clamp(_ints[0], min, max);
                _ints[1] = Mathf.Clamp(_ints[1], _ints[0], max);
            }
            else
            {
                var labels = DrawDirection(ref field, mode, ref reversed);
                EditorGUI.MultiIntField(field, labels, _ints);
            }

            if (!change.changed) return;
            from = reversed ? _ints[1] : _ints[0];
            to = reversed ? _ints[0] : _ints[1];
            first.intValue = from;
            second.intValue = storesDirection ? to - from : to;
        }

        private void DrawFloatRange(Rect field, SerializedProperty first, SerializedProperty second,
            bool storesDirection, RangeValueDisplayMode mode)
        {
            float from = first.floatValue;
            float to = storesDirection ? from + second.floatValue : second.floatValue;
            bool reversed = mode != RangeValueDisplayMode.FromTo && from > to;
            _floats[0] = reversed ? to : from;
            _floats[1] = reversed ? from : to;

            using var change = new EditorGUI.ChangeCheckScope();
            if (mode == RangeValueDisplayMode.Clamped && _modeAttribute is ClampedRangeAttribute limits)
            {
                EditorGUI.MinMaxSlider(SliderRect(ref field), ref _floats[0], ref _floats[1], limits.Min, limits.Max);
                EditorGUI.MultiFloatField(field, NoLabels, _floats);
                _floats[0] = Mathf.Clamp(_floats[0], limits.Min, limits.Max);
                _floats[1] = Mathf.Clamp(_floats[1], _floats[0], limits.Max);
            }
            else
            {
                var labels = DrawDirection(ref field, mode, ref reversed);
                EditorGUI.MultiFloatField(field, labels, _floats);
            }

            if (!change.changed) return;
            from = reversed ? _floats[1] : _floats[0];
            to = reversed ? _floats[0] : _floats[1];
            first.floatValue = from;
            second.floatValue = storesDirection ? to - from : to;
        }

        private Rect SliderRect(ref Rect field)
        {
            Rect slider = field;
            if (EditorGUIUtility.wideMode)
            {
                float width = Mathf.Min(EditorGUIUtility.fieldWidth, (field.width - 2 * SPACING) / 3);
                slider.xMax -= 2 * (width + SPACING);
                field.xMin = slider.xMax + SPACING;
            }
            else
            {
                field.y += Line + Space;
            }
            return slider;
        }

        private GUIContent[] DrawDirection(ref Rect field, RangeValueDisplayMode mode, ref bool reversed)
        {
            if (mode != RangeValueDisplayMode.MinMax) return FromToLabels;

            Rect button = field;
            button.width = Line;
            field.xMin = button.xMax + SPACING;
            if (GUI.Button(button, reversed ? "-" : "+", EditorStyles.miniButton))
            {
                EditorGUI.FocusTextInControl(null);
                reversed = !reversed;
                GUI.changed = true;
            }
            return MinMaxLabels;
        }
    }
}
#endif
