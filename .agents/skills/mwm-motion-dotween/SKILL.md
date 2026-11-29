---
name: mwm-motion-dotween
description: Use when using com.mwm.motion.dotween for Unity DOTween UI feedback, axis animation, counters, or scrolling.
---

# MWM motion dotween

## Implementations

Use the declared Tick and uGUI dependencies. Enable DOTween UI and Sprite modules and generate `DOTween.Modules`. Configure the component, then wire its sound and feedback events to game-owned listeners.

## Best practices

Preserve GUIDs and overrides when replacing copied scripts. Map the legacy counter and vibration audio/particle calls to events. Inspect whether active tweens can outlive a disabled or pooled component.

## Verify the integration

Disable and reopen a counter mid-animation and compare its base transform and feedback with the legacy UI.

## Use cases

Animate a UI button’s feedback on interaction. Present changing scores through a counter or animate a scrolling list.

For complete setup and dependency details, read README.md and package.json from the installed package or its matching Git tag. Check the project manifest and lockfile for the revision actually in use.
