using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class DOFadeAnimator : MonoBehaviour
{
    [Range(0f, 1f)] public float startAlpha = 0f;
    [Range(0f, 1f)] public float endAlpha = 1f;
    public float duration = 0.5f;
    public float delay = 0f;
    [SerializeField] bool fadeOnStart = false;

    private Image image;
    private CanvasGroup canvasGroup;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        image = GetComponent<Image>();
        canvasGroup = GetComponent<CanvasGroup>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // If none of the visual components are present, add a CanvasGroup for UI-like fade control.
        if (image == null && canvasGroup == null && spriteRenderer == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        SetAlpha(startAlpha);
        if (fadeOnStart)
            FadeIn();
    }

    public Tween FadeIn()
    {
        KillTween();
        return FadeTo(endAlpha);
    }

    public Tween FadeOut()
    {
        KillTween();
        return FadeTo(startAlpha);
    }

    private Tween FadeTo(float targetAlpha)
    {
        if (canvasGroup != null)
            return canvasGroup.DOFade(targetAlpha, duration).SetDelay(delay);

        if (image != null)
            return image.DOFade(targetAlpha, duration).SetDelay(delay);

        if (spriteRenderer != null)
            return spriteRenderer.DOFade(targetAlpha, duration).SetDelay(delay);

        return null;
    }

    private void SetAlpha(float alpha)
    {
        if (canvasGroup != null)
            canvasGroup.alpha = alpha;
        else if (image != null)
        {
            var color = image.color;
            color.a = alpha;
            image.color = color;
        }
        else if (spriteRenderer != null)
        {
            var color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
    }

    private void KillTween()
    {
        if (canvasGroup != null)
            DOTween.Kill(canvasGroup);

        if (image != null)
            DOTween.Kill(image);

        if (spriteRenderer != null)
            DOTween.Kill(spriteRenderer);
    }

#if UNITY_EDITOR
    [ContextMenu("Set Start Alpha")]
    private void SetStartAlpha()
    {
        if (canvasGroup != null) startAlpha = canvasGroup.alpha;
        else if (image != null) startAlpha = image.color.a;
        else if (spriteRenderer != null) startAlpha = spriteRenderer.color.a;
        EditorUtility.SetDirty(this);
    }

    [ContextMenu("Set End Alpha")]
    private void SetEndAlpha()
    {
        if (canvasGroup != null) endAlpha = canvasGroup.alpha;
        else if (image != null) endAlpha = image.color.a;
        else if (spriteRenderer != null) endAlpha = spriteRenderer.color.a;
        EditorUtility.SetDirty(this);
    }

    [ContextMenu("Reset Alpha")]
    private void ResetAlpha()
    {
        SetAlpha(endAlpha);
        EditorUtility.SetDirty(this);
    }
#endif
}
