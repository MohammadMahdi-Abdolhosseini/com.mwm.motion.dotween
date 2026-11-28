using UnityEngine;
using DG.Tweening;

public class DOLoadingRotation : MonoBehaviour
{
    public float duration = 1f;

    private Tween rotationTween;

    private void Start()
    {
        rotationTween = transform
            .DOLocalRotate(new Vector3(0f, 0f, 360f), duration, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart)
            .SetUpdate(true); // Unscaled time
    }

    private void OnDestroy()
    {
        rotationTween?.Kill();
    }
}
