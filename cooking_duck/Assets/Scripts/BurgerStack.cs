using System.Collections.Generic;
using UnityEngine;

public class BurgerStack : MonoBehaviour
{
  [SerializeField] private List<KitchenObjectSO> validIngredientSOList;
  [SerializeField] private float baseLayerHeight = 0.19f;
  [SerializeField] private float layerHeightStep = 0.085f;
  [SerializeField] private float topBunOffsetAboveLastLayer = 0.14f;

  private KitchenObject kitchenObject;
  private List<KitchenObjectSO> stackedIngredientSOList;
  private Transform breadTopTransform;
  private Transform stackVisualContainer;

  private void Awake()
  {
    kitchenObject = GetComponent<KitchenObject>();
    stackedIngredientSOList = new List<KitchenObjectSO>();

    // Find "Bread top" child inside Bread_Visual so we can raise it as layers are stacked
    breadTopTransform = FindChildByName(transform, "Bread top");

    GameObject containerGO = new GameObject("StackedIngredientsVisual");
    stackVisualContainer = containerGO.transform;
    stackVisualContainer.SetParent(transform, false);
    stackVisualContainer.localPosition = Vector3.zero;
    stackVisualContainer.localRotation = Quaternion.identity;
    stackVisualContainer.localScale = Vector3.one;
  }

  public bool CanAddIngredient(KitchenObjectSO ingredientSO)
  {
    if (ingredientSO == null)
    {
      return false;
    }
    if (validIngredientSOList != null && validIngredientSOList.Count > 0 && !validIngredientSOList.Contains(ingredientSO))
    {
      return false;
    }
    if (stackedIngredientSOList.Contains(ingredientSO))
    {
      return false;
    }
    return true;
  }

  public bool TryAddIngredient(KitchenObjectSO ingredientSO)
  {
    if (!CanAddIngredient(ingredientSO))
    {
      return false;
    }

    int layerIndex = stackedIngredientSOList.Count;
    stackedIngredientSOList.Add(ingredientSO);

    SpawnLayerVisual(ingredientSO, layerIndex);
    UpdateTopBunPosition();

    return true;
  }

  public List<KitchenObjectSO> GetAllIngredientSOList()
  {
    List<KitchenObjectSO> allIngredients = new List<KitchenObjectSO>();
    if (kitchenObject != null && kitchenObject.GetKitchenObjectSO() != null)
    {
      allIngredients.Add(kitchenObject.GetKitchenObjectSO());
    }
    allIngredients.AddRange(stackedIngredientSOList);
    return allIngredients;
  }

  public bool TryTransferToPlate(PlateKitchenObject plateKitchenObject)
  {
    if (plateKitchenObject == null)
    {
      return false;
    }

    List<KitchenObjectSO> allIngredients = GetAllIngredientSOList();
    if (allIngredients.Count == 0)
    {
      return false;
    }

    // Check first so we never partially transfer a burger onto a plate
    foreach (KitchenObjectSO ingredientSO in allIngredients)
    {
      if (!plateKitchenObject.CanAddIngredient(ingredientSO))
      {
        return false;
      }
    }

    foreach (KitchenObjectSO ingredientSO in allIngredients)
    {
      plateKitchenObject.TryAddIngredient(ingredientSO);
    }

    return true;
  }

  private void SpawnLayerVisual(KitchenObjectSO ingredientSO, int layerIndex)
  {
    if (ingredientSO.prefab == null)
    {
      return;
    }

    Transform layerInstance = Instantiate(ingredientSO.prefab, stackVisualContainer);
    layerInstance.name = ingredientSO.name + "_StackedVisual";
    layerInstance.localPosition = new Vector3(0f, baseLayerHeight + layerIndex * layerHeightStep, 0f);
    layerInstance.localRotation = Quaternion.identity;

    // Strip gameplay components so the stacked visual is purely decorative
    KitchenObject layerKO = layerInstance.GetComponent<KitchenObject>();
    if (layerKO != null)
    {
      Destroy(layerKO);
    }
    foreach (Collider col in layerInstance.GetComponentsInChildren<Collider>(true))
    {
      Destroy(col);
    }
  }

  private void UpdateTopBunPosition()
  {
    if (breadTopTransform == null)
    {
      return;
    }

    float topLayerY = baseLayerHeight + (stackedIngredientSOList.Count - 1) * layerHeightStep;
    breadTopTransform.localPosition = new Vector3(0f, topLayerY + topBunOffsetAboveLastLayer, 0f);
    breadTopTransform.localRotation = Quaternion.identity;
  }

  private static Transform FindChildByName(Transform parent, string targetName)
  {
    foreach (Transform child in parent)
    {
      if (child.name == targetName)
      {
        return child;
      }
      Transform found = FindChildByName(child, targetName);
      if (found != null)
      {
        return found;
      }
    }
    return null;
  }
}
