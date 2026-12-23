using System;
using UnityEngine;

public class BaseCounter : MonoBehaviour, IKitchenObjectParrent
{

  public static event EventHandler OnAnyObjectPlaceHere;

  [SerializeField] private Transform counterTopPoint;

  private KitchenObject kitchenObject;

  public virtual void Interact(Player player)
  {
    Debug.Log("BaseCounter Interact");
  }

  public virtual void InteractAlternate(Player player)
  {
    //Debug.Log("BaseCounter InteractAlternate");
  }

  public virtual void InteractStack(Player player)
  {
  }

  protected bool TryStackBetween(Player player, out bool counterObjectConsumed)
  {
    counterObjectConsumed = false;

    if (!HasKitchenObject() || !player.HasKitchenObject())
    {
      return false;
    }

    KitchenObject counterKO = GetKitchenObject();
    KitchenObject playerKO = player.GetKitchenObject();

    // 1. Player holds Plate -> absorb counter's BurgerStack or single ingredient
    if (playerKO.TryGetPlate(out PlateKitchenObject playerPlate))
    {
      if (counterKO.TryGetComponent(out BurgerStack counterBurger))
      {
        if (counterBurger.TryTransferToPlate(playerPlate))
        {
          counterKO.DestroySelf();
          counterObjectConsumed = true;
          return true;
        }
      }
      else if (playerPlate.TryAddIngredient(counterKO.GetKitchenObjectSO()))
      {
        counterKO.DestroySelf();
        counterObjectConsumed = true;
        return true;
      }
      return false;
    }

    // 2. Counter holds Plate -> absorb player's BurgerStack or single ingredient
    if (counterKO.TryGetPlate(out PlateKitchenObject counterPlate))
    {
      if (playerKO.TryGetComponent(out BurgerStack playerBurger))
      {
        if (playerBurger.TryTransferToPlate(counterPlate))
        {
          playerKO.DestroySelf();
          return true;
        }
      }
      else if (counterPlate.TryAddIngredient(playerKO.GetKitchenObjectSO()))
      {
        playerKO.DestroySelf();
        return true;
      }
      return false;
    }

    // 3. Counter holds Bread/BurgerStack -> stack player's ingredient onto it
    if (counterKO.TryGetComponent(out BurgerStack counterStack))
    {
      if (counterStack.TryAddIngredient(playerKO.GetKitchenObjectSO()))
      {
        playerKO.DestroySelf();
        return true;
      }
      return false;
    }

    // 4. Player holds Bread/BurgerStack -> stack counter's ingredient onto it
    if (playerKO.TryGetComponent(out BurgerStack playerStack))
    {
      if (playerStack.TryAddIngredient(counterKO.GetKitchenObjectSO()))
      {
        counterKO.DestroySelf();
        counterObjectConsumed = true;
        return true;
      }
      return false;
    }

    return false;
  }

  public Transform GetKitchenObjectFollowTranform()
  {
    return counterTopPoint;
  }

  public void SetKitchenObject(KitchenObject kitchenObject)
  {
    this.kitchenObject = kitchenObject;
    if (kitchenObject != null)
    {
      OnAnyObjectPlaceHere?.Invoke(this, EventArgs.Empty);
    }
  }

  public KitchenObject GetKitchenObject()
  {
    return kitchenObject;
  }

  public void ClearKitchenObject()
  {
    kitchenObject = null;
  }

  public bool HasKitchenObject()
  {
    return kitchenObject != null;
  }
}
