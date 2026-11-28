using DG.Tweening;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(RectTransform))]
public class DOAnchorPosAnimator : MonoBehaviour
{
    public Vector3 startPos;
    public Vector3 endPos;
    public float duration = 0.5f;
    public float delay = 0f;

    [SerializeField] bool moveOnStart = false;
    [SerializeField] RectTransform rectTransform;
    [SerializeField] Ease moveInEase = Ease.OutBack;

    private void OnEnable()
    {
        rectTransform.anchoredPosition = startPos;
        if (moveOnStart) MoveIn();
    }

    public Tween MoveIn()
    {
        rectTransform.DOKill();
        return rectTransform
            .DOAnchorPos(endPos, duration)
            .SetEase(moveInEase)
            .SetDelay(delay);
    }

    public Tween MoveOut()
    {
        rectTransform.DOKill();
        return rectTransform
            .DOAnchorPos(startPos, duration)
            .SetEase(Ease.InBack)
            .SetDelay(delay);
    }

#if UNITY_EDITOR
    [ContextMenu("SetStartPos")]
    private void SetStartPos()
    {
        startPos = rectTransform.anchoredPosition;
        EditorUtility.SetDirty(this);
    }

    [ContextMenu("SetEndPos")]
    private void SetEndPos()
    {
        endPos = rectTransform.anchoredPosition;
        EditorUtility.SetDirty(this);
    }

    [ContextMenu("ResetPos")]
    private void ResetPos()
    {
        rectTransform.anchoredPosition = endPos;
        EditorUtility.SetDirty(this);
    }
#endif
}
