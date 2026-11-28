using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public static class ScrollRectExtensions
{
    /// <summary>
    /// Move the scroll rect so the target Transform is visible.
    /// </summary>
    /// <param name="scrollRect">The ScrollRect to move.</param>
    /// <param name="target">The target Transform that lives under the content.</param>
    /// <param name="smoothMove">Use DOTween smoothing if true.</param>
    /// <param name="duration">Tween duration in seconds (used only when smoothMove = true).</param>
    public static void MoveTo(this ScrollRect scrollRect, Transform target, bool smoothMove = false, float duration = 0.5f)
    {
        if (target == null) return;
        if (!target.TryGetComponent<RectTransform>(out var targetRect)) return;
        scrollRect.MoveTo(targetRect, smoothMove, duration);
    }

    public static void MoveToVer2(this ScrollRect scrollRect, Transform target, bool smoothMove = false, float duration = 0.5f)
    {
        if (target == null) return;
        if (!target.TryGetComponent<RectTransform>(out var targetRect)) return;
        scrollRect.MoveToVer2(targetRect, smoothMove, duration);
    }

    /// <summary>
    /// Move the scroll rect so the target RectTransform is visible.
    /// </summary>
    /// <param name="scrollRect">The ScrollRect to move.</param>
    /// <param name="targetRect">The target RectTransform that lives under the content.</param>
    /// <param name="smoothMove">Use DOTween smoothing if true.</param>
    /// <param name="duration">Tween duration in seconds (used only when smoothMove = true).</param>
    public static void MoveTo(this ScrollRect scrollRect, RectTransform targetRect, bool smoothMove = false, float duration = 0.5f)
    {
        if (scrollRect == null || scrollRect.content == null || targetRect == null)
        {
            Debug.LogWarning("ScrollRect, Content, or Target is missing.");
            return;
        }

        // Calculate the position of the target relative to the content
        Vector2 viewportLocalPosition = scrollRect.viewport.InverseTransformPoint(scrollRect.transform.position);
        Vector2 targetLocalPosition = scrollRect.viewport.InverseTransformPoint(targetRect.position);

        // Calculate the difference between the target and the viewport center
        Vector2 difference = targetLocalPosition - viewportLocalPosition;

        // Calculate the normalized position for the scroll rect
        Vector2 contentSize = scrollRect.content.rect.size;
        Vector2 viewportSize = scrollRect.viewport.rect.size;

        Vector2 normalizedPosition = scrollRect.normalizedPosition - new Vector2(
            difference.x / (contentSize.x - viewportSize.x),
            -difference.y / (contentSize.y - viewportSize.y)
        );

        // Clamp normalized position to ensure it stays between 0 and 1
        normalizedPosition = new Vector2(
            Mathf.Clamp01(normalizedPosition.x),
            Mathf.Clamp01(normalizedPosition.y)
        );

        if (!scrollRect.horizontal)
            normalizedPosition.x = scrollRect.normalizedPosition.x;

        if (!scrollRect.vertical)
            normalizedPosition.y = scrollRect.normalizedPosition.y;

        if (smoothMove)
        {
            // Kill any existing tweens targeting this ScrollRect to avoid conflicts
            DOTween.Kill(scrollRect);

            // DOTween extension for ScrollRect: DONormalizedPos
            scrollRect.DONormalizedPos(normalizedPosition, duration).SetEase(Ease.OutCubic).SetId(scrollRect);
        }
        else
        {
            scrollRect.normalizedPosition = normalizedPosition;
        }
    }

    public static void MoveToVer2(this ScrollRect scrollRect, RectTransform target,
    bool smooth = false, float duration = 0.5f)
    {
        Canvas.ForceUpdateCanvases();

        var content = scrollRect.content;
        var viewport = scrollRect.viewport;

        Bounds contentBounds =
            RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, content);

        Bounds targetBounds =
            RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, target);

        Vector2 normalized = scrollRect.normalizedPosition;

        if (scrollRect.horizontal)
        {
            float hiddenWidth = contentBounds.size.x - viewport.rect.width;

            if (hiddenWidth > 0)
            {
                float offset =
                    targetBounds.center.x - viewport.rect.center.x;

                normalized.x += offset / hiddenWidth;
            }
        }

        if (scrollRect.vertical)
        {
            float hiddenHeight = contentBounds.size.y - viewport.rect.height;

            if (hiddenHeight > 0)
            {
                float offset =
                    targetBounds.center.y - viewport.rect.center.y;

                normalized.y -= offset / hiddenHeight;
            }
        }

        normalized.x = Mathf.Clamp01(normalized.x);
        normalized.y = Mathf.Clamp01(normalized.y);

        if (smooth)
        {
            DOTween.Kill(scrollRect);
            scrollRect.DONormalizedPos(normalized, duration)
                .SetEase(Ease.OutCubic)
                .SetId(scrollRect);
        }
        else
        {
            scrollRect.normalizedPosition = normalized;
        }
    }
}
