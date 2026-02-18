using UnityEditor;
using UnityEngine;
using SceneVitals.Core.Results;

namespace SceneVitals.Editor.UI
{
    public static class ScoreGaugeDrawer
    {
        public static void Draw(SceneScore score)
        {
            EditorGUILayout.Space(8);

            var color = SceneVitalsStyles.ScoreColor(score.Score, score.HasCritical);

            // Score number
            var prevColor = GUI.color;
            GUI.color = color;
            EditorGUILayout.LabelField($"{score.Score}", SceneVitalsStyles.ScoreLabel, GUILayout.Height(50));
            GUI.color = prevColor;

            // Status text
            string status = score.HasCritical ? "FAIL" : score.Score >= 80 ? "PASS" : score.Score >= 60 ? "WARNING" : "FAIL";
            GUI.color = color;
            EditorGUILayout.LabelField(status, SceneVitalsStyles.StatusLabel, GUILayout.Height(20));
            GUI.color = prevColor;

            EditorGUILayout.Space(4);

            // Progress bar
            var rect = EditorGUILayout.GetControlRect(false, 12);
            EditorGUI.DrawRect(rect, new Color(0.2f, 0.2f, 0.2f));
            var fill = new Rect(rect.x, rect.y, rect.width * (score.Score / 100f), rect.height);
            EditorGUI.DrawRect(fill, color);

            EditorGUILayout.Space(8);
        }
    }
}