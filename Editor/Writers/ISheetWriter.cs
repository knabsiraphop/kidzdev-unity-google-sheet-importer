using System;
using System.Collections.Generic;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    /// <summary>
    /// Writes parsed sheet rows to a Unity asset or file.
    /// Implement this interface to add custom output formats.
    /// </summary>
    public interface ISheetWriter
    {
        /// <param name="outputPath">Path relative to Assets/ without extension (e.g. "Data/NpcData").</param>
        /// <param name="rowType">The C# type each row was parsed into.</param>
        /// <param name="rows">All merged rows from all requested tabs.</param>
        void Write(string outputPath, Type rowType, IReadOnlyList<object> rows);
    }
}
