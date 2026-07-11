# KidzDev Unity Google Sheet Importer

Editor tool for importing data from Google Sheets into Unity. Fetches rows via the Sheets API v4, maps columns to C# fields through reflection, and writes the result as a **JSON file** or a **ScriptableObject asset** — your choice, per import.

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

> **For ScriptableObject output**, also create a container with a `List<T>` or `T[]` field of your row type:
>
> ```csharp
> using System.Collections.Generic;
> using UnityEngine;
>
> [CreateAssetMenu(menuName = "Game/NpcTable")]
> public class NpcTable : ScriptableObject
> {
>     public List<NpcData> entries;
> }
> ```

### 2. Create a Settings asset

Right-click in the Project window → **Create → KidzDev → Google Sheet Importer → Settings**.

![Settings Inspector](Documentation~/settings-inspector.png)

In the Inspector:
- **Api Key** — your Google Sheets API v4 key (public sheets only require a key, no OAuth).
- **Configs** — add one entry per import:
  - **Label** — button text shown in the importer window.
  - **Sheet Id** — the long token from the Google Spreadsheet URL.
  - **Sheet Names** — one or more tab names. All tabs are merged into one output.
  - **Json Type Name** — the row class, **picked from a dropdown** of serializable project types. Required for JSON output.
  - **ScriptableObject Type Name** — the container class, picked from a dropdown of `ScriptableObject` types. Required for ScriptableObject output. The row type is derived automatically from its `List<T>`/`T[]` field, so you don't have to fill in **Json Type Name** for ScriptableObject-only configs.
  - **Output Path** — path relative to `Assets/` without extension (e.g. `Data/NpcData`).

### 3. Open the importer window

**Tools → Google Sheet Importer**

![Importer Window](Documentation~/importer-window.png)

Assign your Settings asset (or click **Auto-Find**). Each config gets two buttons — **JSON** and **ScriptableObject** — plus **Load All as JSON** / **Load All as ScriptableObject** at the top to run every config at once. A cancelable progress bar tracks each tab fetch.

Output is written to `Assets/{outputPath}.json` (JSON) or `Assets/{outputPath}.asset` (ScriptableObject), imported into the AssetDatabase, and selected in the Project window when the import finishes. **Load All** skips any config missing the type name required for the chosen format.

---

## Sheet Format

| id       | displayName | level | speed | tags         |
|----------|-------------|-------|-------|--------------|
| npc_001  | Guard       | 5     | 3.5   | [enemy,idle] |
| npc_002  | Merchant    | 1     | 0     | [friendly]   |

- **Row 0** — header (field names).
- **Rows 1+** — data.
- Columns named `Timestamp`, `Remark`, `Comment`, `Notes`, or `ประทับเวลา` are silently skipped.
- `bool` accepts `true` / `yes` / `1` (case-insensitive); anything else is `false`. Numbers are parsed with invariant culture (use `.` as the decimal separator).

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

JSON (`JsonSheetWriter`) and ScriptableObject (`ScriptableObjectSheetWriter`) output ship in the box. To add another format (CSV, a binary table, etc.), implement `ISheetWriter`:

```csharp
using System;
using System.Collections.Generic;
using KidzDev.Unity.GoogleSheetImporter.Editor;

public sealed class CsvSheetWriter : ISheetWriter
{
    public void Write(string outputPath, Type rowType, IReadOnlyList<object> rows)
    {
        // serialize rows to Assets/{outputPath}.csv here
    }
}
```

Then call it directly in an editor script instead of using the built-in window flow.

---

## API Key

Google Sheets API v4 requires an API key to read public spreadsheets (no OAuth or login needed).

### Steps to get one

1. Go to the [Google Cloud Console](https://console.cloud.google.com/) and sign in with your Google account.
2. Create a new project (or select an existing one) from the top dropdown.
3. Open the left menu → **APIs & Services → Library**.
4. Search for **Google Sheets API** and click **Enable**.
5. Go to **APIs & Services → Credentials** → **Create Credentials → API key**.
6. Copy the generated key and paste it into the **Api Key** field of your `GoogleSheetImporterSettings` asset.

> **Optional but recommended:** click **Edit API key** → under *API restrictions*, select **Restrict key → Google Sheets API** so the key can't be used for anything else if it leaks.

### Make your sheet public

An API key only works on sheets shared publicly. In Google Sheets:

**Share → General access → Anyone with the link → Viewer**

### Keep your key safe

Do **not** commit the API key to source control. The Settings asset should be listed in your `.gitignore`:

```
Assets/Settings/GoogleSheetImporterSettings.asset
```

If the key is ever exposed, revoke it immediately in the [Google Cloud Console → Credentials](https://console.cloud.google.com/apis/credentials) and generate a new one.

---

## Authorship

Built with [Claude Code](https://claude.com/claude-code), Anthropic's AI coding agent: the design, direction, and review are human ([@knabsiraphop](https://github.com/knabsiraphop)); most of the implementation code was written by Claude under that direction. All code is original — nothing copied from or bundled with third-party sources.

## License

MIT — see [LICENSE.md](LICENSE.md).
