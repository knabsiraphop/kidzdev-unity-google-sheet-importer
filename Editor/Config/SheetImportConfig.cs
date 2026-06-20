using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    public enum OutputFormat { Json, ScriptableObject }

    [Serializable]
    public sealed class SheetImportConfig
    {
        [Header("Sheet")]
        [Tooltip("Button label shown in the importer window.")]
        [SerializeField] string _label;

        [Tooltip("Google Spreadsheet ID — the long token in the sheet URL.")]
        [SerializeField] string _sheetId;

        [Tooltip("Tab names within the spreadsheet. All tabs are fetched and merged into one output.")]
        [SerializeField] string[] _sheetNames = Array.Empty<string>();

        [Header("JSON")]
        [Tooltip("Serializable C# type used to map sheet columns to fields. Pick from the dropdown.")]
        [FormerlySerializedAs("_typeName")]
        [TypeName(TypeNameKind.DataRow)]
        [SerializeField] string _jsonTypeName;

        [Header("ScriptableObject")]
        [Tooltip("ScriptableObject type to create/update. Must have a serialized field of type RowType[] or List<RowType>.")]
        [TypeName(TypeNameKind.ScriptableObject)]
        [SerializeField] string _scriptableObjectTypeName;

        [Header("Output")]
        [Tooltip("Output path relative to Assets/ without extension (e.g. 'Data/NpcData').")]
        [SerializeField] string _outputPath;

        public string Label                    => string.IsNullOrEmpty(_label) ? _jsonTypeName : _label;
        public string JsonTypeName             => _jsonTypeName;
        public string SheetId                  => _sheetId;
        public string[] SheetNames             => _sheetNames;
        public string OutputPath               => _outputPath;
        public string ScriptableObjectTypeName => _scriptableObjectTypeName;
    }
}
