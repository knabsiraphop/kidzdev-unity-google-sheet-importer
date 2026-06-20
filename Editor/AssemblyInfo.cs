using System.Runtime.CompilerServices;

// Lets the EditMode test assembly reach internal helpers (SheetRowParser, SheetResponse, TypeResolver).
[assembly: InternalsVisibleTo("KidzDev.Unity.GoogleSheetImporter.Editor.Tests")]
