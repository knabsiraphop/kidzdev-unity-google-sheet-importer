using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    /// <summary>
    /// Writes imported rows as a JSON array using JsonUtility.
    /// The row type must be marked [Serializable].
    /// Output: Assets/{outputPath}.json
    /// </summary>
    public sealed class JsonSheetWriter : ISheetWriter
    {
        public void Write(string outputPath, Type rowType, IReadOnlyList<object> rows)
        {
            var relativePath = outputPath + ".json";
            var fullPath = Path.Combine(Application.dataPath, relativePath);

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            var sb = new StringBuilder("[");
            for (var i = 0; i < rows.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(JsonUtility.ToJson(rows[i]));
            }
            sb.Append(']');

            File.WriteAllText(fullPath, sb.ToString(), Encoding.UTF8);
            AssetDatabase.ImportAsset("Assets/" + relativePath, ImportAssetOptions.ForceUpdate);
        }
    }
}
