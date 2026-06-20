using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace KidzDev.Unity.GoogleSheetImporter.Editor
{
    public sealed class GoogleSheetImporterWindow : EditorWindow
    {
        [SerializeField] GoogleSheetImporterSettings _settings;

        Vector2 _scroll;
        Task _import;
        CancellationTokenSource _cts;
        string _status;
        MessageType _statusType;

        bool IsImporting => _import != null && !_import.IsCompleted;

        [MenuItem("Tools/Google Sheet Importer")]
        static void Open() => GetWindow<GoogleSheetImporterWindow>("Google Sheet Importer");

        void OnGUI()
        {
            EditorGUILayout.Space(4);

            DrawSettingsRow();

            if (_settings == null)
            {
                EditorGUILayout.HelpBox(
                    "Assign a GoogleSheetImporterSettings asset or click Auto-Find.",
                    MessageType.Info);

                if (GUILayout.Button("Create Settings Asset"))
                    PromptCreateSettings();
                return;
            }

            if (!string.IsNullOrEmpty(_status))
                EditorGUILayout.HelpBox(_status, _statusType);

            EditorGUILayout.Space(4);

            if (IsImporting)
            {
                EditorGUILayout.HelpBox("Importing…", MessageType.None);
                if (GUILayout.Button("Cancel", GUILayout.Height(30)))
                    _cts?.Cancel();
                return;
            }

            if (_settings.Configs.Length == 0)
            {
                EditorGUILayout.HelpBox(
                    "No configs defined. Select the Settings asset and add configs in the Inspector.",
                    MessageType.Warning);
                return;
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (var config in _settings.Configs)
            {
                if (GUILayout.Button(config.Label, GUILayout.Height(28)))
                    StartImport(config);
            }
            EditorGUILayout.EndScrollView();
        }

        void DrawSettingsRow()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                _settings = (GoogleSheetImporterSettings)EditorGUILayout.ObjectField(
                    "Settings", _settings, typeof(GoogleSheetImporterSettings), false);

                if (_settings == null && GUILayout.Button("Auto-Find", GUILayout.Width(80)))
                    AutoFindSettings();
            }
        }

        void StartImport(SheetImportConfig config)
        {
            _status = null;
            _cts = new CancellationTokenSource();
            _import = RunImportAsync(config, _cts.Token);
        }

        async Task RunImportAsync(SheetImportConfig config, CancellationToken ct)
        {
            var rowType = TypeResolver.Resolve(config.TypeName);
            if (rowType == null)
            {
                SetStatus($"Type '{config.TypeName}' not found. Check the type name and make sure the assembly is loaded.", MessageType.Error);
                return;
            }

            var allRows = new List<object>();

            try
            {
                var tabs = config.SheetNames;
                for (var i = 0; i < tabs.Length; i++)
                {
                    var tab = tabs[i];
                    EditorUtility.DisplayProgressBar(
                        "Google Sheet Importer",
                        $"Fetching '{tab}' ({i + 1} / {tabs.Length})",
                        (float)i / tabs.Length);

                    ct.ThrowIfCancellationRequested();

                    var response = await GoogleSheetClient.FetchAsync(
                        config.SheetId, tab, _settings.ApiKey, ct);

                    allRows.AddRange(SheetRowParser.Parse(rowType, response));
                }

                new JsonSheetWriter().Write(config.OutputPath, rowType, allRows);
                AssetDatabase.Refresh();

                SetStatus($"Done — {allRows.Count} rows → Assets/{config.OutputPath}.json", MessageType.None);
            }
            catch (OperationCanceledException)
            {
                SetStatus("Import cancelled.", MessageType.Warning);
            }
            catch (Exception ex)
            {
                SetStatus($"Import failed: {ex.Message}", MessageType.Error);
                Debug.LogException(ex);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                _cts?.Dispose();
                _cts = null;
                Repaint();
            }
        }

        void SetStatus(string message, MessageType type)
        {
            _status = message;
            _statusType = type;
        }

        void AutoFindSettings()
        {
            var guids = AssetDatabase.FindAssets("t:GoogleSheetImporterSettings");
            if (guids.Length == 0)
            {
                Debug.LogWarning("[GoogleSheetImporter] No GoogleSheetImporterSettings found in project.");
                return;
            }
            _settings = AssetDatabase.LoadAssetAtPath<GoogleSheetImporterSettings>(
                AssetDatabase.GUIDToAssetPath(guids[0]));
            Repaint();
        }

        void PromptCreateSettings()
        {
            var path = EditorUtility.SaveFilePanelInProject(
                "Create Google Sheet Importer Settings",
                "GoogleSheetImporterSettings", "asset",
                "Choose a location for the settings asset.");

            if (string.IsNullOrEmpty(path)) return;

            var asset = CreateInstance<GoogleSheetImporterSettings>();
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            _settings = asset;
            Selection.activeObject = asset;
            Repaint();
        }
    }
}
