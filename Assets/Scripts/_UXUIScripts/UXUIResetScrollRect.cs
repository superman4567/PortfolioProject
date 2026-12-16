using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UXUIResetScrollRect : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private ReturnButton returnButton;

    private void OnEnable()
    {
        ReturnButton.OnReturnToUXUIOverview += ResetScrollRect;
    }

    private void OnDisable()
    {
        ReturnButton.OnReturnToUXUIOverview -= ResetScrollRect;
    }

    private void ResetScrollRect()
    {
        StartCoroutine(ResetScroll());
    }

    private IEnumerator ResetScroll()
    {
        yield return new WaitForSeconds(1f);
        scrollRect.verticalNormalizedPosition = 1f;
    }
}
