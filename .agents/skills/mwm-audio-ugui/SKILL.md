---
name: mwm-audio-ugui
description: Use when adding click sounds or mute controls to Unity UI buttons with com.mwm.audio.ugui.
---

# MWM Audio uGUI

## How to use

Install MWM Audio and uGUI alongside this package. Add `AudioMuteBtn` or `PlayAudioOnClick` to an object with a Unity UI `Button`. Assign the explicit game-owned `AudioManager` to each control.

## Implementation

- On `AudioMuteBtn`, select Music or SFX and assign the optional muted and unmuted visuals. Enable `doMasterMute` for service-wide audio muting. Set fade durations on the manager.
- On `PlayAudioOnClick`, assign the clip and pitch range. The component normalizes a reversed range and subscribes only while enabled.

## Best practices

Preserve existing button events, prefab overrides, and serialized fields when replacing a local copy. Remove the old script and its meta together so only one asset owns the preserved script GUID. The legacy `fadeDuration` field remains for scene compatibility. Master mute affects the service's sources.

## Verify

Check that saved mute state drives the initial icon, each click changes state once, and disabling then reopening a menu does not accumulate listeners.

For exact dependencies and supported versions, check the installed package's README and package.json and match them to the project's manifest and lockfile.
