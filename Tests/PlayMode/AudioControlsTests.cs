using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Mwm.Audio.UI.Tests
{
    public sealed class AudioControlsTests
    {
        private GameObject _managerObject;
        private GameObject _buttonObject;
        private GameObject _mutedVisual;
        private GameObject _unmutedVisual;
        private AudioClip _clickClip;
        private bool _hadMusicMute;
        private bool _hadSfxMute;
        private int _oldMusicMute;
        private int _oldSfxMute;

        [SetUp]
        public void SetUp()
        {
            _hadMusicMute = PlayerPrefs.HasKey("MusicMute");
            _hadSfxMute = PlayerPrefs.HasKey("SFXMute");
            _oldMusicMute = PlayerPrefs.GetInt("MusicMute", 0);
            _oldSfxMute = PlayerPrefs.GetInt("SFXMute", 0);
            PlayerPrefs.SetInt("MusicMute", 0);
            PlayerPrefs.SetInt("SFXMute", 0);
        }

        [TearDown]
        public void TearDown()
        {
            if (_buttonObject)
                Object.DestroyImmediate(_buttonObject);
            if (_mutedVisual)
                Object.DestroyImmediate(_mutedVisual);
            if (_unmutedVisual)
                Object.DestroyImmediate(_unmutedVisual);
            if (_managerObject)
                Object.DestroyImmediate(_managerObject);
            if (_clickClip)
                Object.DestroyImmediate(_clickClip);
            RestorePreference("MusicMute", _hadMusicMute, _oldMusicMute);
            RestorePreference("SFXMute", _hadSfxMute, _oldSfxMute);
            PlayerPrefs.Save();
        }

        [Test]
        public void MuteButton_ClickTogglesSelectedChannelAndVisuals()
        {
            AudioManager manager = CreateManager();
            _mutedVisual = new GameObject("Muted visual");
            _unmutedVisual = new GameObject("Unmuted visual");
            _buttonObject = new GameObject("Mute button");
            Button button = _buttonObject.AddComponent<Button>();
            AudioMuteBtn control = _buttonObject.AddComponent<AudioMuteBtn>();
            SetField(control, "audioManager", manager);
            SetField(control, "audioType", AudioObject.AudioType.SFX);
            SetField(control, "muteBtn", button);
            SetField(control, "mutedObjs", new System.Collections.Generic.List<GameObject> { _mutedVisual });
            SetField(control, "unmutedObjs", new System.Collections.Generic.List<GameObject> { _unmutedVisual });

            button.onClick.Invoke();

            Assert.That(manager.Service.IsMuted(AudioObject.AudioType.SFX), Is.True);
            Assert.That(manager.isSFXMuted, Is.True);
            Assert.That(_mutedVisual.activeSelf, Is.True);
            Assert.That(_unmutedVisual.activeSelf, Is.False);
        }

        [Test]
        public async System.Threading.Tasks.Task MuteButton_InitialMuteStateAlsoSynchronizesServiceMasterMute()
        {
            AudioManager manager = CreateManager();
            manager.SetSFXMute(true);
            manager.SetMasterMute(false);
            _buttonObject = new GameObject("Master mute channel button");
            _buttonObject.SetActive(false);
            Button button = _buttonObject.AddComponent<Button>();
            AudioMuteBtn control = _buttonObject.AddComponent<AudioMuteBtn>();
            SetField(control, "audioManager", manager);
            SetField(control, "audioType", AudioObject.AudioType.SFX);
            SetField(control, "muteBtn", button);
            SetField(control, "doMasterMute", true);

            _buttonObject.SetActive(true);
            await Awaitable.NextFrameAsync();

            Assert.That(manager.Service.IsMasterMuted, Is.True);
        }

        [Test]
        public async System.Threading.Tasks.Task MuteButton_MissingManagerReportsConfigurationError()
        {
            LogAssert.Expect(LogType.Error, "AudioMuteBtn requires an assigned active AudioManager.");
            _buttonObject = new GameObject("Unconfigured mute button");
            _buttonObject.AddComponent<Button>();
            _buttonObject.AddComponent<AudioMuteBtn>();
            await Awaitable.NextFrameAsync();
        }

        [Test]
        public void ClipButton_ClickPlaysConfiguredClipWithPitchInRange()
        {
            AudioManager manager = CreateManager();
            _clickClip = AudioClip.Create("Click test", 44100, 1, 44100, false);
            _buttonObject = new GameObject("Clip button");
            Button button = _buttonObject.AddComponent<Button>();
            PlayAudioOnClick control = _buttonObject.AddComponent<PlayAudioOnClick>();
            SetField(control, "audioManager", manager);
            SetField(control, "btn", button);
            SetField(control, "clip", _clickClip);
            SetField(control, "pitchRange", new Vector2(0.7f, 1.3f));

            button.onClick.Invoke();

            AudioSource[] sources = manager.GetComponentsInChildren<AudioSource>(true);
            AudioSource playedSource = Array.Find(sources, source => source.clip == _clickClip);
            Assert.That(playedSource, Is.Not.Null);
            Assert.That(playedSource.pitch, Is.InRange(0.7f, 1.3f));
        }

        private AudioManager CreateManager()
        {
            _managerObject = new GameObject("Audio manager");
            return _managerObject.AddComponent<AudioManager>();
        }

        private static void SetField<T>(object target, string fieldName, T value)
        {
            var field = target.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            Assert.That(field, Is.Not.Null, $"Missing serialized field {fieldName}.");
            field.SetValue(target, value);
        }

        private static void RestorePreference(string key, bool existed, int value)
        {
            if (existed)
                PlayerPrefs.SetInt(key, value);
            else
                PlayerPrefs.DeleteKey(key);
        }
    }
}
