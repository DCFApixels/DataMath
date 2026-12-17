#if UNITY_5_3_OR_NEWER && UNITY_EDITOR
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace DCFApixels.DataMath.Unity.Editors
{
    public abstract class VectorFieldDrawerBase<TAttribute> : PropertyDrawer
    {
        private FieldInfo _field;
        private string _type;

        protected static GUIContent TmpLabel { get; } = new GUIContent();
        protected float Line => EditorGUIUtility.singleLineHeight;
        protected float Space => EditorGUIUtility.standardVerticalSpacing;
        protected bool Error { get; private set; }
        protected int FieldCount { get; private set; }
        protected abstract bool IsHideDefaultDraw { get; }
        protected virtual bool IsCompound => false;
        protected bool IsAttribute => attribute != null;
        protected TAttribute Attribute => attribute is TAttribute value ? value : default;

        protected virtual void OnInit(FieldInfo fieldInfo, SerializedProperty property) { }

        private void Init(SerializedProperty property)
        {
            if (_field == fieldInfo && _type == property.type) return;
            FieldCount = 0;
            Error = false;
            using var child = property.Copy();
            int depth = property.depth;
            while (child.NextVisible(FieldCount == 0) && child.depth > depth)
            {
                if (++FieldCount > 4 || child.hasVisibleChildren)
                {
                    Error = true;
                    break;
                }
            }
            Error |= FieldCount == 0;
            _field = fieldInfo;
            _type = property.type;
            if (!Error) OnInit(fieldInfo, property);
        }

        // DataMath.quat stores a nested float4. Other vector types expose their components directly.
        private static SerializedProperty Components(SerializedProperty property)
        {
            if (property.type == nameof(quat))
                return property.FindPropertyRelative(nameof(quat.value)) ?? property.Copy();
            return property.Copy();
        }

        private float HeaderHeight(GUIContent label)
        {
            return IsCompound ? EditorGUI.GetPropertyHeight(SerializedPropertyType.Vector4, label) : Line;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            using var data = Components(property);
            Init(data);
            if (Error) return Line;
            return HeaderHeight(label) + (!IsHideDefaultDraw && property.isExpanded ? FieldCount * (Line + Space) : 0f);
        }

        public sealed override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            using var data = Components(property);
            Init(data);
            using var scope = new EditorGUI.PropertyScope(position, label, property);
            label = scope.content;
            if (Error)
            {
                EditorGUI.LabelField(position, label, new GUIContent("Expected 1–4 scalar fields."));
                return;
            }

            float header = HeaderHeight(label);
            position.height = header;
            if (DrawNativeField(position, data, label)) return;

            position.height = Line;
            Rect field;
            if (header > Line)
            {
                if (IsHideDefaultDraw) EditorGUI.LabelField(position, label);
                else property.isExpanded = EditorGUI.Foldout(position, property.isExpanded, label);
                position.y += header - Line;
                using (new EditorGUI.IndentLevelScope())
                    field = EditorGUI.IndentedRect(position);
            }
            else if (IsHideDefaultDraw)
            {
                field = EditorGUI.PrefixLabel(position, label);
            }
            else
            {
                Rect foldout = position;
                foldout.width = EditorGUIUtility.labelWidth;
                property.isExpanded = EditorGUI.Foldout(foldout, property.isExpanded, label);
                field = position;
                field.xMin = foldout.xMax;
            }

            if (!IsHideDefaultDraw && property.isExpanded)
            {
                using var child = data.Copy();
                using var deeper = new EditorGUI.IndentLevelScope();
                for (int i = 0; i < FieldCount && child.NextVisible(i == 0); i++)
                {
                    position.y += Line + Space;
                    EditorGUI.PropertyField(position, child, true);
                }
            }

            using var indent = new EditorGUI.IndentLevelScope(-EditorGUI.indentLevel);
            DrawLine(field, data, label);
        }

        protected virtual bool DrawNativeField(Rect position, SerializedProperty property, GUIContent label) => false;
        protected abstract void DrawLine(Rect position, SerializedProperty property, GUIContent label);

        #region RW Float
        protected float ReadPropFloat(SerializedProperty _property)
        {
            switch (_property.propertyType)
            {
                case SerializedPropertyType.Integer:
                    return _property.longValue;
                case SerializedPropertyType.Boolean:
                    return _property.boolValue ? 1 : 0;
                case SerializedPropertyType.Float:
                    return _property.floatValue;
                case SerializedPropertyType.String:
                    return float.Parse(_property.stringValue);
                case SerializedPropertyType.LayerMask:
                    return _property.intValue;
                case SerializedPropertyType.Enum:
                    return _property.enumValueFlag;
                default:
                    return 0f;
            }
        }
        protected void WritePropFloat(SerializedProperty _property, float _v)
        {
            switch (_property.propertyType)
            {
                case SerializedPropertyType.Integer:
                    _property.longValue = (long)_v;
                    return;
                case SerializedPropertyType.Boolean:
                    _property.boolValue = _v != 0;
                    return;
                case SerializedPropertyType.Float:
                    _property.floatValue = _v;
                    return;
                case SerializedPropertyType.String:
                    _property.stringValue = _v.ToString();
                    return;
                case SerializedPropertyType.LayerMask:
                    _property.intValue = (int)_v;
                    return;
                case SerializedPropertyType.Enum:
                    _property.enumValueFlag = (int)_v;
                    return;
                default:
                    return;
            }
        }
        #endregion
    }
}
#endif