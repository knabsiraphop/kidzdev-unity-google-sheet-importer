using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Example ScriptableObject container for a Google Sheet import.
///
/// Pick this as a config's <b>ScriptableObject Type Name</b> to write rows into a
/// <c>.asset</c> instead of JSON. The importer fills <see cref="entries"/> and infers the
/// row type (<see cref="DemoSheetData"/>) from it, so you don't need to set Json Type Name.
/// </summary>
[CreateAssetMenu(menuName = "KidzDev/Demo/DemoSheetDataTable", fileName = "DemoSheetDataTable")]
public class DemoSheetDataTable : ScriptableObject
{
    public List<DemoSheetData> entries;
}
