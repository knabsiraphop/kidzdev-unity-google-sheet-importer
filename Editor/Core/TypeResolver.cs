using System;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    static class TypeResolver
    {
        public static Type Resolve(string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName)) return null;

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = assembly.GetType(typeName, throwOnError: false);
                if (type != null) return type;
            }

            return null;
        }
    }
}
