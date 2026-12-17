#if UNITY_5_3_OR_NEWER && UNITY_EDITOR
using DCFApixels.DataMath.DisplayAttributes;
using UnityEditor;
using UnityEngine;

namespace DCFApixels.DataMath.Unity.Editors
{
    [CustomPropertyDrawer(typeof(EulerFieldAttribute))]
    public class EulerFieldDrawer : VectorFieldDrawerBase<EulerFieldAttribute>
    {
        protected override bool IsCompound => true;
        protected override bool IsHideDefaultDraw
        {
            get
            {
                if (!IsAttribute) { return true; }
                return !Attribute.IsShowDefaultDraw;
            }
        }
        protected override void DrawLine(Rect position, SerializedProperty property, GUIContent label)
        {
            if (FieldCount != 4)
            {
                EditorGUI.LabelField(position, "ERROR");
                return;
            }


            bool x = true;
            int depth = property.depth;
            Quaternion quat = default;

            using var propertyClone = property.Copy();
            var i = 0;
            while (property.NextVisible(x))
            {
                if (property.depth <= depth || i >= 4) { break; }

                quat[i] = ReadPropFloat(property);

                x = false;
                i++;
            }

            Vector3 euler = quat.eulerAngles;

            EditorGUI.BeginChangeCheck();
            euler = EditorGUI.Vector3Field(position, GUIContent.none, euler);

            if (EditorGUI.EndChangeCheck())
            {
                quat.eulerAngles = euler;
                x = true;
                depth = propertyClone.depth;
                i = 0;
                while (propertyClone.NextVisible(x))
                {
                    if (propertyClone.depth <= depth || i >= 4) { break; }

                    WritePropFloat(propertyClone, quat[i]);

                    x = false;
                    i++;
                }
            }
        }
    }
}
#endif