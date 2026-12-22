using System;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
  public class WaitingRecipe
  {
    public RecipeSO recipeSO;
    public float remainingTime;
    public float maxTime;

    public float GetNormalizedTimeRemaining()
    {
      return maxTime > 0f ? Mathf.Clamp01(remainingTime / maxTime) : 0f;
    }
  }

  public event EventHandler OnRecipeSpawned;
  public event EventHandler OnRecipeCompleted;
  public event EventHandler OnRecipeExpired;
  public static DeliveryManager Instance { get; private set; }
  public event EventHandler OnRecipeSuccess;
  public event EventHandler OnRecipeFailed;

  [SerializeField] private RecipeListSO recipeListSO;
  [SerializeField] private float defaultRecipeDuration = 30f;
  [SerializeField] private int totalRecipesLimit = 10;
  private List<WaitingRecipe> waitingRecipeList;
  private float spawnRecipeTimer;
  private float spawnRecipeTimerMax = 4f;
  private int waitingRecipeMax = 4;
  private int totalRecipesSpawned;
  private int recipesFinished;
  private int successfulRecipesAmount;

  private void Awake()
  {
    Instance = this;
    waitingRecipeList = new List<WaitingRecipe>();
  }

  private void Update()
  {
    if (!KitchenGameManager.Instance.IsGamePlaying())
    {
      return;
    }

    UpdateWaitingRecipeTimers();

    spawnRecipeTimer -= Time.deltaTime;
    if (spawnRecipeTimer <= 0f)
    {
      spawnRecipeTimer = spawnRecipeTimerMax;

      if (waitingRecipeList.Count < waitingRecipeMax && totalRecipesSpawned < totalRecipesLimit)
      {
        RecipeSO waitingRecipeSO = recipeListSO.recipeSOList[UnityEngine.Random.Range(0, recipeListSO.recipeSOList.Count)];
        float duration = waitingRecipeSO.recipeDuration > 0f ? waitingRecipeSO.recipeDuration : defaultRecipeDuration;
        waitingRecipeList.Add(new WaitingRecipe
        {
          recipeSO = waitingRecipeSO,
          remainingTime = duration,
          maxTime = duration,
        });
        totalRecipesSpawned++;

        OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
      }

    }
  }

  private void UpdateWaitingRecipeTimers()
  {
    bool anyExpired = false;
    for (int i = waitingRecipeList.Count - 1; i >= 0; i--)
    {
      waitingRecipeList[i].remainingTime -= Time.deltaTime;
      if (waitingRecipeList[i].remainingTime <= 0f)
      {
        waitingRecipeList.RemoveAt(i);
        recipesFinished++;
        anyExpired = true;
      }
    }

    if (anyExpired)
    {
      OnRecipeExpired?.Invoke(this, EventArgs.Empty);
      CheckAllRecipesFinished();
    }
  }

  private void CheckAllRecipesFinished()
  {
    if (recipesFinished >= totalRecipesLimit && waitingRecipeList.Count == 0)
    {
      KitchenGameManager.Instance.EndGame();
    }
  }

  public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
  {
    for (int i = 0; i < waitingRecipeList.Count; i++)
    {
      RecipeSO waitingRecipeSO = waitingRecipeList[i].recipeSO;

      if (waitingRecipeSO.kitchenObjectSOList.Count == plateKitchenObject.GetKitchenObjectSOList().Count)
      {
        bool plateContentMatchesRecipe = true;
        // has the same number of ingredients
        foreach (KitchenObjectSO recipeKitchenObjectSO in waitingRecipeSO.kitchenObjectSOList)
        {
          //cycling through all ingredient in the recipe
          bool ingredientFound = false;
          foreach (KitchenObjectSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectSOList())
          {
            //cycling through all ingredient in the plate
            if (plateKitchenObjectSO == recipeKitchenObjectSO)
            {
              ingredientFound = true;
              break;
            }

          }
          if (!ingredientFound)
          {
            // the recipe not found on the plate
            plateContentMatchesRecipe = false;
          }
        }
        if (plateContentMatchesRecipe)
        {
          // player deliver correct recipe
          Debug.Log("Player delivered the correct recipe");
          waitingRecipeList.RemoveAt(i);
          successfulRecipesAmount++;
          recipesFinished++;

          OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
          OnRecipeSuccess?.Invoke(this, EventArgs.Empty);
          CheckAllRecipesFinished();
          return;
        }
      }
    }
    // no matches found 
    // player did not correct the recipe
    OnRecipeFailed?.Invoke(this, EventArgs.Empty);
  }

  public List<WaitingRecipe> GetWaitingRecipeList()
  {
    return waitingRecipeList;
  }

  public List<RecipeSO> GetWaitingRecipeSOList()
  {
    List<RecipeSO> recipeSOList = new List<RecipeSO>(waitingRecipeList.Count);
    foreach (WaitingRecipe waitingRecipe in waitingRecipeList)
    {
      recipeSOList.Add(waitingRecipe.recipeSO);
    }
    return recipeSOList;
  }

  public int GetTotalRecipesLimit()
  {
    return totalRecipesLimit;
  }

  public int GetRecipesFinished()
  {
    return recipesFinished;
  }

  public int GetRemainingRecipes()
  {
    return Mathf.Max(0, totalRecipesLimit - recipesFinished);
  }

  public float GetRemainingRecipesNormalized()
  {
    return totalRecipesLimit > 0 ? (float)GetRemainingRecipes() / totalRecipesLimit : 0f;
  }

  public int GetSuccessfulRecipesAmount()
  {
    return successfulRecipesAmount;
  }
}
