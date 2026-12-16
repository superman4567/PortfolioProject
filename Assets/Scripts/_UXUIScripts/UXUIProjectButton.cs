using UnityEngine;
using UnityEngine.EventSystems;
using System;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

public class UXUIProjectButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private UXUIProjectSO projectSO;

    [Header("Button Components")]
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private Image buttonImage;

    [Header("Hover Effects")]
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float tweenDuration = 0.2f;
    [SerializeField] private Color hoverColor = Color.white;
    [SerializeField] private Color idleColor;
    
    private Vector3 originalScale;
    private Tween scaleTween;
    private Tween colorTween;

    public static event Action<EnumUXUIProjects> OnProjectButtonClicked;
    public static event Action<EnumUXUIProjects> OnProjectButtonHovered;

    private void Awake()
    {
        originalScale = transform.localScale;
        buttonText.text = projectSO.projectName;
        button.onClick.AddListener(() => OnProjectButtonClicked?.Invoke(projectSO.projectType));
    }

    private void OnDestroy()
    {
        scaleTween?.Kill();
        colorTween?.Kill();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        AnimateScale(originalScale * hoverScale);
        AnimateColor(hoverColor);
        NotifyProjectHovered();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        AnimateScale(originalScale);
        AnimateColor(idleColor);
    }

    private void AnimateScale(Vector3 targetScale)
    {
        scaleTween?.Kill();
        scaleTween = transform.DOScale(targetScale, tweenDuration)
                              .SetEase(Ease.OutBack);
    }

    private void AnimateColor(Color targetColor)
    {
        colorTween?.Kill();
        colorTween = buttonImage.DOColor(targetColor, tweenDuration)
                                .SetEase(Ease.OutQuad);
    }

    private void NotifyProjectClicked()
    {
        OnProjectButtonClicked?.Invoke(projectSO.projectType);
    }

    private void NotifyProjectHovered()
    {
        OnProjectButtonHovered?.Invoke(projectSO.projectType);
    }
}
