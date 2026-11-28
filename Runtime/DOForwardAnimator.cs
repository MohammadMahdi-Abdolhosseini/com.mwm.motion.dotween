using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class DOForwardAnimator : MonoBehaviour
{
    public enum Axis
    {
        X,
        Y,
        Z,
        NegativeX,
        NegativeY,
        NegativeZ
    }

    [Header("Movement")]
    public Axis axis = Axis.Z;
    public float distance = 1f;
    public UnityEvent OnMoveStart;
    public UnityEvent OnMoveEnd;
    public UnityEvent OnMove90percentEnd;

    [Header("Animation")]
    public float duration = 0.5f;
    public float delay = 0f;
    public Ease ease = Ease.OutBack;

    [SerializeField] bool moveOnStart = false;

    Vector3 endPos;
    Vector3 startPos;
    Tween moveTween;

    void OnEnable()
    {
        if (moveOnStart)
            MoveIn();
    }

    void OnDisable()
    {
        KillTween();
    }

    void KillTween()
    {
        if (moveTween != null && moveTween.IsActive())
            moveTween.Kill();

        moveTween = null;
    }

    Vector3 GetAxisVector()
    {
        return axis switch
        {
            Axis.X => Vector3.right,
            Axis.Y => Vector3.up,
            Axis.Z => Vector3.forward,
            Axis.NegativeX => Vector3.left,
            Axis.NegativeY => Vector3.down,
            Axis.NegativeZ => Vector3.back,
            _ => Vector3.forward,
        };
    }

    public Tween MoveIn()
    {
        KillTween();

        endPos = Vector3.zero;
        startPos = endPos - GetAxisVector() * distance;
        transform.localPosition = startPos;

        OnMoveStart?.Invoke();

        bool invoked90Percent = false;

        moveTween = transform
            .DOLocalMove(endPos, duration)
            .SetEase(ease)
            .SetDelay(delay)
            .OnUpdate(() =>
            {
                if (invoked90Percent)
                    return;

                if (moveTween.ElapsedPercentage() >= 0.9f)
                {
                    invoked90Percent = true;
                    OnMove90percentEnd?.Invoke();
                }
            })
            .OnComplete(() =>
            {
                moveTween = null;
                OnMoveEnd?.Invoke();
            });

        return moveTween;
    }

    public Tween MoveOut()
    {
        KillTween();

        OnMoveStart?.Invoke();

        moveTween = transform
            .DOLocalMove(startPos, duration)
            .SetEase(ease)
            .SetDelay(delay)
            .OnComplete(() =>
            {
                moveTween = null;
                OnMoveEnd?.Invoke();
            });

        return moveTween;
    }
}
