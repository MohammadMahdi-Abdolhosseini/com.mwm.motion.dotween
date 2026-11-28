using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;

public class DORippleAnimator : MonoBehaviour
{
    [SerializeField] private UnityEvent<AudioClip, float> playSound = new();

    public List<Transform> objTransforms = new();
    public bool selfInitialize = false;

    [Space]
    public Transform rippleCenterTransform;
    public float ripplePropagationDelay = 0.1f;
    public float rippleAnimationDuration = 0.3f;
    public Vector3 maxScale = Vector3.one;
    public Vector3 minScale = Vector3.zero;
    public bool rippleInOnEnable = false;
    public Vector3 OriginalRippleCenter;

    [Header("SFX")]
    public AudioClip rippleSFX;
    public int maxRippleSFX = 10;
    public int stepRippleSFX = 1;

    private void Awake()
    {
        if (rippleCenterTransform != null)
            OriginalRippleCenter = rippleCenterTransform.position;
    }

    private void OnEnable()
    {
        if (rippleInOnEnable)
        {
            if (selfInitialize)
            {
                objTransforms.Clear();
                foreach (Transform t in transform)
                {
                    if (t != null)
                        objTransforms.Add(t);
                }

            }
            foreach (Transform t in objTransforms)
            {
                t.localScale = minScale;
            }
            CancelInvoke(nameof(PlayRippleInEffect));
            Invoke(nameof(PlayRippleInEffect), Time.deltaTime + Time.fixedDeltaTime);
        }
    }

    public void ResetRippleCenter()
    {
        rippleCenterTransform.position = OriginalRippleCenter;
    }

    public Tween PlayRippleInEffect()
    {
        if (objTransforms == null || objTransforms.Count == 0) return null;

        DORippleSFX();

        if (rippleCenterTransform == null)
            return AnimationUtils.PlayRippleInEffect(objTransforms.Cast<object>().ToList(),
                                        ripplePropagationDelay,
                                        rippleAnimationDuration,
                                        minScale,
                                        maxScale);

        return AnimationUtils.PlayRippleInEffect(objTransforms.Cast<object>().ToList(),
                                        rippleCenterTransform.position,
                                        ripplePropagationDelay,
                                        rippleAnimationDuration,
                                        minScale,
                                        maxScale);
    }

    public Tween PlayRippleOutEffect()
    {
        if (objTransforms == null || objTransforms.Count == 0) return null;

        if (rippleCenterTransform == null)
            return AnimationUtils.PlayRippleOutEffect(objTransforms.Cast<object>().ToList(),
                                           ripplePropagationDelay,
                                           rippleAnimationDuration,
                                           maxScale,
                                           minScale);

        return AnimationUtils.PlayRippleOutEffect(objTransforms.Cast<object>().ToList(),
                                           rippleCenterTransform.position,
                                           ripplePropagationDelay,
                                           rippleAnimationDuration,
                                           maxScale,
                                           minScale);
    }

    public Tween PlayRipplePulseEffect()
    {
        if (objTransforms == null || objTransforms.Count == 0) return null;

        if (rippleCenterTransform == null)
            return AnimationUtils.PlayRipplePulseEffect(objTransforms.Cast<object>().ToList(),
                                             ripplePropagationDelay,
                                             rippleAnimationDuration,
                                             maxScale * 1.1f,
                                             maxScale);

        return AnimationUtils.PlayRipplePulseEffect(objTransforms.Cast<object>().ToList(),
                                             rippleCenterTransform.position,
                                             ripplePropagationDelay,
                                             rippleAnimationDuration,
                                             maxScale * 1.1f,
                                             maxScale);
    }

    public Tween PlayRippleShakeEffect()
    {
        if (objTransforms == null || objTransforms.Count == 0) return null;

        if (rippleCenterTransform == null)
            return AnimationUtils.PlayRippleShakeEffect(objTransforms.Cast<object>().ToList(),
                                             ripplePropagationDelay,
                                             rippleAnimationDuration);

        return AnimationUtils.PlayRippleShakeEffect(objTransforms.Cast<object>().ToList(),
                                             rippleCenterTransform.position,
                                             ripplePropagationDelay,
                                             rippleAnimationDuration);
    }

    public Tween PlayFadeRippleEffect(float startAlpha, float targetAlpha)
    {
        if (objTransforms == null || objTransforms.Count == 0) return null;

        if (rippleCenterTransform == null)
            return AnimationUtils.PlayFadeRippleEffect(
                objTransforms.Cast<object>().ToList(),
                ripplePropagationDelay,
                rippleAnimationDuration,
                startAlpha,
                targetAlpha
            );

        return AnimationUtils.PlayFadeRippleEffect(
            objTransforms.Cast<object>().ToList(),
            rippleCenterTransform.position,
            ripplePropagationDelay,
            rippleAnimationDuration,
            startAlpha,
            targetAlpha
        );
    }

    public Tween PlayFadeInRippleEffect()
    {
        return PlayFadeRippleEffect(0f, 1f); // Fade-in effect
    }

    public Tween PlayFadeOutRippleEffect()
    {
        return PlayFadeRippleEffect(1f, 0f); // Fade-out effect
    }

    public void DORippleAction(List<TweenCallback> actions, TweenCallback callback)
    {
        if (objTransforms == null || objTransforms.Count == 0) return;

        if (rippleCenterTransform == null)
        {
            AnimationUtils.DORippleAction(
                objTransforms.Cast<object>().ToList(),
                actions,
                ripplePropagationDelay,
                rippleAnimationDuration,
                callback
            );
            return;
        }

        AnimationUtils.DORippleAction(
            objTransforms.Cast<object>().ToList(),
            actions,
            rippleCenterTransform.position,
            ripplePropagationDelay,
            rippleAnimationDuration,
            callback
        );
    }

    public void DORippleSFX()
    {
        var actions = new List<TweenCallback>();
        int sfxCount = 0;
        int step = 0;
        foreach (var objTransform in objTransforms)
        {
            bool isValidStep = step % stepRippleSFX == 0;
            TweenCallback tc = sfxCount < maxRippleSFX  && isValidStep ? () =>
            {
                var pitch = Random.Range(0.9f, 1.1f);
                playSound.Invoke(rippleSFX, pitch);
            }
            : () => { bool i; };

            actions.Add(tc);

            if (isValidStep)
                sfxCount++;

            step++;
        }

        DORippleAction(actions, null);
    }
}
