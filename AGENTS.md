# com.mwm.motion.dotween

## Use in a game

Install Tick 0.3.0, uGUI 2.0, and DOTween with its UI and Sprite modules and `DOTween.Modules` assembly definition. Assign the component's targets, then hook `Play Sound`, count events, and vibration step/end events to game-owned services as described in the README. See [README.md](README.md) and [package.json](package.json) for installation and dependencies.

## Functional gaps and adoption work

Existing feedback needs UnityEvent wiring. In `CounterUI.OnDisable`, the number tween and Invoke are canceled, but RectTransform bounce/scale tweens created by `PlayCountUpSFX` can outlive the component and are not reset before reuse.

## Verify changes

Compare an existing button, counter, and vibration prefab in Play Mode. Disable and reopen a counter mid-bounce and verify the base scale and position.
