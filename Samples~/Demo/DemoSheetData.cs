using System;

/// <summary>
/// Example data class for a Google Sheet import.
///
/// Sheet columns must match field names exactly (case-sensitive).
/// Mark the class [Serializable] so JsonUtility can serialize it.
///
/// In Settings → Configs, set:
///   Type Name  = "DemoSheetData"
///   Output Path = "Data/DemoSheetData"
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
