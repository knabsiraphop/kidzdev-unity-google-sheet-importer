using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    /// <summary>
    /// Creates or updates a ScriptableObject asset from imported sheet rows.
    /// The ScriptableObject type must have a serialized field of type RowType[] or List&lt;RowType&gt;.
    /// Output: Assets/{outputPath}.asset
    /// </summary>
    public sealed class ScriptableObjectSheetWriter : ISheetWriter
    {
        readonly string _soTypeName;

        public ScriptableObjectSheetWriter(string soTypeName) => _soTypeName = soTypeName;

        public void Write(string outputPath, Type rowType, IReadOnlyList<object> rows)
        {
            var soType = TypeResolver.Resolve(_soTypeName);
            if (soType == null)
                throw new InvalidOperationException($"ScriptableObject type '{_soTypeName}' not found.");
            if (!soType.IsSubclassOf(typeof(ScriptableObject)))
                throw new InvalidOperationException($"'{_soTypeName}' must extend ScriptableObject.");

            var entriesField = FindEntriesField(soType, rowType);
            if (entriesField == null)
                throw new InvalidOperationException(
                    $"No field of type '{rowType.Name}[]' or 'List<{rowType.Name}>' found on '{_soTypeName}'. " +
                    "Add a public serialized field to hold the imported rows.");

            var assetPath = "Assets/" + outputPath + ".asset";
            var so = AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetPath);

            if (so == null)
            {
                so = ScriptableObject.CreateInstance(soType);
                var dir = Path.GetDirectoryName(assetPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                AssetDatabase.CreateAsset(so, assetPath);
            }

            SetEntries(so, entriesField, rowType, rows);

            EditorUtility.SetDirty(so);
            AssetDatabase.SaveAssets();
            EditorGUIUtility.PingObject(so);
        }

        static void SetEntries(ScriptableObject so, FieldInfo field, Type rowType, IReadOnlyList<object> rows)
        {
            if (field.FieldType.IsArray)
            {
                var arr = Array.CreateInstance(rowType, rows.Count);
                for (var i = 0; i < rows.Count; i++)
                    arr.SetValue(rows[i], i);
                field.SetValue(so, arr);
            }
            else
            {
                var list = (IList)Activator.CreateInstance(field.FieldType);
                foreach (var row in rows)
                    list.Add(row);
                field.SetValue(so, list);
            }
        }

        /// <summary>
        /// Infers the row type from the first <c>T[]</c> or <c>List&lt;T&gt;</c> field on the
        /// ScriptableObject whose element is a complex data type. Collections of primitives,
        /// strings, or enums are skipped so an incidental field like <c>List&lt;string&gt; tags</c>
        /// declared before the real entries field can't be mistaken for the row collection.
        /// </summary>
        public static Type DeriveRowType(Type soType)
        {
            foreach (var field in soType.GetFields(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                var elem = ElementTypeOf(field.FieldType);
                if (elem == null) continue;
                if (elem == typeof(string) || elem.IsPrimitive || elem.IsEnum) continue;
                return elem;
            }
            return null;
        }

        static Type ElementTypeOf(Type fieldType)
        {
            if (fieldType.IsArray && fieldType.GetArrayRank() == 1)
                return fieldType.GetElementType();
            if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>))
                return fieldType.GetGenericArguments()[0];
            return null;
        }

        static FieldInfo FindEntriesField(Type soType, Type rowType)
        {
            var listType = typeof(List<>).MakeGenericType(rowType);
            var arrayType = rowType.MakeArrayType();

            foreach (var field in soType.GetFields(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                var ft = field.FieldType;
                if (ft == arrayType || ft == listType)
                    return field;
            }
            return null;
        }
    }
}
