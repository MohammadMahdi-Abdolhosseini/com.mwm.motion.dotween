using Mwm.Tick;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class ToggleAnimator : MonoBehaviour, ITickable
{
    [SerializeField, Tooltip("Optional scene-local override. Uses GameTick when unassigned.")]
    private FixedTickDriver tickDriver;
    private TickScheduler registeredScheduler;

    public bool IsActive => gameObject.activeInHierarchy;

    [Header("Targets (auto-filled from children in editor)")]
    [SerializeField] private List<GameObject> targets = new List<GameObject>();

    [Header("Runtime")]
    [Tooltip("Index of the active target in the list (clamped)")]
    public int targetIndex = 0;

    [Header("Transition")]
    public bool useLerpTransition = true;
    public float transitionDuration = 0.35f;

    private int lastTargetIndex = -1;

    private void Reset()
    {
#if UNITY_EDITOR
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
        RefreshTargetsFromChildren();
        SetTargetIndex(targetIndex);
#endif
    }

    private void Start()
    {
        UpdateActiveTargetsImmediate();
    }

    private void OnEnable()
    {
        UpdateActiveTargetsImmediate();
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

    private void OnValidate()
    {

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
        if (!Application.isPlaying)
        {
            RefreshTargetsFromChildren();
            SetTargetIndex(targetIndex);
            UpdateActiveTargetsImmediate();
        }
#endif
    }

    public void RefreshTargetsFromChildren()
    {
        targets = new List<GameObject>();
        for (int i = 0; i < transform.childCount; i++)
        {
            targets.Add(transform.GetChild(i).gameObject);
        }

        targetIndex = Mathf.Clamp(targetIndex, 0, targets.Count - 1);
    }

    public void SetTargetIndex(int index)
    {
        if (targets == null || targets.Count == 0)
        {
            targetIndex = 0;
            return;
        }

        targetIndex = Mathf.Clamp(index, 0, targets.Count - 1);
    }

    public void SetTargetRenderer(GameObject renderer)
    {
        int index = targets.FindIndex(x => x.gameObject == renderer);
        if (index >= 0)
        {
            targetIndex = index;
        }
    }

    private void UpdateActiveTargetsImmediate()
    {
        if (targets == null) return;

        for (int i = 0; i < targets.Count; i++)
        {
            var go = targets[i];
            if (go == null) continue;
            go.SetActive(i == targetIndex);

            SetAlpha(go, i == targetIndex ? 1f : 0f);
        }
    }

    private void UpdateActiveTargets()
    {
        if (!useLerpTransition)
        {
            UpdateActiveTargetsImmediate();
            return;
        }

        if (targetIndex == lastTargetIndex)
            return;

        GameObject newTarget = targets[targetIndex];
        GameObject oldTarget = lastTargetIndex >= 0 && lastTargetIndex < targets.Count ? targets[lastTargetIndex] : null;

        if (newTarget != null)
        {
            newTarget.SetActive(true);
            FadeTo(newTarget, 1f);
        }

        if (oldTarget != null && oldTarget != newTarget)
        {
            FadeTo(oldTarget, 0f, () =>
            {
                if (oldTarget != null) oldTarget.SetActive(false);
            });
        }

        lastTargetIndex = targetIndex;
    }

    private void FadeTo(GameObject go, float value, System.Action onComplete = null)
    {
        var sr = go.GetComponent<SpriteRenderer>();
        var img = go.GetComponent<Image>();
        var cg = go.GetComponent<CanvasGroup>();

        if (cg != null)
        {
            cg.DOKill();
            cg.DOFade(value, transitionDuration).OnComplete(() => onComplete?.Invoke());
            return;
        }

        if (img != null)
        {
            img.DOKill();
            img.DOFade(value, transitionDuration).OnComplete(() => onComplete?.Invoke());
            return;
        }

        if (sr != null)
        {
            sr.DOKill();
            sr.DOFade(value, transitionDuration).OnComplete(() => onComplete?.Invoke());
            return;
        }

        // If no renderer exists, call complete immediately
        onComplete?.Invoke();
    }

    private void SetAlpha(GameObject go, float alpha)
    {
        var sr = go.GetComponent<SpriteRenderer>();
        var img = go.GetComponent<Image>();
        var cg = go.GetComponent<CanvasGroup>();

        if (cg != null) { cg.alpha = alpha; return; }
        if (img != null)
        {
            var c = img.color; c.a = alpha; img.color = c;
            return;
        }
        if (sr != null)
        {
            var c = sr.color; c.a = alpha; sr.color = c;
            return;
        }
    }

    public void Tick(float deltaTime)
    {
        UpdateActiveTargets();
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (targets == null) return;
        var target = targets[targetIndex].transform;
        UnityEditor.Handles.Label(target.position + Vector3.up * 0.15f, $"[{targetIndex}] {target.name}");
    }
#endif
}
