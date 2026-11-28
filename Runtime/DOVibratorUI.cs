using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class DOVibratorUI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private RectTransform target;

    [Header("Shake Settings")]
    [SerializeField] private float strength = 15f;
    [SerializeField] private int vibrato = 10;
    [SerializeField] private float randomness = 90f;
    [SerializeField] private bool snapping = false;
    [SerializeField] private bool fadeOut = true;
    [SerializeField] private float shakeDuration = 0.1f;

    [SerializeField] private UnityEvent onStep = new();
    [SerializeField] private UnityEvent onEnd = new();

    private bool isVibrating = false;
    private Tween shakeTween;
    private Vector3 initPos;

    private void Start()
    {
        if (target) initPos = target.anchoredPosition;
    }

    public void Vibrate()
    {
        if (target == null || isVibrating) return;

        Stop(); // Ensure no previous vibration is running
        isVibrating = true;

        StartNextShake();
    }

    private void StartNextShake()
    {
        if (!isVibrating) return;

        // Randomize some parameters for variation
        float randomStrength = strength * Random.Range(0.8f, 1.2f);
        int randomVibrato = Mathf.Max(1, Mathf.RoundToInt(vibrato * Random.Range(0.8f, 1.2f)));
        float randomRand = randomness * Random.Range(0.8f, 1.2f);

        shakeTween?.Kill();
        shakeTween = target.DOShakeAnchorPos(
            shakeDuration,
            randomStrength,
            randomVibrato,
            randomRand,
            snapping,
            fadeOut
        ).SetUpdate(true)
         .OnStart(() =>
         {
             PlayStepFX();
         })
         .OnComplete(() =>
         {
             StartNextShake(); // loop next randomized shake
         });
    }

    private void PlayStepFX()
    {
        onStep.Invoke();
    }

    private void OnDisable() => Stop();

    public void Stop()
    {
        if (!isVibrating) return;
        isVibrating = false;

        CancelInvoke(); // stop any scheduled step FX (if used)
        shakeTween?.Kill();
        if (target)
        {
            target.anchoredPosition = initPos;
            target.localScale = Vector3.one;
        }

        onEnd.Invoke();
    }
}
