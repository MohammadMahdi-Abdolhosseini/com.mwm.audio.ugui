using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PlayAudioOnClick))]
[CanEditMultipleObjects]
internal sealed class PlayAudioOnClickEditor : Editor
{
    public override void OnInspectorGUI()
    {
        AudioMuteBtnEditor.DrawHeader("BUTTON AUDIO", new Color(0.20f, 0.43f, 0.34f));
        DrawDefaultInspector();
        EditorGUILayout.HelpBox("Assign the game's AudioManager and a clip. Pitch bounds are normalized automatically.",
            MessageType.Info);
    }
}
