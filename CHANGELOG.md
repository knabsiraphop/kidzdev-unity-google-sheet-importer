# Changelog

All notable changes to this package are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-06-20

### Added

- `GoogleSheetImporterSettings` ScriptableObject — stores the API key and one `SheetImportConfig` entry per import target.
- `SheetImportConfig` — maps a row type and/or ScriptableObject type, a Google Spreadsheet ID, one or more tab names, and an output path.
- `GoogleSheetClient` — async fetch of a single spreadsheet tab via the Sheets API v4 (`UnityWebRequest`, cancellable, 30s timeout). Surfaces the API's JSON error message on failure instead of the bare HTTP status.
- `SheetResponse` — parses the API JSON response using `System.Text.Json`; handles nested `values` array.
- `SheetRowParser` — reflection-based row→object mapper; supports `string`, `int`, `float`, `bool`, `string[]`, `int[]` fields; numbers use invariant culture and `bool` accepts `true`/`yes`/`1`; silently skips ignored metadata columns (`Timestamp`, `Remark`, `Comment`, `Notes`, `ประทับเวลา`).
- `TypeResolver` — resolves a fully-qualified type name across all loaded assemblies.
- `JsonSheetWriter` — writes parsed rows as a JSON array (`JsonUtility.ToJson`) to `Assets/{outputPath}.json`.
- `ScriptableObjectSheetWriter` — creates/updates a `ScriptableObject` asset at `Assets/{outputPath}.asset`, filling its `List<T>`/`T[]` entries field. `DeriveRowType` infers the row type from that field, skipping incidental primitive collections.
- `ISheetWriter` — extensibility seam for additional output formats (CSV, binary tables, etc.).
- `TypeNameAttribute` + drawer — renders the row/ScriptableObject type-name fields as typo-free dropdowns of project types instead of free text.
- `GoogleSheetImporterWindow` — `Tools > Google Sheet Importer` EditorWindow with per-config JSON/ScriptableObject split buttons, **Load All** batch buttons, a cancellable progress bar, and post-import selection of the output assets.
- EditMode tests covering `SheetResponse`, `SheetRowParser`, `TypeResolver`, and `DeriveRowType`.
