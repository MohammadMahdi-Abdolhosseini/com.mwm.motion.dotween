using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class CounterUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMesh;
    public float yPosAnimation = 25f;
    public float scaleAnimation = 1.2f;

    [SerializeField] private UnityEvent onCountStep = new();
    [SerializeField] private UnityEvent onCountEnd = new();
    [SerializeField] private UnityEvent<AudioClip, float> playSound = new();
    [SerializeField] private AudioClip countUpSFX;
    [SerializeField] private AudioClip endSFX;

    private int currentCount = 0;
    private Tween countTween;
    public bool isCounting = false;
    private bool isUpCounter = true;

    public int CurrentCount => currentCount;

    public void CountTo(int endValue, float duration, float delay = 0, System.Action onComplete = null, bool signed = false)
    {
        if (currentCount == endValue) duration = 0.1f;

        countTween?.Kill(); // Stop any active animation
        StopAllCoroutines(); // Prevent multiple audio loops
        CancelInvoke(nameof(PlayCountUpSFX)); // Stop previous random sounds

        int startValue = currentCount;
        isCounting = true;

        countTween = DOTween.To(() => startValue, x =>
        {
            currentCount = x;
            textMesh.text = signed? currentCount.ToString("+0;-0;0") : currentCount.ToString();
        }, endValue, duration)
        //.SetEase(Ease.OutQuad)
        .SetDelay(delay)
        .OnStart(() =>
        {
            isUpCounter = endValue - currentCount > 0;
            PlayCountUpSFX();
        })
        .OnComplete(() =>
        {
            isCounting = false;
            if (endSFX) playSound.Invoke(endSFX, 1f);
            onCountEnd.Invoke();
            onComplete?.Invoke();
        });

    }

    private void PlayCountUpSFX()
    {
        if (!isCounting || countTween == null) return; // Stop if counting is done or tween is null

        // Calculate progress (0 = start, 1 = end)
        float progress = countTween.ElapsedPercentage();

        // Increase pitch as count progresses
        float pitch = Mathf.Lerp(0.8f, 1.1f, progress);

        // Play sound with adjusted pitch
        if (countUpSFX) playSound.Invoke(countUpSFX, pitch);

        // Kill any previous animations to prevent stacking
        textMesh.transform.DOKill(true);

        int upDir = isUpCounter ? 1 : -1;

        // Apply small bounce effect (scale + position shift)
        textMesh.rectTransform.DOAnchorPosY(yPosAnimation * upDir, 0.05f).SetEase(Ease.OutQuad) // Move up slightly
            .OnComplete(() => textMesh.rectTransform.DOAnchorPosY(0, 0.5f).SetEase(Ease.OutBounce)); // Bounce back down

        textMesh.transform.DOScale(scaleAnimation, 0.05f).SetEase(Ease.OutQuad)
            .OnComplete(() => textMesh.transform.DOScale(1f, 1.5f).SetEase(Ease.OutElastic));

        onCountStep.Invoke();

        // Schedule the next sound at a random interval (faster near the end)
        float nextInterval = Mathf.Lerp(0.12f, 0.1f, progress);
        Invoke(nameof(PlayCountUpSFX), nextInterval);
    }



    private void OnDisable()
    {
        countTween?.Kill();
        CancelInvoke(nameof(PlayCountUpSFX));
        isCounting = false;
    }

    public void ResetCounter(int target = 0)
    {
        if (countTween != null) countTween.Kill();
        CancelInvoke(nameof(PlayCountUpSFX)); // Stop random sounds
        isCounting = false;
        currentCount = target;
        textMesh.text = currentCount.ToString();
    }

    public void Test()
    {
        ResetCounter();
        CountTo(47884, 4);
    }
}
