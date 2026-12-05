---
name: mwm-motion-dotween
description: Use when wiring DOTween-powered Unity UI feedback, animation loops, counters, or scrolling.
---

# MWM DOTween Motion

## How to use

Install MWM Tick, uGUI, and DOTween with its UI and Sprite modules. Enable DOTween asmdef generation and confirm `DOTween.Modules` exists before resolving this package. Axis loops and `ToggleAnimator` use `GameTick` by default and accept a scene-local `FixedTickDriver`.

## Implementation

- Keep the numeric value in game state and call `CounterUI.CountTo` to animate the label. Call `ResetCounter` when rebinding a reused HUD to an initial value.
- Wire **On Count Step**, **On Count End**, and **Play Sound** to game-owned audio and particle listeners as needed. For vibration effects, reconnect former callbacks through **On Step** and **On End**.

## Best practices

Treat tweens as presentation. Save or award the gameplay result independently of intermediate counter steps. Reset transforms or visual state a pool expects on reuse. Before replacing scripts that preserve MonoScript GUIDs, record existing scene events and remove duplicate scripts and metas together.

## Verify

Exercise rapid counter changes, repeated menu input, and closing or pooling a view during feedback. Confirm late callbacks cannot update a view that has been rebound.

For exact dependencies and supported versions, check the installed package's README and package.json and match them to the project's manifest and lockfile.
