using System;
using System.Collections;
using UnityEngine;

public class UXUIProjectInstructor : MonoBehaviour
{
    [Header("Canvas Groups")]
    [SerializeField] private CanvasGroup projectContainerCanvasGroup;
    [SerializeField] private CanvasGroup projectOverviewCanvasGroup;

    [Header("Settings")]
    [SerializeField] private float transitionDelay = 0.75f;

    public static event Action<bool> OnProjectButtonClicked;
    public static event Action<bool> OnBackToUXUIProjectOverviewClicked;

    private void OnEnable()
    {
        UXUIProjectButton.OnProjectButtonClicked += HandleProjectSelected;
        ReturnButton.OnReturnToUXUIOverview += HandleBackToOverviewClicked;
    }

    private void OnDisable()
    {
        UXUIProjectButton.OnProjectButtonClicked -= HandleProjectSelected;
        ReturnButton.OnReturnToUXUIOverview -= HandleBackToOverviewClicked;
    }

    private void Start()
    {
        StartCoroutine(ShowProjectOverview());
    }

    private void HandleProjectSelected(EnumUXUIProjects e)
    {
        OnProjectButtonClicked?.Invoke(true);
        StartCoroutine(ShowProjectDetails());
    }

    private void HandleBackToOverviewClicked()
    {
        OnBackToUXUIProjectOverviewClicked?.Invoke(true);
        StartCoroutine(ShowProjectOverview());
    }

    private IEnumerator ShowProjectOverview()
    {
        yield return new WaitForSeconds(transitionDelay);
        ToggleCanvasGroup(projectOverviewCanvasGroup, true);
        ToggleCanvasGroup(projectContainerCanvasGroup, false);
    }

    private IEnumerator ShowProjectDetails()
    {
        yield return new WaitForSeconds(transitionDelay);
        ToggleCanvasGroup(projectOverviewCanvasGroup, false);
        ToggleCanvasGroup(projectContainerCanvasGroup, true);
    }

    private void ToggleCanvasGroup(CanvasGroup group, bool active)
    {
        if (group == null) return;
        group.alpha = active ? 1f : 0f;
        group.interactable = active;
        group.blocksRaycasts = active;
    }
}
