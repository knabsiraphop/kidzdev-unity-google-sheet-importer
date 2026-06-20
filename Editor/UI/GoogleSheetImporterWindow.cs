using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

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

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Load All as JSON", GUILayout.Height(28)))
                    StartImportAll(OutputFormat.Json);
                if (GUILayout.Button("Load All as ScriptableObject", GUILayout.Height(28)))
                    StartImportAll(OutputFormat.ScriptableObject);
            }

            EditorGUILayout.Space(2);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (var config in _settings.Configs)
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(config.Label, GUILayout.MinWidth(80));
                    if (GUILayout.Button("JSON", GUILayout.Width(60), GUILayout.Height(22)))
                        StartImport(config, OutputFormat.Json);
                    if (GUILayout.Button("ScriptableObject", GUILayout.Width(110), GUILayout.Height(22)))
                        StartImport(config, OutputFormat.ScriptableObject);
                }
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

        void StartImport(SheetImportConfig config, OutputFormat format)
        {
            if (format == OutputFormat.Json && string.IsNullOrWhiteSpace(config.JsonTypeName))
            {
                SetStatus($"'{config.Label}': Json Type Name is not set.", MessageType.Error);
                Debug.LogError($"[GoogleSheetImporter] '{config.Label}': Json Type Name is not set.");
                return;
            }

            if (format == OutputFormat.ScriptableObject && string.IsNullOrWhiteSpace(config.ScriptableObjectTypeName))
            {
                SetStatus($"'{config.Label}': ScriptableObject Type Name is not set.", MessageType.Error);
                Debug.LogError($"[GoogleSheetImporter] '{config.Label}': ScriptableObject Type Name is not set.");
                return;
            }

            _status = null;
            _cts = new CancellationTokenSource();
            _import = RunImportAsync(config, format, _cts.Token);
        }



        void StartImportAll(OutputFormat format)
        {
            _status = null;
            _cts = new CancellationTokenSource();
            _import = RunImportAllAsync(format, _cts.Token);
        }

        async Task RunImportAsync(SheetImportConfig config, OutputFormat format, CancellationToken ct)
        {
            try
            {
                EditorUtility.DisplayProgressBar("Google Sheet Importer", $"Fetching '{config.Label}'…", 0f);
                await ImportOneAsync(config, format, ct);
                AssetDatabase.Refresh();
                var ext = format == OutputFormat.ScriptableObject ? ".asset" : ".json";
                var assetPath = $"Assets/{config.OutputPath}{ext}";
                SelectAssets(new[] { assetPath });
                SetStatus($"Done → {assetPath}", MessageType.None);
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

        async Task RunImportAllAsync(OutputFormat format, CancellationToken ct)
        {
            var configs = _settings.Configs;
            var succeeded = 0;
            var failed = 0;
            var ext = format == OutputFormat.ScriptableObject ? ".asset" : ".json";
            var importedPaths = new List<string>();

            try
            {
                for (var i = 0; i < configs.Length; i++)
                {
                    var config = configs[i];
                    EditorUtility.DisplayProgressBar(
                        "Google Sheet Importer",
                        $"({i + 1}/{configs.Length}) {config.Label}",
                        (float)i / configs.Length);

                    ct.ThrowIfCancellationRequested();

                    if (!IsConfigReadyForFormat(config, format, out var skipReason))
                    {
                        Debug.Log($"[GoogleSheetImporter] Skipped '{config.Label}' — {skipReason}");
                        continue;
                    }

                    try
                    {
                        await ImportOneAsync(config, format, ct);
                        importedPaths.Add($"Assets/{config.OutputPath}{ext}");
                        succeeded++;
                    }
                    catch (OperationCanceledException) { throw; }
                    catch (Exception ex)
                    {
                        failed++;
                        Debug.LogError($"[GoogleSheetImporter] Failed '{config.Label}': {ex.Message}");
                    }
                }

                AssetDatabase.Refresh();
                SelectAssets(importedPaths);

                var msg = failed == 0
                    ? $"All {succeeded} imports done."
                    : $"{succeeded} succeeded, {failed} failed — see Console for details.";
                SetStatus(msg, failed == 0 ? MessageType.None : MessageType.Warning);
            }
            catch (OperationCanceledException)
            {
                SetStatus("Import cancelled.", MessageType.Warning);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                _cts?.Dispose();
                _cts = null;
                Repaint();
            }
        }

        async Task ImportOneAsync(SheetImportConfig config, OutputFormat format, CancellationToken ct)
        {
            Type rowType;
            if (format == OutputFormat.ScriptableObject && string.IsNullOrWhiteSpace(config.JsonTypeName))
            {
                var soType = TypeResolver.Resolve(config.ScriptableObjectTypeName);
                if (soType == null)
                    throw new InvalidOperationException($"ScriptableObject type '{config.ScriptableObjectTypeName}' not found.");
                rowType = ScriptableObjectSheetWriter.DeriveRowType(soType);
                if (rowType == null)
                    throw new InvalidOperationException(
                        $"Could not derive row type from '{config.ScriptableObjectTypeName}'. " +
                        "Add a public List<T> or T[] field to hold the entries.");
            }
            else
            {
                rowType = TypeResolver.Resolve(config.JsonTypeName);
                if (rowType == null)
                    throw new InvalidOperationException($"Type '{config.JsonTypeName}' not found.");
            }

            var allRows = new List<object>();
            var tabs = config.SheetNames;

            for (var i = 0; i < tabs.Length; i++)
            {
                ct.ThrowIfCancellationRequested();
                var response = await GoogleSheetClient.FetchAsync(
                    config.SheetId, tabs[i], _settings.ApiKey, ct);
                allRows.AddRange(SheetRowParser.Parse(rowType, response));
            }

            CreateWriter(format, config).Write(config.OutputPath, rowType, allRows);
        }

        static bool IsConfigReadyForFormat(SheetImportConfig config, OutputFormat format, out string reason)
        {
            if (format == OutputFormat.ScriptableObject)
            {
                if (string.IsNullOrWhiteSpace(config.ScriptableObjectTypeName))
                {
                    reason = "ScriptableObject Type Name not set.";
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(config.JsonTypeName))
                {
                    reason = "Json Type Name not set.";
                    return false;
                }
            }

            reason = null;
            return true;
        }

        static ISheetWriter CreateWriter(OutputFormat format, SheetImportConfig config) =>
            format == OutputFormat.ScriptableObject
                ? new ScriptableObjectSheetWriter(config.ScriptableObjectTypeName)
                : (ISheetWriter)new JsonSheetWriter();

        static void SelectAssets(IReadOnlyList<string> assetPaths)
        {
            var objects = new List<Object>(assetPaths.Count);
            foreach (var path in assetPaths)
            {
                var obj = AssetDatabase.LoadAssetAtPath<Object>(path);
                if (obj != null) objects.Add(obj);
            }
            if (objects.Count > 0)
                Selection.objects = objects.ToArray();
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
