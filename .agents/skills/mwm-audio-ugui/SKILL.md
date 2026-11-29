---
name: mwm-audio-ugui
description: Use when adding mute or click-sound buttons with com.mwm.audio.ugui.
---

# mwm-audio-ugui

## Implementations

Reference Mwm.Audio.UI. On a Button, attach AudioMuteBtn and assign the AudioManager and channel. For click sounds, attach PlayAudioOnClick and assign its AudioManager, clip, and pitch range.

## Best practices

Assign the manager explicitly. Test the mute visuals and scope of master mute. Check that disable and re-enable do not duplicate listeners, and preserve legacy script GUIDs during migration.

## Use cases

Add a channel mute control to the settings screen. Play a click clip with a randomized pitch on menu buttons.

For complete setup and dependency details, read README.md and package.json from the installed package or its matching Git tag. Check the project manifest and lockfile for the revision actually in use.
