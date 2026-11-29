# com.mwm.motion.dotween

## Use in a game

Install Tick 0.3.0, uGUI 2.0, and DOTween with its UI and Sprite modules and `DOTween.Modules` assembly definition. Assign the component's targets, then hook `Play Sound`, count events, and vibration step/end events to game-owned services as described in the README. See [README.md](README.md) and [package.json](package.json) for installation and dependencies.

## Current game implementations

Deck-Fleet and Cobal keep `DOVibratorUI`, `CounterUI`, and `UIButtonZoomAnimator` under animation/UI utilities. The original vibration and counter scripts call game audio and particle services directly.

Source review of the Deck-Fleet checkout (Unity 6000.4.11f1) and the Cobal checkout (Unity 6000.0.25f1). Neither game lists this package in its UPM manifest or lockfile. Runtime behavior in those projects was not exercised.

## Functional gaps and adoption work

Existing feedback needs UnityEvent wiring. In `CounterUI.OnDisable`, the number tween and Invoke are canceled, but RectTransform bounce/scale tweens created by `PlayCountUpSFX` can outlive the component and are not reset before reuse.

## Verify changes

Compare an existing button, counter, and vibration prefab in Play Mode. Disable and reopen a counter mid-bounce and verify the base scale and position.
