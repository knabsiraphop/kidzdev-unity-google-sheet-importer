# Demo — your first import

This sample ships two example types:

- **`DemoSheetData`** — a `[Serializable]` row class (one object per sheet row).
- **`DemoSheetDataTable`** — a `ScriptableObject` container with `List<DemoSheetData> entries`.

Use them to import either a **JSON file** or a **ScriptableObject asset** from a Google Sheet.

---

## 1. Get a Google Sheets API key

1. In the [Google Cloud Console](https://console.cloud.google.com/), create (or pick) a project.
2. Enable the **Google Sheets API**.
3. Create an **API key** under *Credentials*.

The sheet you import from must be **shared as "Anyone with the link → Viewer"** — an API key only reads public sheets (no OAuth).

## 2. Prepare the sheet

Lay the tab out with headers in row 0 that match the field names exactly (case-sensitive):

| key     | displayName | value | multiplier | isEnabled | tags        |
|---------|-------------|-------|------------|-----------|-------------|
| potion  | Health Potion | 50  | 1.0        | true      | [item,heal] |
| sword   | Iron Sword    | 120 | 1.5        | yes       | [item,weapon] |

- `bool` accepts `true` / `yes` / `1`.
- Arrays accept `[a,b,c]` or `a,b,c`.
- Columns named `Timestamp`, `Remark`, `Comment`, `Notes`, or `ประทับเวลา` are skipped.

Grab the **Sheet ID** from the URL: `https://docs.google.com/spreadsheets/d/`**`<SHEET_ID>`**`/edit`.

## 3. Create the Settings asset

Project window → right-click → **Create → KidzDev → Google Sheet Importer → Settings**.

In the Inspector:

- **Api Key** — paste your key.
- **Configs** → add one entry:
  - **Label** — e.g. `Items`.
  - **Sheet Id** — the ID from step 2.
  - **Sheet Names** — your tab name(s), e.g. `Sheet1`. Multiple tabs are merged into one output.
  - **Json Type Name** — click the dropdown, pick **`DemoSheetData`** *(needed for JSON output)*.
  - **ScriptableObject Type Name** — click the dropdown, pick **`DemoSheetDataTable`** *(needed for ScriptableObject output)*.
  - **Output Path** — e.g. `Data/DemoSheetData` (relative to `Assets/`, no extension).

> For a ScriptableObject-only config you can leave **Json Type Name** empty — the row type is derived from `DemoSheetDataTable.entries`.

## 4. Run the import

Open **Tools → Google Sheet Importer**, assign the Settings asset (or click **Auto-Find**), then:

- Click **JSON** on the config row → writes `Assets/Data/DemoSheetData.json`.
- Click **ScriptableObject** → writes `Assets/Data/DemoSheetData.asset`.
- Or use **Load All as JSON** / **Load All as ScriptableObject** to run every config at once.

A cancelable progress bar tracks each tab fetch, and the output asset is selected in the Project window when the import finishes.
