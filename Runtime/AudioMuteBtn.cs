using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class AudioMuteBtn : MonoBehaviour
{
    [SerializeField] private Button muteBtn;
    [SerializeField] private AudioObject.AudioType audioType;
    [SerializeField] private bool isMuted;
    [SerializeField] private bool doMasterMute;
    [SerializeField] private List<GameObject> mutedObjs = new();
    [SerializeField] private List<GameObject> unmutedObjs = new();
#pragma warning disable CS0414 // Retained for serialized compatibility; the AudioManager owns fade settings.
    [SerializeField, Min(0f)] private float fadeDuration = 0.25f;
#pragma warning restore CS0414
    [SerializeField] private AudioManager audioManager;

    private void Reset() => muteBtn = GetComponent<Button>();

    private void OnEnable()
    {
        if (!muteBtn)
            muteBtn = GetComponent<Button>();

        if (muteBtn)
            muteBtn.onClick.AddListener(OnClick);

        SyncInitialStateAsync();
    }

    private void OnDisable()
    {
        if (muteBtn)
            muteBtn.onClick.RemoveListener(OnClick);
    }

    private void OnClick()
    {
        AudioManager manager = ResolveManager();
        if (!manager)
            return;

        isMuted = !manager.Service.IsMuted(audioType);
        if (audioType == AudioObject.AudioType.Music)
            manager.SetMusicMute(isMuted);
        else
            manager.SetSFXMute(isMuted);

        if (doMasterMute)
            manager.SetMasterMute(isMuted);

        UpdateVisual();
    }

    private async void SyncInitialStateAsync()
    {
        await Awaitable.NextFrameAsync();
        if (!this || !isActiveAndEnabled)
            return;

        AudioManager manager = ResolveManager();
        if (!manager)
            return;

        isMuted = manager.Service.IsMuted(audioType);
        if (doMasterMute)
            manager.SetMasterMute(isMuted);
        UpdateVisual();
    }

    private AudioManager ResolveManager()
    {
        AudioManager manager = audioManager;
        if (!manager)
        {
            try
            {
                manager = AudioManager.Instance;
            }
            catch (InvalidOperationException)
            {
                Debug.LogError("AudioMuteBtn requires an assigned active AudioManager.", this);
                return null;
            }
        }

        if (manager && manager.Service != null)
            return manager;

        Debug.LogError("AudioMuteBtn requires an active AudioManager with an initialized AudioService.", this);
        return null;
    }

    private void UpdateVisual()
    {
        SetActive(mutedObjs, isMuted);
        SetActive(unmutedObjs, !isMuted);
    }

    private static void SetActive(List<GameObject> objects, bool active)
    {
        if (objects == null)
            return;

        foreach (GameObject target in objects)
        {
            if (target)
                target.SetActive(active);
        }
    }
}
