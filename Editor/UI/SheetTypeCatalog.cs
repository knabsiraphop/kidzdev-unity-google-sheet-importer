using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    /// <summary>
    /// Caches the project's pickable row and ScriptableObject types for the type-name dropdowns.
    /// Built-in Unity/system assemblies and this package's own types are excluded so the menus
    /// only show types worth importing into.
    /// </summary>
    static class SheetTypeCatalog
    {
        static readonly string[] SkippedAssemblyPrefixes =
        {
            "Unity", "System", "mscorlib", "netstandard", "Mono",
            "nunit", "Microsoft", "JetBrains", "ExCSS", "Bee."
        };

        const string PackageNamespace = "KidzDev.Unity.GoogleSheetImporter";

        static List<Type> _dataRows;
        static List<Type> _scriptableObjects;

        public static IReadOnlyList<Type> DataRowTypes => _dataRows ??= Collect(IsDataRow);
        public static IReadOnlyList<Type> ScriptableObjectTypes => _scriptableObjects ??= Collect(IsScriptableObject);

        /// <summary>Drops the caches so the next access re-scans (e.g. after a domain reload).</summary>
        public static void Refresh()
        {
            _dataRows = null;
            _scriptableObjects = null;
        }

        static List<Type> Collect(Func<Type, bool> predicate)
        {
            var result = new List<Type>();
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (IsSkipped(assembly.GetName().Name)) continue;

                Type[] types;
                try { types = assembly.GetTypes(); }
                catch (ReflectionTypeLoadException ex) { types = ex.Types; }

                foreach (var t in types)
                {
                    if (t == null || IsPackageType(t)) continue;
                    if (predicate(t)) result.Add(t);
                }
            }

            result.Sort((a, b) => string.CompareOrdinal(a.FullName, b.FullName));
            return result;
        }

        static bool IsDataRow(Type t) =>
            t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition &&
            !typeof(UnityEngine.Object).IsAssignableFrom(t) &&
            t.IsDefined(typeof(SerializableAttribute), false);

        static bool IsScriptableObject(Type t) =>
            !t.IsAbstract && !t.IsGenericTypeDefinition &&
            typeof(ScriptableObject).IsAssignableFrom(t) &&
            t != typeof(ScriptableObject) &&
            !typeof(UnityEditor.EditorWindow).IsAssignableFrom(t) &&
            !typeof(UnityEditor.Editor).IsAssignableFrom(t);

        static bool IsPackageType(Type t) =>
            t.Namespace != null && t.Namespace.StartsWith(PackageNamespace, StringComparison.Ordinal);

        static bool IsSkipped(string assemblyName)
        {
            foreach (var prefix in SkippedAssemblyPrefixes)
                if (assemblyName.StartsWith(prefix, StringComparison.Ordinal))
                    return true;
            return false;
        }
    }
}
