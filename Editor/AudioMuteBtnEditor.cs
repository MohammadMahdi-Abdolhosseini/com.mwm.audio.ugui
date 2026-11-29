using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(AudioMuteBtn))]
[CanEditMultipleObjects]
internal sealed class AudioMuteBtnEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawHeader("AUDIO CHANNEL CONTROL", new Color(0.12f, 0.38f, 0.50f));
        DrawDefaultInspector();
        EditorGUILayout.HelpBox(
            "Assign the game's AudioManager. Channel state is persisted by the core package. Master mute affects only sources managed by that AudioService. The legacy fadeDuration field is retained for serialized compatibility; configure fades on AudioManager.",
            MessageType.Info);
    }

    internal static void DrawHeader(string title, Color color)
    {
        var rect = GUILayoutUtility.GetRect(0, 32, GUILayout.ExpandWidth(true));
        EditorGUI.DrawRect(rect, color);
        var style = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleLeft,
            padding = new RectOffset(10, 8, 0, 0),
            fontSize = 12
        };
        style.normal.textColor = Color.white;
        EditorGUI.LabelField(rect, title, style);
        EditorGUILayout.Space(6);
    }
}
