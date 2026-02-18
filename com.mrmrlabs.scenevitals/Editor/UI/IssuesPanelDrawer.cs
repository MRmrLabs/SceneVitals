using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring;

namespace SceneVitals.Editor.UI
{
    public static class IssuesPanelDrawer
    {
        public static void Draw(List<SceneIssue> issues)
        {
            if (issues == null || issues.Count == 0)
            {
                EditorGUILayout.HelpBox("No issues detected.", MessageType.Info);
                return;
            }

            EditorGUILayout.LabelField("Issues", SceneVitalsStyles.SectionHeader);
            EditorGUILayout.Space(2);

            foreach (var issue in issues.OrderByDescending(i => i.Severity))
            {
                DrawIssue(issue);
                EditorGUILayout.Space(2);
            }
        }

        private static void DrawIssue(SceneIssue issue)
        {
            Color bg = issue.Severity switch
            {
                IssueSeverity.Critical => new Color(0.6f, 0.1f, 0.1f, 0.3f),
                IssueSeverity.Warning  => new Color(0.6f, 0.5f, 0.0f, 0.3f),
                _                      => new Color(0.1f, 0.3f, 0.6f, 0.3f)
            };

            string icon = issue.Severity switch
            {
                IssueSeverity.Critical => "[CRITICAL]",
                IssueSeverity.Warning  => "[WARNING]",
                _                      => "[INFO]"
            };

            var rect = EditorGUILayout.BeginVertical();
            EditorGUI.DrawRect(rect, bg);
            EditorGUILayout.LabelField($"{icon} {issue.Category}", EditorStyles.miniLabel);
            EditorGUILayout.LabelField(issue.Message, SceneVitalsStyles.IssueBox);
            EditorGUILayout.EndVertical();
        }
    }
}