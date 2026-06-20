using System;
using UnityEngine;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    [Serializable]
    public sealed class SheetImportConfig
    {
        [Tooltip("Button label shown in the importer window.")]
        [SerializeField] string _label;

        [Tooltip("Fully-qualified C# type name used to map sheet columns to fields (e.g. 'MyNamespace.NpcData').")]
        [SerializeField] string _typeName;

        [Tooltip("Google Spreadsheet ID — the long token in the sheet URL.")]
        [SerializeField] string _sheetId;

        [Tooltip("Tab names within the spreadsheet. All tabs are fetched and merged into one output.")]
        [SerializeField] string[] _sheetNames = Array.Empty<string>();

        [Tooltip("Output path relative to Assets/ without extension (e.g. 'Data/NpcData' → Assets/Data/NpcData.json).")]
        [SerializeField] string _outputPath;

        public string Label      => string.IsNullOrEmpty(_label) ? _typeName : _label;
        public string TypeName   => _typeName;
        public string SheetId    => _sheetId;
        public string[] SheetNames => _sheetNames;
        public string OutputPath => _outputPath;
    }
}
