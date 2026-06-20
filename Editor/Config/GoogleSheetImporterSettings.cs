using System;
using UnityEngine;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    [CreateAssetMenu(menuName = "KidzDev/Google Sheet Importer/Settings", fileName = "GoogleSheetImporterSettings")]
    public sealed class GoogleSheetImporterSettings : ScriptableObject
    {
        [SerializeField] string _apiKey;
        [SerializeField] SheetImportConfig[] _configs = Array.Empty<SheetImportConfig>();

        public string ApiKey => _apiKey;
        public SheetImportConfig[] Configs => _configs;
    }
}
