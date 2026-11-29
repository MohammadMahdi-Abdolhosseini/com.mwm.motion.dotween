# MWM DOTween Motion

Unity 6000.0 or newer. Install the package from disk by selecting its package.json.

Install com.mwm.tick 0.3.0, uGUI 2.0, and DOTween with its UI and Sprite modules. Enable DOTween assembly definition generation and confirm the modules assembly is named DOTween.Modules. The axis loops and ToggleAnimator use GameTick at every fixed step and unregister when disabled. Assign a FixedTickDriver to override GameTick with a scene-local scheduler. Existing assignments continue to work. CounterUI uses the TextMeshPro assembly supplied by uGUI. Keep RTLTMPro-specific loading visuals in the game and connect them through com.mwm.scene if needed.

## Existing games

The extracted scripts retain Deckfleet script GUIDs where available. Remove the corresponding legacy source files and their metas in the same migration that installs the package. Keep serialized fields and prefab overrides when moving existing components. Back up the game and check references before saving migrated assets.

Before replacing DOVibratorUI, record its step and end particle and sound settings. Reconnect those actions to On Step and On End through game-owned listeners. These events replace the legacy particle and audio manager calls.

Wire the Play Sound events on UIButtonZoomAnimator, DORippleAnimator, and CounterUI to the game audio service. They retain their audio clip fields. Move CounterUI particle actions to On Count Step and On Count End before removing the legacy script.

## Verification

Compiled Editor and Windows player source configurations against Unity 6000.0.25f1 and 6000.4.11f1 assemblies. Runtime and game migration checks are pending.
