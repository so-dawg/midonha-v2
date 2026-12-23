using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayingClockUI : MonoBehaviour
{
    [SerializeField] private Image timerImage;
    [SerializeField] private TextMeshProUGUI recipeLimitText;

    private void Start()
    {
        if (DeliveryManager.Instance != null)
        {
            DeliveryManager.Instance.OnRecipeSpawned += DeliveryManager_OnRecipeChanged;
            DeliveryManager.Instance.OnRecipeCompleted += DeliveryManager_OnRecipeChanged;
            DeliveryManager.Instance.OnRecipeExpired += DeliveryManager_OnRecipeChanged;
        }

        UpdateVisual();
    }

    private void OnDestroy()
    {
        if (DeliveryManager.Instance != null)
        {
            DeliveryManager.Instance.OnRecipeSpawned -= DeliveryManager_OnRecipeChanged;
            DeliveryManager.Instance.OnRecipeCompleted -= DeliveryManager_OnRecipeChanged;
            DeliveryManager.Instance.OnRecipeExpired -= DeliveryManager_OnRecipeChanged;
        }
    }

    private void DeliveryManager_OnRecipeChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (DeliveryManager.Instance == null) return;

        int remaining = DeliveryManager.Instance.GetRemainingRecipes();
        int total = DeliveryManager.Instance.GetTotalRecipesLimit();

        if (timerImage != null)
        {
            timerImage.fillAmount = DeliveryManager.Instance.GetRemainingRecipesNormalized();
        }

        if (recipeLimitText != null)
        {
            recipeLimitText.text = $"{remaining}/{total}";
        }
    }
}
