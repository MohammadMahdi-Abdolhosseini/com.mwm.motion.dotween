using Mwm.Tick;
using UnityEngine;
using DG.Tweening;

public class DOLoopAxisScale : MonoBehaviour, ITickable
{
    [SerializeField, Tooltip("Optional scene-local override. Uses GameTick when unassigned.")]
    private FixedTickDriver tickDriver;
    private TickScheduler registeredScheduler;

    [Header("X Axis Scale")]
    public bool scaleX = true;
    public bool randomizeX = false;
    public float xMin = 0.8f;
    public float xMax = 1.2f;
    public float xDuration = 2f;

    [Header("Y Axis Scale")]
    public bool scaleY = true;
    public bool randomizeY = false;
    public float yMin = 0.8f;
    public float yMax = 1.2f;
    public float yDuration = 2f;

    [Header("Z Axis Scale")]
    public bool scaleZ = true;
    public bool randomizeZ = false;
    public float zMin = 0.8f;
    public float zMax = 1.2f;
    public float zDuration = 2f;

    [Header("Tween Settings")]
    public Ease easeType = Ease.InOutSine;

    private Vector3 _startScale, _currentScale;
    private Tween xTween, yTween, zTween;

    public bool IsActive => gameObject.activeInHierarchy && enabled;

    private bool isInitialized = false;

    void Start()
    {
        _startScale = transform.localScale;
        _currentScale = _startScale;

        StartXScale();
        StartYScale();
        StartZScale();

        isInitialized = true;
        if (isActiveAndEnabled) RegisterTick();
    }

    private void OnEnable()
    {
        if (!isInitialized) return;
        RegisterTick();
    }

    private void RegisterTick()
    {
        registeredScheduler = tickDriver ? tickDriver.Scheduler : null;
        if (registeredScheduler != null) registeredScheduler.Register(this);
        else GameTick.Register(this, priority: TickPriority.Critical);
    }

    private void OnDisable()
    {
        if (registeredScheduler != null) registeredScheduler.Unregister(this);
        else GameTick.Unregister(this);
        registeredScheduler = null;
    }

    private void StartXScale()
    {
        if (!scaleX) return;

        xTween?.Kill();

        float rawTarget = GetBound(_currentScale.x, xMin, xMax, _startScale.x);
        rawTarget = Randomize(rawTarget, randomizeX);
        float duration = Randomize(xDuration, randomizeX);

        xTween = DOTween.To(() => _currentScale.x, x => _currentScale.x = x, rawTarget, duration)
            .SetEase(easeType)
            .OnComplete(StartXScale);
    }

    private void StartYScale()
    {
        if (!scaleY) return;

        yTween?.Kill();

        float rawTarget = GetBound(_currentScale.y, yMin, yMax, _startScale.y);
        rawTarget = Randomize(rawTarget, randomizeY);
        float duration = Randomize(yDuration, randomizeY);

        yTween = DOTween.To(() => _currentScale.y, y => _currentScale.y = y, rawTarget, duration)
            .SetEase(easeType)
            .OnComplete(StartYScale);
    }

    private void StartZScale()
    {
        if (!scaleZ) return;

        zTween?.Kill();

        float rawTarget = GetBound(_currentScale.z, zMin, zMax, _startScale.z);
        rawTarget = Randomize(rawTarget, randomizeZ);
        float duration = Randomize(zDuration, randomizeZ);

        zTween = DOTween.To(() => _currentScale.z, z => _currentScale.z = z, rawTarget, duration)
            .SetEase(easeType)
            .OnComplete(StartZScale);
    }

    private float Randomize(float value, bool randomize)
    {
        if (!randomize) return value;
        return value * Random.Range(0.8f, 1.2f);
    }

    float GetBound(float current, float min, float max, float start)
    {
        float rel = current/start;
        float local = Mathf.Abs(rel - max) > Mathf.Abs(rel - min) ? max : min;
        return local * start;
    }

    public void Tick(float deltaTime)
    {
        transform.localScale = _currentScale;

        if (scaleX && (xTween == null || !xTween.IsPlaying())) StartXScale();
        if (scaleY && (yTween == null || !yTween.IsPlaying())) StartYScale();
        if (scaleZ && (zTween == null || !zTween.IsPlaying())) StartZScale();
    }
}
