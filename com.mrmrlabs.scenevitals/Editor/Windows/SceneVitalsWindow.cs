using System.Linq;
using UnityEditor;
using UnityEngine;
using SceneVitals.Core.Presets;
using SceneVitals.Core.Results;
using SceneVitals.Editor.UI;
using SceneVitals.Editor.Presets;

namespace SceneVitals.Editor.Windows
{
    public class SceneVitalsWindow : EditorWindow
    {
        private Vector2 _scroll;
        private bool    _showPresetEditor;
        private PresetEditorPanel _presetPanel = new();

        [MenuItem("Tools/SceneVitals")]
        public static void Open() => GetWindow<SceneVitalsWindow>("SceneVitals");

        private void OnEnable()
        {
            _presetPanel = new PresetEditorPanel();
            SceneVitalsAutoAnalyzer.OnAnalysisComplete += _ => Repaint();
        }

        private void OnDisable()
        {
            SceneVitalsAutoAnalyzer.OnAnalysisComplete -= _ => Repaint();
        }

        private void OnGUI()
        {
            DrawToolbar();

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            DrawPresetSelector();
            DrawAnalyzeButton();

            var result = SceneVitalsAutoAnalyzer.LastResult;
            if (result != null)
            {
                EditorGUILayout.Space(4);
                ScoreGaugeDrawer.Draw(result);
                DrawDivider();
                CategoryScoresDrawer.Draw(result.CategoryScores);
                DrawDivider();
                IssuesPanelDrawer.Draw(result.Issues);
                DrawDivider();
                DrawExportButton(result);
            }

            if (_showPresetEditor)
            {
                DrawDivider();
                _presetPanel.Draw();
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            GUILayout.Label("SceneVitals", EditorStyles.toolbarButton);
            GUILayout.FlexibleSpace();

            bool autoAnalyze = GUILayout.Toggle(
                SceneVitalsPrefs.AutoAnalyze,
                "Auto-Analyze",
                EditorStyles.toolbarButton);

            if (autoAnalyze != SceneVitalsPrefs.AutoAnalyze)
                SceneVitalsPrefs.AutoAnalyze = autoAnalyze;

            if (GUILayout.Button("Preset Editor", EditorStyles.toolbarButton))
                _showPresetEditor = !_showPresetEditor;

            EditorGUILayout.EndHorizontal();
        }

        private void DrawPresetSelector()
        {
            var presets = PresetStorage.ListNames().ToList();
            if (presets.Count == 0) return;

            EditorGUILayout.Space(4);

            int current = Mathf.Max(0, presets.IndexOf(SceneVitalsPrefs.SelectedPreset));
            int next    = EditorGUILayout.Popup("Preset", current, presets.ToArray());

            if (next != current || !presets.Contains(SceneVitalsPrefs.SelectedPreset))
                SceneVitalsPrefs.SelectedPreset = presets[next];
        }

        private void DrawAnalyzeButton()
        {
            EditorGUILayout.Space(4);

            if (GUILayout.Button("Analyze Scene", GUILayout.Height(32)))
            {
                try
                {
                    SceneVitalsAutoAnalyzer.RunAnalysis();
                    Repaint();
                }
                catch (System.Exception e)
                {
                    EditorUtility.DisplayDialog("SceneVitals Error", e.Message, "OK");
                }
            }
        }

        private void DrawExportButton(SceneScore result)
        {
            EditorGUILayout.Space(4);
            if (GUILayout.Button("Export JSON", GUILayout.Height(24)))
            {
                var path = EditorUtility.SaveFilePanel("Export SceneVitals Result", "", "scenevitals-result", "json");
                if (!string.IsNullOrEmpty(path))
                {
                    SceneVitals.Core.Export.SceneScoreJsonExporter.ToFile(result, path);
                    Debug.Log($"[SceneVitals] Result exported to {path}");
                }
            }
            EditorGUILayout.Space(4);
        }

        private static void DrawDivider()
        {
            EditorGUILayout.Space(6);
            var rect = EditorGUILayout.GetControlRect(false, 1);
            EditorGUI.DrawRect(rect, new Color(0.3f, 0.3f, 0.3f));
            EditorGUILayout.Space(6);
        }
    }
}