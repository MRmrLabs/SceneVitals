using UnityEditor;
using SceneVitals.Core.Results;
using SceneVitals.Core.Scoring;

namespace SceneVitals.Editor
{
    public static class ResultsPanel
    {
        public static void Draw(SceneScore result)
        {
            EditorGUILayout.HelpBox($"Score: {result.Score}/100", MessageType.Info);
            foreach (var issue in result.Issues)
            {
                var type = issue.Severity switch
                {
                    IssueSeverity.Critical => MessageType.Error,
                    IssueSeverity.Warning  => MessageType.Warning,
                    _                      => MessageType.Info
                };
                EditorGUILayout.HelpBox($"[{issue.Category}] {issue.Message}", type);
            }
        }
    }
}