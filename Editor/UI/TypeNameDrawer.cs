using UnityEditor;
using UnityEngine;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    /// <summary>
    /// Draws a <see cref="TypeNameAttribute"/> string field as a dropdown of project types,
    /// grouped by namespace. The stored value is the selected type's fully-qualified name.
    /// </summary>
    [CustomPropertyDrawer(typeof(TypeNameAttribute))]
    sealed class TypeNameDrawer : PropertyDrawer
    {
        const string NoneLabel = "(None)";

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.String)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }

            EditorGUI.BeginProperty(position, label, property);

            var controlRect = EditorGUI.PrefixLabel(position, label);
            var current = property.stringValue;
            var buttonText = string.IsNullOrEmpty(current) ? NoneLabel : current;

            if (EditorGUI.DropdownButton(controlRect, new GUIContent(buttonText, current), FocusType.Keyboard))
                ShowMenu(controlRect, property, ((TypeNameAttribute)attribute).Kind, current);

            EditorGUI.EndProperty();
        }

        static void ShowMenu(Rect rect, SerializedProperty property, TypeNameKind kind, string current)
        {
            var types = kind == TypeNameKind.ScriptableObject
                ? SheetTypeCatalog.ScriptableObjectTypes
                : SheetTypeCatalog.DataRowTypes;

            var so = property.serializedObject;
            var path = property.propertyPath;

            var menu = new GenericMenu();
            menu.AddItem(new GUIContent(NoneLabel), string.IsNullOrEmpty(current), () => Apply(so, path, string.Empty));
            menu.AddSeparator(string.Empty);

            foreach (var type in types)
            {
                var full = type.FullName;
                var menuPath = full.Replace('.', '/').Replace('+', '/');
                menu.AddItem(new GUIContent(menuPath), full == current, () => Apply(so, path, full));
            }

            menu.DropDown(rect);
        }

        static void Apply(SerializedObject so, string path, string value)
        {
            so.Update();
            var property = so.FindProperty(path);
            if (property == null) return;
            property.stringValue = value;
            so.ApplyModifiedProperties();
        }
    }
}
