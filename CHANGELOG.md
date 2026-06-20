# Changelog

All notable changes to this package are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-06-20

### Added

- `GoogleSheetImporterSettings` ScriptableObject — stores the API key and one `SheetImportConfig` entry per import target.
- `SheetImportConfig` — maps a C# type, a Google Spreadsheet ID, one or more tab names, and an output path.
- `GoogleSheetClient` — async fetch of a single spreadsheet tab via the Sheets API v4 (`UnityWebRequest`, cancellable).
- `SheetResponse` — parses the API JSON response using `System.Text.Json`; handles nested `values` array.
- `SheetRowParser` — reflection-based row→object mapper; supports `string`, `int`, `float`, `bool`, `string[]`, `int[]` fields; silently skips ignored metadata columns (`Timestamp`, `Remark`, `Comment`, `Notes`).
- `TypeResolver` — resolves a fully-qualified type name across all loaded assemblies.
- `JsonSheetWriter` — writes parsed rows as a JSON array (`JsonUtility.ToJson`) to `Assets/{outputPath}.json`.
- `ISheetWriter` — extensibility seam for custom output formats (ScriptableObjects, CSV, etc.).
- `GoogleSheetImporterWindow` — `Tools > Google Sheet Importer` EditorWindow with per-config import buttons, progress bar, and cancel support.
