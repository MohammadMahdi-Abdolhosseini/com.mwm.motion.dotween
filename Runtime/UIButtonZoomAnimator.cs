using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(RectTransform))]
public class UIButtonZoomAnimator : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ISubmitHandler, IPointerClickHandler
{
    [SerializeField] private UnityEvent<AudioClip> playSound = new();

    [System.Flags]
    public enum ButtonEvents
    {
        None = 0,
        PointerDown = 1 << 0,
        PointerUp = 1 << 1,
        Click = 1 << 2,
        PointerEnter = 1 << 3,
        PointerExit = 1 << 4,
        Submit = 1 << 5 // keyboard/controller submit
    }

    [System.Flags]
    public enum AnimationType
    {
        None = 0,
        Scale = 1 << 0,
        Move = 1 << 1,
        Color = 1 << 2,
    }

    [Header("Mode")]
    public ButtonEvents respondTo = ButtonEvents.PointerDown | ButtonEvents.PointerUp | ButtonEvents.PointerExit;

    [Header("Animation")]
    public AnimationType animationType = AnimationType.Scale;

    [Header("Scale Range (target multipliers)")]
    [Tooltip("Scale multiplier when pressed (e.g. 0.95 => slightly smaller)")]
    public float pressedScale = 0.95f;
    [Tooltip("Scale multiplier used briefly for click feedback (e.g. 1.05 => small pop)")]
    public float clickScale = 1.05f;
    [Tooltip("Hover scale multiplier (0 = disabled)")]
    public float hoverScale = 1.02f;

    [Header("Move")]
    public Vector2 pressedOffset = new(0, -10);
    public Vector2 hoverOffset = new(0, 2);
    public Vector2 clickOffset = new(0, 5);

    [Header("Color")]
    [SerializeField] Graphic targetGraphic;
    public Color hoverColor = Color.white;

    [Header("Timing")]
    public float duration = 0.12f;
    public Ease ease = Ease.OutSine;
    public bool useUnscaledTime = false;

    [Header("Behavior")]
    [Tooltip("Return to original scale on disable/enable")]
    public bool resetOnDisable = true;
    [Tooltip("Kill any playing tween before starting a new one")]
    public bool killExistingTweens = true;

    [SerializeField] RectTransform rt;
    Vector3 baseScale;
    Tween activeTween;
    Tween colorTween;
    Button btn;
    bool pressed = false;
    bool clicked = false;
    bool hovered;
    Vector2 basePosition;
    Color baseColor;

    [Header("SFX")]
    public AudioClip onPointerDownSFX;
    public AudioClip onPointerUpSFX;
    public AudioClip onClickSFX;
    public AudioClip onPointerEnterSFX;
    public AudioClip onPointerExitSFX;

    void Awake()
    {
        if (rt == null) rt = GetComponent<RectTransform>();
        baseScale = rt.localScale.magnitude <= 0.1f ? Vector3.one : rt.localScale;
        basePosition = rt.anchoredPosition;
        btn = GetComponent<Button>();
        if (targetGraphic == null)
            targetGraphic = GetComponent<Graphic>();

        if (targetGraphic != null)
            baseColor = targetGraphic.color;
    }

    void OnDisable()
    {
        if (resetOnDisable)
        {
            KillActive();
            rt.localScale = baseScale;
            rt.anchoredPosition = basePosition;
            if (targetGraphic != null)
                targetGraphic.color = baseColor;
        }
    }

    // Public API - you can call these manually too
    public void PlayPressed()
    {
        if (!IsBtnInteractable()) return;
        if (!HasEvent(ButtonEvents.PointerDown)) return;

        TweenTo(
            baseScale * pressedScale,
            basePosition + pressedOffset,
            hovered ? hoverColor : baseColor,
            duration);
        pressed = true;
        clicked = false;
        if (onPointerDownSFX) playSound.Invoke(onPointerDownSFX);
    }

    public void PlayReleased()
    {
        if (!IsBtnInteractable()) return;
        if (!HasEvent(ButtonEvents.PointerUp)) return;
        TweenTo(
            baseScale,
            basePosition,
            hovered ? hoverColor : baseColor,
            duration);
        pressed = false;
        if (onPointerUpSFX) playSound.Invoke(onPointerUpSFX);
    }

    public void PlayClick()
    {
        if (!IsBtnInteractable()) return;
        if (!HasEvent(ButtonEvents.Click)) return;

        if (killExistingTweens)
            KillActive();

        Sequence s = DOTween.Sequence();

        // Animate to click state
        bool hasTween = false;

        if ((animationType & AnimationType.Scale) != 0)
        {
            s.Append(rt.DOScale(baseScale * clickScale, duration).SetEase(ease));
            hasTween = true;
        }

        if ((animationType & AnimationType.Move) != 0)
        {
            if (hasTween)
                s.Join(rt.DOAnchorPos(basePosition + clickOffset, duration).SetEase(ease));
            else
            {
                s.Append(rt.DOAnchorPos(basePosition + clickOffset, duration).SetEase(ease));
                hasTween = true;
            }
        }

        // Animate back to normal
        hasTween = false;

        if ((animationType & AnimationType.Scale) != 0)
        {
            s.Append(rt.DOScale(baseScale, duration).SetEase(ease));
            hasTween = true;
        }

        if ((animationType & AnimationType.Move) != 0)
        {
            if (hasTween)
                s.Join(rt.DOAnchorPos(basePosition, duration).SetEase(ease));
            else
                s.Append(rt.DOAnchorPos(basePosition, duration).SetEase(ease));
        }

        s.SetUpdate(useUnscaledTime);

        s.OnComplete(() =>
        {
            OnClickCompleted();
        });

        activeTween = s;
        clicked = true;

        if (onClickSFX) playSound.Invoke(onClickSFX);
    }

    private void OnClickCompleted()
    {
        clicked = false;

        if (hovered)
            PlayHover();
        else
            PlayHoverExit();
    }

    public void PlayHover()
    {
        if (!IsBtnInteractable()) return;
        if (!HasEvent(ButtonEvents.PointerEnter) || hoverScale <= 0f) return;
        TweenTo(
            baseScale * hoverScale,
            basePosition + hoverOffset,
            hoverColor,
            duration);
        if (onPointerEnterSFX) playSound.Invoke(onPointerEnterSFX);
    }

    public void PlayHoverExit()
    {
        if (!IsBtnInteractable()) return;
        if (!HasEvent(ButtonEvents.PointerExit)) return;
        TweenTo(
            baseScale,
            basePosition,
            baseColor,
            duration);
        if (onPointerExitSFX) playSound.Invoke(onPointerExitSFX);
    }

    // Core tweener
    void TweenTo(Vector3 targetScale, Vector2 targetPosition, Color targetColor, float t)
    {
        if (killExistingTweens)
            KillActive();

        Sequence seq = DOTween.Sequence();

        bool hasTween = false;

        if ((animationType & AnimationType.Scale) != 0)
        {
            seq.Append(rt.DOScale(targetScale, t).SetEase(ease));
            hasTween = true;
        }

        if ((animationType & AnimationType.Move) != 0)
        {
            if (hasTween)
                seq.Join(rt.DOAnchorPos(targetPosition, t).SetEase(ease));
            else
                seq.Append(rt.DOAnchorPos(targetPosition, t).SetEase(ease));
        }

        if ((animationType & AnimationType.Color) != 0 && targetGraphic != null)
        {

            colorTween?.Kill();
            colorTween = targetGraphic
                .DOColor(targetColor, duration)
                .SetEase(ease)
                .SetUpdate(useUnscaledTime);
        }

        seq.SetUpdate(useUnscaledTime);

        activeTween = seq;
    }

    void KillActive()
    {
        if (activeTween != null && activeTween.IsActive())
        {
            activeTween.Kill();
            activeTween = null;
        }
    }

    bool HasEvent(ButtonEvents evt)
    {
        return (respondTo & evt) == evt;
    }

    // --- Pointer / Input Handlers ---
    public void OnPointerDown(PointerEventData eventData)
    {
        if (HasEvent(ButtonEvents.PointerDown)) PlayPressed();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (HasEvent(ButtonEvents.PointerUp)) PlayReleased();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovered = true;
        if (clicked) return;
        if (HasEvent(ButtonEvents.PointerEnter)) PlayHover();
        if (pressed) PlayPressed();

    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovered = false;
        if (clicked) return;
        if (HasEvent(ButtonEvents.PointerExit)) PlayHoverExit();
        if (pressed) PlayHoverExit();
    }

    // UI Submit (keyboard/controller) - treat like a click
    public void OnSubmit(BaseEventData eventData)
    {
        if (HasEvent(ButtonEvents.Submit)) PlayClick();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (HasEvent(ButtonEvents.Click)) PlayClick();
    }

    private bool IsBtnInteractable()
    {
        if (btn == null) return true;

        return btn.interactable && btn.enabled;
    }

    // Optional helper to wire up regular Button.onClick to PlayClick if desired
#if UNITY_EDITOR
    // Expose a method that can be assigned in the inspector to Button.onClick
    [ContextMenu("PlayClick (editor)")]
    public void EditorPlayClick() => PlayClick();
#endif
}
