using UnityEngine;
using DG.Tweening;

public static class RectTransformExtensions
{
    /// <summary>
    /// Match the size of this RectTransform to the target Transform.
    /// </summary>
    /// <param name="rect">The RectTransform to resize.</param>
    /// <param name="target">The target Transform (must have RectTransform)</param>
    /// <param name="smooth">Use DOTween animation if true.</param>
    /// <param name="duration">Tween duration if smooth = true.</param>
    /// <param name="matchWidth">Match width?</param>
    /// <param name="matchHeight">Match height?</param>
    public static void MatchSizeTo(
        this RectTransform rect,
        Transform target,
        bool smooth = false,
        float duration = 0.3f,
        bool matchWidth = true,
        bool matchHeight = true)
    {
        if (target == null) return;

        if (!target.TryGetComponent<RectTransform>(out var targetRect))
        {
            Debug.LogWarning("MatchSizeTo: Target Transform does not contain RectTransform.");
            return;
        }

        rect.MatchSizeTo(targetRect, smooth, duration, matchWidth, matchHeight);
    }


    /// <summary>
    /// Match the size (width & height) of this RectTransform to the target.
    /// </summary>
    /// <param name="rect">The RectTransform to resize.</param>
    /// <param name="target">The target RectTransform to match.</param>
    /// <param name="smooth">Use DOTween animation if true.</param>
    /// <param name="duration">Tween duration (only used if smooth = true)</param>
    /// <param name="matchWidth">Match width?</param>
    /// <param name="matchHeight">Match height?</param>
    public static void MatchSizeTo(
        this RectTransform rect,
        RectTransform target,
        bool smooth = false,
        float duration = 0.3f,
        bool matchWidth = true,
        bool matchHeight = true)
    {
        if (rect == null || target == null)
        {
            Debug.LogWarning("MatchSizeTo: RectTransform or target is null.");
            return;
        }

        Vector2 targetSize = target.rect.size;
        Vector2 currentSize = rect.sizeDelta;

        // Build new size
        Vector2 newSize = new Vector2(
            matchWidth ? targetSize.x : currentSize.x,
            matchHeight ? targetSize.y : currentSize.y
        );

        if (smooth)
        {
            // Kill previous tween on this RectTransform (optional but nice)
            DOTween.Kill(rect);

            rect.DOSizeDelta(newSize, duration)
                .SetEase(Ease.OutCubic)
                .SetId(rect);
        }
        else
        {
            rect.sizeDelta = newSize;
        }
    }
}
