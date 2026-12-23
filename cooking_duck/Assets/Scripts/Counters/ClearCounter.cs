using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ClearCounter : BaseCounter
{
  public override void Interact(Player player)
  {
    if (!HasKitchenObject())
    {
      // There is no KitchenObject here
      if (player.HasKitchenObject())
      {
        // Player is carrying something
        player.GetKitchenObject().SetKitchenObjectParrent(this);
      }
    }
    else
    {
      // There is a KitchenObject here
      if (player.HasKitchenObject())
      {
        // Player is carrying something
        if (player.GetKitchenObject().TryGetPlate(out PlateKitchenObject plateKitchenObject))
        {
          // Player is holding a Plate
          if (GetKitchenObject().TryGetComponent(out BurgerStack counterBurger))
          {
            if (counterBurger.TryTransferToPlate(plateKitchenObject))
            {
              GetKitchenObject().DestroySelf();
            }
          }
          else if (plateKitchenObject.TryAddIngredient(GetKitchenObject().GetKitchenObjectSO()))
          {
            GetKitchenObject().DestroySelf();
          }
        }
        else
        {
          // Player is not carrying Plate but something else
          if (GetKitchenObject().TryGetPlate(out plateKitchenObject))
          {
            // Counter is holding a Plate
            if (player.GetKitchenObject().TryGetComponent(out BurgerStack playerBurger))
            {
              if (playerBurger.TryTransferToPlate(plateKitchenObject))
              {
                player.GetKitchenObject().DestroySelf();
              }
            }
            else if (plateKitchenObject.TryAddIngredient(player.GetKitchenObject().GetKitchenObjectSO()))
            {
              player.GetKitchenObject().DestroySelf();
            }
          }
        }
      }
      else
      {
        // Player is not carrying anything
        GetKitchenObject().SetKitchenObjectParrent(player);
      }
    }
  }

  public override void InteractStack(Player player)
  {
    TryStackBetween(player, out _);
  }

}
