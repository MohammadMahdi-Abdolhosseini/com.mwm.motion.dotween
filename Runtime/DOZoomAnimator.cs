using DG.Tweening;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class DOZoomAnimator : MonoBehaviour
{
    public Vector3 startScale = Vector3.zero;
    public Vector3 endScale = Vector3.one;
    public float duration = 0.5f;
    public float delay = 0f;

    [SerializeField] private bool zoomOnStart = false;
    [SerializeField] private Transform targetTransform;

    private void OnEnable()
    {
        if (targetTransform == null)
            targetTransform = transform;

        targetTransform.localScale = startScale;

        if (zoomOnStart)
            ZoomIn();
    }

    /// <summary>Scale from startScale to endScale</summary>
    public Tween ZoomIn()
    {
        targetTransform.DOKill();
        return targetTransform
            .DOScale(endScale, duration)
            .SetEase(Ease.OutBack)
            .SetDelay(delay);
    }

    /// <summary>Scale from endScale back to startScale</summary>
    public Tween ZoomOut()
    {
        targetTransform.DOKill();
        return targetTransform
            .DOScale(startScale, duration)
            .SetEase(Ease.InBack)
            .SetDelay(delay);
    }

#if UNITY_EDITOR
    [ContextMenu("SetStartScale")]
    private void SetStartScale()
    {
        if (targetTransform == null) targetTransform = transform;
        startScale = targetTransform.localScale;
        EditorUtility.SetDirty(this);
    }

    [ContextMenu("SetEndScale")]
    private void SetEndScale()
    {
        if (targetTransform == null) targetTransform = transform;
        endScale = targetTransform.localScale;
        EditorUtility.SetDirty(this);
    }

    [ContextMenu("ResetScale")]
    private void ResetScale()
    {
        if (targetTransform == null) targetTransform = transform;
        targetTransform.localScale = endScale;
        EditorUtility.SetDirty(this);
    }
#endif
}
