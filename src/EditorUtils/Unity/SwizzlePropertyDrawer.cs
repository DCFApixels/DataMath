#if UNITY_5_3_OR_NEWER && UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace DCFApixels.DataMath.Unity.Editors
{
    [CustomPropertyDrawer(typeof(Swizzle))]
    public sealed class SwizzleFieldDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            using var scope = new EditorGUI.PropertyScope(position, label, property);
            // Swizzle is a sparse bit pattern, not an ordinal enum index.
            var current = (Swizzle)property.intValue;
            using var change = new EditorGUI.ChangeCheckScope();
            string text = EditorGUI.DelayedTextField(position, scope.content, current.ToString());
            if (change.changed && SwizzleUtility.TryParse(text, out var result))
                property.intValue = (int)result;
        }
    }
}
#endif