using System;

/// <summary>
/// Example row class for a Google Sheet import.
///
/// Sheet columns must match field names exactly (case-sensitive).
/// Mark the class [Serializable] so it shows up in the importer's type dropdown
/// and so JsonUtility can serialize it for JSON output.
///
/// In a GoogleSheetImporterSettings config:
///   Json Type Name → DemoSheetData          (for JSON output), or
///   ScriptableObject Type Name → DemoSheetDataTable  (for .asset output)
///   Output Path    → Data/DemoSheetData
/// </summary>
[Serializable]
public class DemoSheetData
{
    public string key;
    public string displayName;
    public int value;
    public float multiplier;
    public bool isEnabled;
    public string[] tags;
}
