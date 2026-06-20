using UnityEngine;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    /// <summary>Which kind of type a <see cref="TypeNameAttribute"/> field should offer in its picker.</summary>
    public enum TypeNameKind
    {
        /// <summary>A plain <c>[Serializable]</c> class used to map sheet rows.</summary>
        DataRow,

        /// <summary>A <see cref="ScriptableObject"/> subclass used as an output container.</summary>
        ScriptableObject
    }

    /// <summary>
    /// Renders a string field as a typo-free dropdown of project types instead of free text.
    /// Drawn by <c>TypeNameDrawer</c>; the stored value remains the fully-qualified type name.
    /// </summary>
    public sealed class TypeNameAttribute : PropertyAttribute
    {
        public TypeNameKind Kind { get; }

        public TypeNameAttribute(TypeNameKind kind) => Kind = kind;
    }
}
