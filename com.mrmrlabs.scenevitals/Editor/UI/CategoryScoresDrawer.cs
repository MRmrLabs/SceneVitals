using UnityEditor;
using UnityEngine;
using SceneVitals.Core.Results;

namespace SceneVitals.Editor.UI
{
    public static class CategoryScoresDrawer
    {
        public static void Draw(System.Collections.Generic.IReadOnlyList<CategoryScore> scores)
        {
            EditorGUILayout.LabelField("Category Scores", SceneVitalsStyles.SectionHeader);
            EditorGUILayout.Space(2);

            foreach (var cat in scores)
            {
                EditorGUILayout.BeginHorizontal();

                EditorGUILayout.LabelField(cat.Category.ToString(), GUILayout.Width(90));

                var barRect = EditorGUILayout.GetControlRect(false, 14);
                EditorGUI.DrawRect(barRect, new Color(0.2f, 0.2f, 0.2f));

                var fill = new Rect(barRect.x, barRect.y, barRect.width * (cat.Score / 100f), barRect.height);
                EditorGUI.DrawRect(fill, SceneVitalsStyles.CategoryBarColor(cat.Score));

                EditorGUILayout.LabelField($"{cat.Score}", GUILayout.Width(32));

                EditorGUILayout.EndHorizontal();
                EditorGUILayout.Space(2);
            }
        }
    }
}