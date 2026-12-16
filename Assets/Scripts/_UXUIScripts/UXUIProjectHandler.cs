using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class UXUIProjectHandler : LocalizedMonoBehaviour
{
    [Header("Project Data")]
    [SerializeField] private UXUIProjectSO[] uxuiProjectSOs;
    [SerializeField] private GameObject[] uxuiGalleries;
    [SerializeField] private EnumUXUIProjects defaultProject = EnumUXUIProjects.Braverz;

    [Header("UI References")]
    [SerializeField] private Image projectImage;
    [SerializeField] private TextMeshProUGUI projectName;
    [SerializeField] private TextMeshProUGUI projectSubtext;
    [SerializeField] private TextMeshProUGUI projectRole;
    [SerializeField] private TextMeshProUGUI projectDate;
    [SerializeField] private TextMeshProUGUI projectTools;
    [SerializeField] private LocalizeStringEvent projectDescription;
    [SerializeField] private LocalizeStringEvent projectRetrospective;

    private void Awake()
    {
        SetProjectByEnum(defaultProject); // Configurable default
    }

    private void OnEnable()
    {
        UXUIProjectButton.OnProjectButtonClicked += SetProjectByEnum;
    }

    private void OnDisable()
    {
        UXUIProjectButton.OnProjectButtonClicked -= SetProjectByEnum;
    }

    public void SetProjectByEnum(EnumUXUIProjects projectEnum)
    {
        int index = (int)projectEnum;

        if (!IsValidIndex(index))
        {
            Debug.LogWarning($"[UXUIProjectHandler] Invalid project index: {index}", this);
            return;
        }

        // Update project data
        Initialize(uxuiProjectSOs[index]);

        // Toggle gallery visibility
        for (int i = 0; i < uxuiGalleries.Length; i++)
        {
            if (uxuiGalleries[i] != null)
                uxuiGalleries[i].SetActive(i == index);
        }
    }

    private void Initialize(UXUIProjectSO data)
    {
        if (projectImage != null) projectImage.sprite = data.projectBanner;
        if (projectName != null) projectName.text = data.projectName;
        if (projectSubtext != null) projectSubtext.text = data.projectSubtext;
        if (projectRole != null) projectRole.text = data.projectRole;
        if (projectDate != null) projectDate.text = data.projectDate;
        if (projectTools != null) projectTools.text = data.projectTools;

        if (projectDescription != null) projectDescription.StringReference = data.projectDescription;
        if (projectRetrospective != null) projectRetrospective.StringReference = data.projectRetrospective;
    }

    private bool IsValidIndex(int index)
    {
        return index >= 0 &&
               index < uxuiProjectSOs.Length &&
               index < uxuiGalleries.Length;
    }
}
