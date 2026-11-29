using Mwm.Tick;
using UnityEngine;
using DG.Tweening;

public class DOLoopAxisPosition : MonoBehaviour, ITickable
{
    [SerializeField, Tooltip("Optional scene-local override. Uses GameTick when unassigned.")]
    private FixedTickDriver tickDriver;
    private TickScheduler registeredScheduler;

    [Header("X Axis Movement")]
    public bool moveX = true;
    public bool randomizeX = false;
    public float xMin = -1f;
    public float xMax = 1f;
    public float xDuration = 2f;

    [Header("Y Axis Movement")]
    public bool moveY = true;
    public bool randomizeY = false;
    public float yMin = -1f;
    public float yMax = 1f;
    public float yDuration = 2f;

    [Header("Z Axis Movement")]
    public bool moveZ = true;
    public bool randomizeZ = false;
    public float zMin = -1f;
    public float zMax = 1f;
    public float zDuration = 2f;

    [Header("Tween Settings")]
    public Ease easeType = Ease.InOutSine;

    private Vector3 _startPos, _currentPos;
    private Tween xTween, yTween, zTween;

    public bool IsActive => gameObject.activeInHierarchy && enabled;

    private bool isInitialized = false;

    void Start()
    {
        _startPos = transform.localPosition;
        _currentPos = _startPos;

        StartXMove();
        StartYMove();
        StartZMove();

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

    private void StartXMove()
    {
        // use authoritative current value (don't read transform here)
        float current = _currentPos.x;
        if (!moveX) return;
        xTween?.Kill();

        float rawTarget = GetBound(_currentPos.x, xMin, xMax, _startPos.x);
        rawTarget = Randomize(rawTarget, randomizeX);
        float duration = Randomize(xDuration, randomizeX);

        xTween = DOTween.To(() => _currentPos.x, x => _currentPos.x = x, rawTarget, duration)
            .SetEase(easeType)
            .OnComplete(StartXMove);
    }

    private void StartYMove()
    {
        float current = _currentPos.y;
        if (!moveY) return;
        yTween?.Kill();

        float rawTarget = GetBound(_currentPos.y, yMin, yMax, _startPos.y);
        rawTarget = Randomize(rawTarget, randomizeY);
        float duration = Randomize(yDuration, randomizeY);

        yTween = DOTween.To(() => _currentPos.y, y => _currentPos.y = y, rawTarget, duration)
            .SetEase(easeType)
            .OnComplete(StartYMove);
    }

    private void StartZMove()
    {
        float current = _currentPos.z;
        if (!moveZ) return;
        zTween?.Kill();

        float rawTarget = GetBound(_currentPos.z, zMin, zMax, _startPos.z);
        rawTarget = Randomize(rawTarget, randomizeZ);
        float duration = Randomize(zDuration, randomizeZ);

        zTween = DOTween.To(() => _currentPos.z, z => _currentPos.z = z, rawTarget, duration)
            .SetEase(easeType)
            .OnComplete(StartZMove);
    }
    private float GetBound(float current, float minLocal, float maxLocal, float start)
    {
        // current and start are in the same space (local position)
        float rel = current - start; // current offset from start
        float chosenLocal = (Mathf.Abs(rel - maxLocal) > Mathf.Abs(rel - minLocal)) ? maxLocal : minLocal;
        return chosenLocal + start; // world/local absolute target
    }

    private float Randomize(float value, bool randomize)
    {
        if (!randomize) return value;
        return value * Random.Range(0.5f, 1.5f);
    }

    public void Tick(float dt)
    {
        transform.localPosition = _currentPos;

        if (moveX && (xTween == null || !xTween.IsPlaying())) StartXMove();
        if (moveY && (yTween == null || !yTween.IsPlaying())) StartYMove();
        if (moveZ && (zTween == null || !zTween.IsPlaying())) StartZMove();
    }
}
