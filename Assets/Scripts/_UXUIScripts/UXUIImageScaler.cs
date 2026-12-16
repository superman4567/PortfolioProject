using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

[RequireComponent(typeof(Image))]
public class UXUIImageScaler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Scaling Settings")]
    [SerializeField] private Image image;
    [SerializeField] private Vector3 hoverScale = new Vector3(1.05f, 1.05f, 1.05f);
    [SerializeField] private float scaleDuration = 0.2f;
    [SerializeField] private Ease scaleEase = Ease.OutQuad;

    private Vector3 originalScale;
    private Tween currentTween;

    private void Awake()
    {
        originalScale = image.transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ScaleTo(hoverScale);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ScaleTo(originalScale);
    }

    private void ScaleTo(Vector3 targetScale)
    {
        currentTween?.Kill();
        currentTween = image.transform.DOScale(targetScale, scaleDuration).SetEase(scaleEase);
    }
}
