using DG.Tweening;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class DOMoveAnimator : MonoBehaviour
{
    public Vector3 startPos;
    public Vector3 endPos;
    public float duration = 0.5f;
    public float delay = 0f;
    [SerializeField] bool moveOnStart = false;

    private void Start()
    {
        transform.position = startPos;
        if (moveOnStart) MoveIn();
    }

    public Tween MoveIn()
    {
        transform.DOKill();
        return transform
            .DOMove(endPos, duration)
            .SetEase(Ease.OutBack)
            .SetDelay(delay);
    }

    public Tween MoveOut()
    {
        transform.DOKill();
        return transform
            .DOMove(startPos, duration)
            .SetEase(Ease.OutBack)
            .SetDelay(delay);
    }

#if UNITY_EDITOR
    [ContextMenu("SetStartPos")]
    private void SetStartPos()
    {
        startPos = transform.position;
        EditorUtility.SetDirty(this);
    }

    [ContextMenu("SetEndPos")]
    private void SetEndPos()
    {
        endPos = transform.position;
        EditorUtility.SetDirty(this);
    }

    [ContextMenu("ResetPos")]
    private void ResetPos()
    {
        transform.position = endPos;
        EditorUtility.SetDirty(this);
    }
#endif
}
