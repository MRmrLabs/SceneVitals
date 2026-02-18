using UnityEditor;
using UnityEngine;

namespace SceneVitals.Editor.UI
{
    public static class SceneVitalsStyles
    {
        private static GUIStyle _scoreLabel;
        private static GUIStyle _sectionHeader;
        private static GUIStyle _issueBox;
        private static GUIStyle _statusLabel;

        public static GUIStyle ScoreLabel
        {
            get
            {
                if (_scoreLabel == null)
                {
                    _scoreLabel = new GUIStyle(EditorStyles.boldLabel)
                    {
                        fontSize  = 36,
                        alignment = TextAnchor.MiddleCenter
                    };
                }
                return _scoreLabel;
            }
        }

        public static GUIStyle StatusLabel
        {
            get
            {
                if (_statusLabel == null)
                {
                    _statusLabel = new GUIStyle(EditorStyles.boldLabel)
                    {
                        fontSize  = 13,
                        alignment = TextAnchor.MiddleCenter
                    };
                }
                return _statusLabel;
            }
        }

        public static GUIStyle SectionHeader
        {
            get
            {
                if (_sectionHeader == null)
                {
                    _sectionHeader = new GUIStyle(EditorStyles.boldLabel)
                    {
                        fontSize = 11
                    };
                }
                return _sectionHeader;
            }
        }

        public static GUIStyle IssueBox
        {
            get
            {
                if (_issueBox == null)
                {
                    _issueBox = new GUIStyle(EditorStyles.helpBox)
                    {
                        fontSize  = 11,
                        wordWrap  = true,
                        padding   = new RectOffset(8, 8, 6, 6)
                    };
                }
                return _issueBox;
            }
        }

        public static Color ScoreColor(int score, bool hasCritical)
        {
            if (hasCritical)          return new Color(0.9f, 0.2f, 0.2f);
            if (score >= 80)          return new Color(0.2f, 0.8f, 0.3f);
            if (score >= 60)          return new Color(0.9f, 0.75f, 0.1f);
            return new Color(0.9f, 0.4f, 0.1f);
        }

        public static Color CategoryBarColor(int score)
        {
            if (score >= 80) return new Color(0.2f, 0.75f, 0.3f);
            if (score >= 60) return new Color(0.9f, 0.75f, 0.1f);
            return new Color(0.9f, 0.3f, 0.2f);
        }
    }
}