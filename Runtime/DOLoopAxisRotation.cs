using Mwm.Tick;
using UnityEngine;
using DG.Tweening;

public class DOLoopAxisRotation : MonoBehaviour, ITickable
{
    [SerializeField, Tooltip("Optional scene-local override. Uses GameTick when unassigned.")]
    private FixedTickDriver tickDriver;
    private TickScheduler registeredScheduler;

    [Header("X Axis Rotation")]
    public bool rotateX = true;
    public bool randomizeX = false;
    public float xMin = -10f;
    public float xMax = 10f;
    public float xDuration = 2f;

    [Header("Y Axis Rotation")]
    public bool rotateY = true;
    public bool randomizeY = false;
    public float yMin = -10f;
    public float yMax = 10f;
    public float yDuration = 2f;

    [Header("Z Axis Rotation")]
    public bool rotateZ = true;
    public bool randomizeZ = false;
    public float zMin = -10f;
    public float zMax = 10f;
    public float zDuration = 2f;

    [Header("Tween Settings")]
    public Ease easeType = Ease.InOutSine;

    private Vector3 _startRot, _currentRot;
    private Tween xTween, yTween, zTween;

    public bool IsActive => gameObject.activeInHierarchy && enabled;

    private bool isInitialized = false;

    void Start()
    {
        _startRot = NormalizeAngle(transform.localEulerAngles);
        _currentRot = _startRot;

        StartXRot();
        StartYRot();
        StartZRot();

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

    private void StartXRot()
    {
        _currentRot = NormalizeAngle(_currentRot);
        if (!rotateX) return;

        xTween?.Kill();

        float rawTarget = GetBound(_currentRot.x, xMin, xMax, _startRot.x);
        rawTarget = Randomize(rawTarget, randomizeX);

        float target = ShortestAngle(_currentRot.x, rawTarget);
        float duration = Randomize(xDuration, randomizeX);

        xTween = DOTween.To(() => _currentRot.x, x => _currentRot.x = x, target, duration)
            .SetEase(easeType)
            .OnComplete(StartXRot);
    }

    private void StartYRot()
    {
        _currentRot = NormalizeAngle(_currentRot);
        if (!rotateY) return;

        yTween?.Kill();

        float rawTarget = GetBound(_currentRot.y, yMin, yMax, _startRot.y);
        rawTarget = Randomize(rawTarget, randomizeY);

        float target = ShortestAngle(_currentRot.y, rawTarget);
        float duration = Randomize(yDuration, randomizeY);

        yTween = DOTween.To(() => _currentRot.y, y => _currentRot.y = y, target, duration)
            .SetEase(easeType)
            .OnComplete(StartYRot);
    }

    private void StartZRot()
    {
        _currentRot = NormalizeAngle(_currentRot);
        if (!rotateZ) return;

        zTween?.Kill();

        float rawTarget = GetBound(_currentRot.z, zMin, zMax, _startRot.z);
        rawTarget = Randomize(rawTarget, randomizeZ);

        float target = ShortestAngle(_currentRot.z, rawTarget);
        float duration = Randomize(zDuration, randomizeZ);

        zTween = DOTween.To(() => _currentRot.z, z => _currentRot.z = z, target, duration)
            .SetEase(easeType)
            .OnComplete(StartZRot);
    }


    private float NormalizeAngle(float angle)
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        if (angle < -180f) angle += 360f;
        return angle;
    }

    private Vector3 NormalizeAngle(Vector3 angle)
    {
        return angle = new Vector3(
            NormalizeAngle(angle.x),
            NormalizeAngle(angle.y),
            NormalizeAngle(angle.z)
        );
    }

    private float ShortestAngle(float from, float to)
    {
        float delta = Mathf.DeltaAngle(from, to); // gives signed shortest angle
        return from + delta;
    }

    private float Randomize(float value, bool randomize)
    {
        if (!randomize) return value;
        return value * Random.Range(0.5f, 1.5f);
    }

    float GetBound(float current, float min, float max, float start)
    {
        float rel = current - start;
        float local = Mathf.Abs(rel - max) > Mathf.Abs(rel - min) ? max : min;
        return local + start;
    }


    public void Tick(float deltaTime)
    {
        transform.localEulerAngles = _currentRot;

        if (rotateX && (xTween == null || !xTween.IsPlaying())) StartXRot();
        if (rotateY && (yTween == null || !yTween.IsPlaying())) StartYRot();
        if (rotateZ && (zTween == null || !zTween.IsPlaying())) StartZRot();
    }
}
