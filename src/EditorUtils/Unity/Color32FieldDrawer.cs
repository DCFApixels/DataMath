#if UNITY_5_3_OR_NEWER && UNITY_EDITOR
using DCFApixels.DataMath.DisplayAttributes;
using UnityEditor;
using UnityEngine;

namespace DCFApixels.DataMath.Unity.Editors
{
    [CustomPropertyDrawer(typeof(Color32FieldAttribute))]
    public class Color32FieldDrawer : VectorFieldDrawerBase<Color32FieldAttribute>
    {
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
            if (FieldCount < 3)
            {
                EditorGUI.LabelField(position, "ERROR");
                return;
            }


            bool x = true;
            int depth = property.depth;
            Color color = new Color(0, 0, 0, 1);

            using var propertyClone = property.Copy();
            var i = 0;
            while (property.NextVisible(x))
            {
                if (property.depth <= depth || i >= 4) { break; }

                color[i] = ReadPropFloat(property) / byte.MaxValue;

                x = false;
                i++;
            }

            EditorGUI.BeginChangeCheck();
            color = EditorGUI.ColorField(position, GUIContent.none, color, true, i == 4, false);

            if (EditorGUI.EndChangeCheck())
            {
                x = true;
                depth = propertyClone.depth;
                i = 0;
                while (propertyClone.NextVisible(x))
                {
                    if (propertyClone.depth <= depth || i >= 4) { break; }

                    WritePropFloat(propertyClone, ColorUtility.ToByte(color[i]));

                    x = false;
                    i++;
                }
            }
        }
    }
}
#endif