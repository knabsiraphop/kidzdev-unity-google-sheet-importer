# KidzDev Unity Google Sheet Importer

Editor tool for importing data from Google Sheets into Unity. Fetches rows via the Sheets API v4, maps columns to C# fields through reflection, and writes JSON files ready to load at runtime.

---

## Requirements

- Unity 6000.0+
- No external package dependencies

---

## Installation

Add via **Package Manager → Add package from git URL**:

```
https://github.com/knabsiraphop/kidzdev-unity-google-sheet-importer.git#v1.0.0
```

---

## Quick Start

### 1. Create a data class

```csharp
using System;

[Serializable]
public class NpcData
{
    public string id;
    public string displayName;
    public int level;
    public float speed;
    public string[] tags;
}
```

Column headers in the sheet must match field names exactly (case-sensitive).

### 2. Create a Settings asset

Right-click in the Project window → **Create → KidzDev → Google Sheet Importer → Settings**.

In the Inspector:
- **Api Key** — your Google Sheets API v4 key (public sheets only require a key, no OAuth).
- **Configs** — add one entry per import:
  - **Label** — button text shown in the importer window.
  - **Type Name** — fully-qualified C# class name (e.g. `MyNamespace.NpcData`).
  - **Sheet Id** — the long token from the Google Spreadsheet URL.
  - **Sheet Names** — one or more tab names. All tabs are merged into one output.
  - **Output Path** — path relative to `Assets/` without extension (e.g. `Data/NpcData`).

### 3. Open the importer window

**Tools → Google Sheet Importer**

Assign your Settings asset (or click **Auto-Find**), then click any import button. A cancelable progress bar tracks each tab fetch. The output file is written to `Assets/{outputPath}.json` and immediately imported into the AssetDatabase.

---

## Sheet Format

| id       | displayName | level | speed | tags         |
|----------|-------------|-------|-------|--------------|
| npc_001  | Guard       | 5     | 3.5   | [enemy,idle] |
| npc_002  | Merchant    | 1     | 0     | [friendly]   |

- **Row 0** — header (field names).
- **Rows 1+** — data.
- Columns named `Timestamp`, `Remark`, `Comment`, or `Notes` are silently skipped.

### Supported field types

| C# type    | Sheet value example      |
|------------|--------------------------|
| `string`   | `Hello world`            |
| `int`      | `42`                     |
| `float`    | `3.14`                   |
| `bool`     | `true` or `1`            |
| `string[]` | `[a,b,c]` or `a,b,c`    |
| `int[]`    | `[1,2,3]` or `1,2,3`    |

---

## Custom output format

Implement `ISheetWriter` to produce any format (ScriptableObjects, CSV, etc.):

```csharp
using System;
using System.Collections.Generic;
using KidzDev.Unity.GoogleSheetImporter.Editor;

public sealed class MyScriptableObjectWriter : ISheetWriter
{
    public void Write(string outputPath, Type rowType, IReadOnlyList<object> rows)
    {
        // create / update ScriptableObject assets here
    }
}
```

Then call it directly in an editor script instead of using the built-in window flow.

---

## API Key

Google Sheets API v4 requires an API key for public spreadsheets. Obtain one from the [Google Cloud Console](https://console.cloud.google.com/), enable the **Google Sheets API**, and generate a key with HTTP referrer restriction set to `*` (or locked to your build machine).

Do **not** commit the API key to source control. Store it only in the Settings asset, which should be excluded from your repo via `.gitignore`.

---

## License

MIT — see [LICENSE.md](LICENSE.md).
