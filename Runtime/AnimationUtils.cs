using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public static class AnimationUtils
{
    public static Tweener PlayRippleInEffect(
        List<object> objects,
        Vector3 center,
        float propagationDelay = 0.1f,
        float animationDuration = 0.3f,
        Vector3? startScale = null,
        Vector3? targetScale = null,
        Ease easeType = Ease.OutBack)
    {
        // Use Vector3.one as the default target scale
        Vector3 scaleTarget = targetScale ?? Vector3.one;

        Tweener tweener = null;

        // Animate each object
        foreach (var obj in objects)
        {
            if (obj == null) continue;

            Transform objTransform = GetTransform(obj);
            if (objTransform == null) continue;

            // Kill any ongoing animations and reset scale
            objTransform.DOKill();
            objTransform.localScale = startScale ?? Vector3.zero;

            // Calculate distance from the center
            float distance = Vector3.Distance(objTransform.position, center);

            // Calculate delay based on distance
            float delay = distance * propagationDelay;

            // Animate scale
            var t = objTransform.DOScale(scaleTarget, animationDuration)
                                  .SetDelay(delay)
                                  .SetEase(easeType);

            if (tweener == null || t.Delay() > tweener.Delay())
            {
                tweener = t;
            }
        }

        return tweener;
    }

    public static Tweener PlayRippleInEffect(
        List<object> objects,
        float propagationDelay = 0.1f,
        float animationDuration = 0.3f,
        Vector3? startScale = null,
        Vector3? targetScale = null,
        Ease easeType = Ease.OutBack)
    {
        // Use Vector3.one as the default target scale
        Vector3 scaleTarget = targetScale ?? Vector3.one;

        Tweener tweener = null;
        float delay = 0f;

        // Animate each object
        foreach (var obj in objects)
        {
            if (obj == null) continue;

            Transform objTransform = GetTransform(obj);
            if (objTransform == null) continue;

            // Kill any ongoing animations and reset scale
            objTransform.DOKill();
            objTransform.localScale = startScale ?? Vector3.zero;

            // Animate scale
            var t = objTransform.DOScale(scaleTarget, animationDuration)
                                  .SetDelay(delay)
                                  .SetEase(easeType);

            delay += propagationDelay;

            if (tweener == null || t.Delay() > tweener.Delay())
            {
                tweener = t;
            }
        }

        return tweener;
    }

    public static Tweener PlayRippleOutEffect(
    List<object> objects,
    Vector3 center,
    float propagationDelay = 0.1f,
    float animationDuration = 0.3f,
    Vector3? startScale = null,
    Vector3? endScale = null,
    Ease easeType = Ease.InBack)
    {
        // Use Vector3.one as the default start scale and Vector3.zero as the end scale
        Vector3 scaleStart = startScale ?? Vector3.one;
        Vector3 scaleEnd = endScale ?? Vector3.zero;

        Tweener tweener = null;

        // Animate each object
        foreach (var obj in objects)
        {
            if (obj == null) continue;

            Transform objTransform = GetTransform(obj);
            if (objTransform == null) continue;

            // Kill any ongoing animations and reset scale
            objTransform.DOKill();
            objTransform.localScale = scaleStart;

            // Calculate distance from the center
            float distance = Vector3.Distance(objTransform.position, center);

            // Calculate delay based on distance
            float delay = distance * propagationDelay;

            // Animate scale
            var t = objTransform.DOScale(scaleEnd, animationDuration)
                                  .SetDelay(delay)
                                  .SetEase(easeType);

            if (tweener == null || t.Delay() > tweener.Delay())
            {
                tweener = t;
            }
        }

        return tweener;
    }

    public static Tweener PlayRippleOutEffect(
    List<object> objects,
    float propagationDelay = 0.1f,
    float animationDuration = 0.3f,
    Vector3? startScale = null,
    Vector3? endScale = null,
    Ease easeType = Ease.InBack)
    {
        // Use Vector3.one as the default start scale and Vector3.zero as the end scale
        Vector3 scaleStart = startScale ?? Vector3.one;
        Vector3 scaleEnd = endScale ?? Vector3.zero;

        Tweener tweener = null;
        float delay = 0;
        // Animate each object
        foreach (var obj in objects)
        {
            if (obj == null) continue;

            Transform objTransform = GetTransform(obj);
            if (objTransform == null) continue;

            // Kill any ongoing animations and reset scale
            objTransform.DOKill();
            objTransform.localScale = scaleStart;

            // Animate scale
            var t = objTransform.DOScale(scaleEnd, animationDuration)
                                  .SetDelay(delay)
                                  .SetEase(easeType);

            delay += propagationDelay;

            if (tweener == null || t.Delay() > tweener.Delay())
            {
                tweener = t;
            }
        }

        return tweener;
    }

    public static Tweener PlayRipplePulseEffect(
    List<object> objects,
    Vector3 center,
    float propagationDelay = 0.1f,
    float animationDuration = 0.3f,
    Vector3? pulseScale = null,
    Vector3? targetScale = null,
    Ease easeType = Ease.OutBack)
    {
        // Use Vector3.one * 1.1f as the default pulse scale
        Vector3 scalePulse = pulseScale ?? (Vector3.one * 1.1f);

        Tweener tweener = null;

        // Animate each object
        foreach (var obj in objects)
        {
            if (obj == null) continue;

            Transform objTransform = GetTransform(obj);
            if (objTransform == null) continue;

            // Kill any ongoing animations and reset scale
            objTransform.DOKill();
            objTransform.localScale = targetScale ?? Vector3.one;

            // Calculate distance from the center
            float distance = Vector3.Distance(objTransform.position, center);

            // Calculate delay based on distance
            float delay = distance * propagationDelay;

            // Animate scale up and then back to original
            var t = objTransform.DOScale(scalePulse, animationDuration * 0.35f)
                                  .SetDelay(delay)
                                  .OnComplete(() =>
                                      objTransform.DOScale(Vector3.one, animationDuration * 0.65f)
                                                  .SetEase(easeType));

            if (tweener == null || t.Delay() > tweener.Delay())
            {
                tweener = t;
            }
        }

        return tweener;
    }

    public static Tweener PlayRipplePulseEffect(
    List<object> objects,
    float propagationDelay = 0.1f,
    float animationDuration = 0.3f,
    Vector3? pulseScale = null,
    Vector3? targetScale = null,
    Ease easeType = Ease.OutBack)
    {
        // Use Vector3.one * 1.1f as the default pulse scale
        Vector3 scalePulse = pulseScale ?? (Vector3.one * 1.1f);

        Tweener tweener = null;
        float delay = 0;

        // Animate each object
        foreach (var obj in objects)
        {
            if (obj == null) continue;

            Transform objTransform = GetTransform(obj);
            if (objTransform == null) continue;

            // Kill any ongoing animations and reset scale
            objTransform.DOKill();
            objTransform.localScale = targetScale ?? Vector3.one;

            // Animate scale up and then back to original
            var t = objTransform.DOScale(scalePulse, animationDuration * 0.35f)
                                  .SetDelay(delay)
                                  .OnComplete(() =>
                                      objTransform.DOScale(Vector3.one, animationDuration * 0.65f)
                                                  .SetEase(easeType));

            delay += propagationDelay;

            if (tweener == null || t.Delay() > tweener.Delay())
            {
                tweener = t;
            }
        }

        return tweener;
    }

    public static Tweener PlayRippleShakeEffect(
    List<object> objects,
    Vector3 center,
    float propagationDelay = 0.1f,
    float animationDuration = 0.5f,
    float shakeStrength = 5f,
    int shakeVibrato = 5,
    Ease easeType = Ease.OutBack)
    {
        Tweener tweener = null;

        // Animate each object
        foreach (var obj in objects)
        {
            if (obj == null) continue;

            Transform objTransform = GetTransform(obj);
            if (objTransform == null) continue;

            // Kill any ongoing animations and reset position
            objTransform.DOKill();

            // Calculate distance from the center
            float distance = Vector3.Distance(objTransform.position, center);

            // Calculate delay based on distance
            float delay = distance * propagationDelay;

            // Apply smooth shake animation
            var t = objTransform.DOShakePosition(
                duration: animationDuration,
                strength: Vector3.one * shakeStrength,
                vibrato: shakeVibrato,
                randomness: 90,
                snapping: false,
                fadeOut: true,
                randomnessMode: ShakeRandomnessMode.Harmonic
            )
            .SetDelay(delay)
            .SetEase(easeType);

            if (tweener == null || t.Delay() > tweener.Delay())
            {
                tweener = t;
            }
        }

        return tweener;
    }

    public static Tweener PlayRippleShakeEffect(
    List<object> objects,
    float propagationDelay = 0.1f,
    float animationDuration = 0.5f,
    float shakeStrength = 5f,
    int shakeVibrato = 5,
    Ease easeType = Ease.OutBack)
    {
        Tweener tweener = null;
        float delay = 0f;

        // Animate each object
        foreach (var obj in objects)
        {
            if (obj == null) continue;

            Transform objTransform = GetTransform(obj);
            if (objTransform == null) continue;

            // Kill any ongoing animations and reset position
            objTransform.DOKill();

            // Apply smooth shake animation
            var t = objTransform.DOShakePosition(
                duration: animationDuration,
                strength: Vector3.one * shakeStrength,
                vibrato: shakeVibrato,
                randomness: 90,
                snapping: false,
                fadeOut: true,
                randomnessMode: ShakeRandomnessMode.Harmonic
            )
            .SetDelay(delay)
            .SetEase(easeType);

            delay += propagationDelay;

            if (tweener == null || t.Delay() > tweener.Delay())
            {
                tweener = t;
            }
        }

        return tweener;
    }


    public static Tweener PlayFadeRippleEffect(
    List<object> objects,
    Vector3 center,
    float propagationDelay = 0.1f,
    float animationDuration = 0.3f,
    float startAlpha = 0f,
    float targetAlpha = 1f,
    Ease easeType = Ease.Linear)
    {
        Tweener tweener = null;

        foreach (var obj in objects)
        {
            if (obj == null) continue;

            Transform objTransform = GetTransform(obj);
            if (objTransform == null) continue;

            // Check if the object has a CanvasGroup component
            if (!objTransform.TryGetComponent<CanvasGroup>(out var canvasGroup)) continue;

            // Kill any ongoing animations and set starting alpha
            canvasGroup.DOKill();
            canvasGroup.alpha = startAlpha;

            // Calculate distance from the center
            float distance = Vector3.Distance(objTransform.position, center);

            // Calculate delay based on distance
            float delay = distance * propagationDelay;

            // Animate alpha
            var t = canvasGroup.DOFade(targetAlpha, animationDuration)
                               .SetDelay(delay)
                               .SetEase(easeType);

            if (tweener == null || t.Delay() > tweener.Delay())
            {
                tweener = t;
            }
        }

        return tweener;
    }

    public static Tweener PlayFadeRippleEffect(
    List<object> objects,
    float propagationDelay = 0.1f,
    float animationDuration = 0.3f,
    float startAlpha = 0f,
    float targetAlpha = 1f,
    Ease easeType = Ease.Linear)
    {
        Tweener tweener = null;
        float delay = 0f;

        foreach (var obj in objects)
        {
            if (obj == null) continue;

            Transform objTransform = GetTransform(obj);
            if (objTransform == null) continue;

            // Check if the object has a CanvasGroup component
            if (!objTransform.TryGetComponent<CanvasGroup>(out var canvasGroup)) continue;

            // Kill any ongoing animations and set starting alpha
            canvasGroup.DOKill();
            canvasGroup.alpha = startAlpha;

            // Animate alpha
            var t = canvasGroup.DOFade(targetAlpha, animationDuration)
                               .SetDelay(delay)
                               .SetEase(easeType);

            delay += propagationDelay;

            if (tweener == null || t.Delay() > tweener.Delay())
            {
                tweener = t;
            }
        }

        return tweener;
    }

    public static Tweener MoveWithSpeed(object obj, Vector3 targetPosition, float speed, Ease easeType = Ease.OutBounce)
    {
        Transform objTransform = GetTransform(obj);
        float distance = Vector3.Distance(objTransform.position, targetPosition);
        float clampedLogDi = Mathf.Clamp(Mathf.Log(distance), 1, Mathf.Log(distance));
        float duration = clampedLogDi / speed;
        return objTransform.DOMove(targetPosition, duration).SetEase(easeType);
    }

    private static Transform GetTransform(object obj)
    {
        // Try to extract a Transform from the object
        if (obj is Transform transform) return transform;
        if (obj is MonoBehaviour monoBehaviour) return monoBehaviour.transform;
        return null; // Return null if neither
    }


    public static void DORippleAction(
        List<object> objects,
        List<TweenCallback> actions,
        Vector3 center,
        float propagationDelay = 0.1f,
        float animationDuration = 0.3f,
        TweenCallback callback = null)
    {
        if (objects == null || actions == null || objects.Count != actions.Count)
        {
            Debug.LogError("Objects and actions lists must be non-null and of the same length.");
            return;
        }

        float maxDelay = 0f; // Track the max delay to invoke the callback

        for (int i = 0; i < objects.Count; i++)
        {
            if (objects[i] == null || actions[i] == null) continue;

            Transform objTransform = GetTransform(objects[i]);
            if (objTransform == null) continue;

            // Calculate distance from center
            float distance = Vector3.Distance(objTransform.position, center);

            // Compute delay based on distance
            float delay = distance * propagationDelay;
            maxDelay = Mathf.Max(maxDelay, delay);

            // Invoke action with delay
            DOVirtual.DelayedCall(delay, actions[i]);
        }

        // Invoke the callback at the end of the ripple effect
        if (callback != null)
        {
            DOVirtual.DelayedCall(maxDelay + animationDuration, callback);
        }
    }

    public static void DORippleAction(
        List<object> objects,
        List<TweenCallback> actions,
        float propagationDelay = 0.1f,
        float animationDuration = 0.3f,
        TweenCallback callback = null)
    {
        if (objects == null || actions == null || objects.Count != actions.Count)
        {
            Debug.LogError("Objects and actions lists must be non-null and of the same length.");
            return;
        }

        float maxDelay = 0f; // Track the max delay to invoke the callback
        float delay = 0f;

        for (int i = 0; i < objects.Count; i++)
        {
            if (objects[i] == null || actions[i] == null) continue;

            Transform objTransform = GetTransform(objects[i]);
            if (objTransform == null) continue;

            maxDelay = Mathf.Max(maxDelay, delay);

            // Invoke action with delay
            DOVirtual.DelayedCall(delay, actions[i]);

            delay += propagationDelay;
        }

        // Invoke the callback at the end of the ripple effect
        if (callback != null)
        {
            DOVirtual.DelayedCall(maxDelay + animationDuration, callback);
        }
    }
}
