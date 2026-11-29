using System;
using Mwm.Audio;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class PlayAudioOnClick : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private Vector2 pitchRange = Vector2.one;
    [SerializeField] private Button btn;
    [SerializeField] private AudioManager audioManager;

    private void Reset() => btn = GetComponent<Button>();

    private void OnEnable()
    {
        if (!btn)
            btn = GetComponent<Button>();

        if (btn)
            btn.onClick.AddListener(PlayAudio);
    }

    private void OnDisable()
    {
        if (btn)
            btn.onClick.RemoveListener(PlayAudio);
    }

    private void PlayAudio()
    {
        if (!clip)
        {
            Debug.LogError("PlayAudioOnClick requires an AudioClip.", this);
            return;
        }

        AudioManager manager = audioManager;
        if (!manager)
        {
            try
            {
                manager = AudioManager.Instance;
            }
            catch (InvalidOperationException)
            {
                Debug.LogError("PlayAudioOnClick requires an assigned active AudioManager.", this);
                return;
            }
        }

        if (!manager || manager.Service == null)
        {
            Debug.LogError("PlayAudioOnClick requires an active AudioManager with an initialized AudioService.", this);
            return;
        }

        float minimumPitch = Mathf.Min(pitchRange.x, pitchRange.y);
        float maximumPitch = Mathf.Max(pitchRange.x, pitchRange.y);
        manager.PlayAudio(clip, UnityEngine.Random.Range(minimumPitch, maximumPitch));
    }
}
