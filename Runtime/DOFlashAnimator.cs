using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DOFlashAnimator : MonoBehaviour
{
    public Image image;
    public Material flashMaterial;

    [Header("Flash Settings")]
    public float maxFlash = 0.9f;
    public float flashInDuration = 0.2f;
    public float flashOutDuration = 0.5f;
    public float colorChangeDuration = 0.3f;
    public Color flashColor = Color.white;
    [SerializeField] private bool setFlashAtAwake = false;

    private Material originalMaterial;
    private Material flashMaterialInstance;
    private Sequence flashTweener;
    private Tweener colorTweener;

    private void Awake()
    {
        originalMaterial = image.material;
        flashMaterialInstance = new Material(flashMaterial);

        if (setFlashAtAwake)
            SetFlash(flashColor, maxFlash);
    }

    private void OnDestroy()
    {
        if (image != null && originalMaterial != null)
        {
            image.material = originalMaterial;
        }
        Destroy(flashMaterialInstance);
        flashMaterialInstance = null;
    }

    public void PlayFlash()
    {
        image.material = flashMaterialInstance;

        flashTweener?.Kill();
        colorTweener?.Kill();

        flashTweener = DOTween.Sequence()
            .Append(DOTween.To(() => flashMaterialInstance.GetFloat("_FlashAmount"),
                               value => flashMaterialInstance.SetFloat("_FlashAmount", value),
                               maxFlash, flashInDuration))
            .Append(DOTween.To(() => flashMaterialInstance.GetFloat("_FlashAmount"),
                               value => flashMaterialInstance.SetFloat("_FlashAmount", value),
                               0f, flashOutDuration))
            .SetEase(Ease.Linear)
            .OnComplete(() => RestoreOriginalMaterial());

        colorTweener = DOTween.To(() => flashMaterialInstance.GetColor("_FlashColor"),
                                  value => flashMaterialInstance.SetColor("_FlashColor", value),
                                  flashColor, colorChangeDuration)
                              .SetEase(Ease.Linear);
    }

    private void RestoreOriginalMaterial()
    {
        if (image != null && originalMaterial != null)
        {
            image.material = originalMaterial;
        }
    }

    public void SetFlash(Color _flashColor, float _maxFlash)
    {
        flashTweener?.Kill();
        colorTweener?.Kill();
        flashColor = _flashColor;
        maxFlash = _maxFlash;
        flashMaterialInstance.SetFloat("_FlashAmount", maxFlash);
        flashMaterialInstance.SetColor("_FlashColor", flashColor);
        image.material = flashMaterialInstance;
    }
}
