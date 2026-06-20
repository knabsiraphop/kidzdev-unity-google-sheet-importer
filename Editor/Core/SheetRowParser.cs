using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    static class SheetRowParser
    {
        static readonly HashSet<string> IgnoredColumns = new(StringComparer.OrdinalIgnoreCase)
        {
            "Timestamp", "Remark", "Comment", "Notes", "ประทับเวลา"
        };

        public static List<object> Parse(Type type, SheetResponse response)
        {
            var rows = response.Values;
            if (rows == null || rows.Count < 2)
                return new List<object>();

            var headers = rows[0];
            var fieldMap = BuildFieldMap(type, headers);
            var result = new List<object>(rows.Count - 1);

            for (var r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                var instance = Activator.CreateInstance(type);

                foreach (var (col, field) in fieldMap)
                {
                    var cell = col < row.Count ? row[col] : string.Empty;
                    SetField(instance, field, cell);
                }

                result.Add(instance);
            }

            return result;
        }

        static Dictionary<int, FieldInfo> BuildFieldMap(Type type, List<string> headers)
        {
            var map = new Dictionary<int, FieldInfo>();
            for (var i = 0; i < headers.Count; i++)
            {
                var header = headers[i];
                if (string.IsNullOrWhiteSpace(header) || IgnoredColumns.Contains(header))
                    continue;

                var field = type.GetField(header,
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                if (field == null)
                    Debug.LogWarning($"[GoogleSheetImporter] No field '{header}' on {type.Name} — column skipped.");
                else
                    map[i] = field;
            }
            return map;
        }

        static void SetField(object instance, FieldInfo field, string cell)
        {
            var ft = field.FieldType;

            if      (ft == typeof(string))   field.SetValue(instance, cell);
            else if (ft == typeof(int))      { int.TryParse(cell, out var v); field.SetValue(instance, v); }
            else if (ft == typeof(float))    { float.TryParse(cell, NumberStyles.Float, CultureInfo.InvariantCulture, out var v); field.SetValue(instance, v); }
            else if (ft == typeof(bool))     field.SetValue(instance, cell.Equals("true", StringComparison.OrdinalIgnoreCase) || cell == "1");
            else if (ft == typeof(string[])) field.SetValue(instance, SplitArray(cell));
            else if (ft == typeof(int[]))    field.SetValue(instance, ParseIntArray(cell));
            else Debug.LogWarning($"[GoogleSheetImporter] Unsupported field type '{ft.Name}' on '{field.Name}' — skipped.");
        }

        static string[] SplitArray(string cell)
        {
            if (string.IsNullOrWhiteSpace(cell)) return Array.Empty<string>();
            var raw = cell.Trim();
            if (raw.Length >= 2 && raw[0] == '[' && raw[^1] == ']')
                raw = raw[1..^1];
            return raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        }

        static int[] ParseIntArray(string cell)
        {
            var parts = SplitArray(cell);
            var result = new int[parts.Length];
            for (var i = 0; i < parts.Length; i++)
                int.TryParse(parts[i], out result[i]);
            return result;
        }
    }
}
