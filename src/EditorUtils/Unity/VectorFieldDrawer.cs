#if UNITY_5_3_OR_NEWER && UNITY_EDITOR
using DCFApixels.DataMath.DisplayAttributes;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace DCFApixels.DataMath.Unity.Editors
{
    [CustomPropertyDrawer(typeof(VectorFieldAttribute))]
    public class VectorFieldDrawer : VectorFieldDrawerBase<VectorFieldAttribute>
    {
        // EditorGUI.kSpacingSubLabel, Unity 6000.0 and 6000.7.
        private const float Spacing = 4f;
        private GUIContent[] _labels;
        private GUIContent[][] _singleLabels;
        private string[] _names;
        private Swizzle _swizzle;
        private int _length;

        protected override bool IsHideDefaultDraw => !IsAttribute || !Attribute.IsShowDefaultDraw;
        protected override bool IsCompound => true;

        protected override void OnInit(FieldInfo fieldInfo, SerializedProperty property)
        {
            _labels = new GUIContent[FieldCount];
            _singleLabels = new GUIContent[FieldCount][];
            _names = new string[FieldCount];
            using var child = property.Copy();
            for (int i = 0; i < FieldCount; i++)
            {
                child.NextVisible(i == 0);
                _names[i] = child.name;
                _labels[i] = new GUIContent(child.displayName, child.tooltip);
                _singleLabels[i] = new[] { _labels[i] };
            }
            string text = Attribute?.Swizzle;
            _length = SwizzleUtility.TryParse(text, out _swizzle) ? text.Length : 0;
        }

        protected override bool DrawNativeField(Rect position, SerializedProperty property, GUIContent label)
        {
            if (!IsHideDefaultDraw || _length != 0) return false;
            property.NextVisible(true);
            EditorGUI.MultiPropertyField(position, _labels, property, label);
            return true;
        }

        protected override void DrawLine(Rect position, SerializedProperty property, GUIContent label)
        {
            if (_length == 0)
            {
                property.NextVisible(true);
                EditorGUI.MultiPropertyField(position, _labels, property);
                return;
            }

            position.width = (position.width - Spacing * (_length - 1)) / _length;
            for (int i = 0; i < _length; i++)
            {
                int index = (((int)_swizzle >> (i * 3)) & 7) - 1;
                if ((uint)index < (uint)FieldCount)
                {
                    using var component = property.FindPropertyRelative(_names[index]);
                    EditorGUI.MultiPropertyField(position, _singleLabels[index], component);
                }
                position.x += position.width + Spacing;
            }
        }
    }
}
#endif
