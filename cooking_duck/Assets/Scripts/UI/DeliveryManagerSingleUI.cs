using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryManagerSingleUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private Transform iconContainer;
    [SerializeField] private Transform iconTemplate;
    [SerializeField] private Image timerBarImage;
    [SerializeField] private TextMeshProUGUI timerText;

    private DeliveryManager.WaitingRecipe waitingRecipe;

    private void Awake()
    {
        iconTemplate.gameObject.SetActive(false);
    }

    private void Update()
    {
        UpdateTimerVisual();
    }

    public void SetWaitingRecipe(DeliveryManager.WaitingRecipe waitingRecipe)
    {
        this.waitingRecipe = waitingRecipe;
        SetRecipeSO(waitingRecipe.recipeSO);
        UpdateTimerVisual();
    }

    private void UpdateTimerVisual()
    {
        if (waitingRecipe == null) return;

        float normalized = waitingRecipe.GetNormalizedTimeRemaining();

        if (timerBarImage != null)
        {
            timerBarImage.fillAmount = normalized;
            timerBarImage.color = normalized > 0.5f
                ? Color.Lerp(Color.yellow, Color.green, (normalized - 0.5f) * 2f)
                : Color.Lerp(Color.red, Color.yellow, normalized * 2f);
        }

        if (timerText != null)
        {
            int secondsRemaining = Mathf.CeilToInt(Mathf.Max(0f, waitingRecipe.remainingTime));
            timerText.text = $"{secondsRemaining}s";
        }
    }

    public void SetRecipeSO(RecipeSO recipeSO)
    {
        recipeNameText.text = recipeSO.recipeName;

        foreach (Transform child in iconContainer)
        {
            if (child == iconTemplate) continue;
            Destroy(child.gameObject);
        }

        foreach (KitchenObjectSO kitchenObjectSO in recipeSO.kitchenObjectSOList)
        {
            Transform iconTransform =  Instantiate(iconTemplate, iconContainer);
            iconTransform.gameObject.SetActive(true);
            iconTransform.GetComponent<Image>().sprite = kitchenObjectSO.sprite; 
        }
    }
}
