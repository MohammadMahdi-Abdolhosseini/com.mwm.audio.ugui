# MWM Audio uGUI

Optional Unity UI controls for [MWM Audio](https://github.com/MohammadMahdi-Abdolhosseini/com.mwm.audio/tree/v0.1.0), targeting Unity 6000.0 and newer. This package contains a channel mute button with optional service master mute and a button that plays a clip with randomized pitch. It uses standard `Button.onClick` events and has no DOTween or coroutine dependency.

## Install

Install both declared UPM dependencies:

- `com.mwm.audio` 0.1.0
- `com.unity.ugui` 2.0.0

The core package remains independent of uGUI. Consumer asmdefs that use these components reference `Mwm.Audio.UI`.

## Set up controls

Add `AudioMuteBtn` to a GameObject with a `Button`. Assign the game's `AudioManager`, select Music or SFX, and assign optional muted/unmuted visual objects. `doMasterMute` also changes the service-level master mute, which affects managed sources only. Configure fade durations on `AudioManager`; the old `fadeDuration` field remains serialized for scene compatibility.

Add `PlayAudioOnClick` to a GameObject with a `Button`, then assign an `AudioClip`, pitch range, and `AudioManager`. A reversed pitch range is normalized automatically. Both controls unsubscribe their click listeners when disabled.

## Migration

The package preserves the legacy MonoScript GUIDs and serialized field names for `AudioMuteBtn` and `PlayAudioOnClick`. Remove the old script copies and their `.meta` files before installing the package, so Unity has one asset for each script GUID. Assign the game's explicit `AudioManager` reference on controls; `AudioManager.Instance` is supported as a compatibility fallback and requires an active, explicitly placed host.

`AudioMuteBtn.doMasterMute` now uses `AudioService.SetMasterMute` instead of changing global `AudioListener.volume`. This scopes the behavior to audio owned by the configured service. The serialized `fadeDuration` remains only to preserve existing scene data; manager fade settings control the transition.

## Verification

The package targets Unity 6000.0 and declares only the core audio package and uGUI. Tests are included, but Unity Edit/Play Mode tests could not be executed in the extraction environment because no Unity Editor is installed.

## Adoption guide

Bind mute controls to the configured Audio Manager and check the initial visual state after reopening a menu. The legacy `fadeDuration` field is retained for serialization.

See the [package skill](.agents/skills/mwm-audio-ugui/SKILL.md) for implementation, migration, and verification guidance.
