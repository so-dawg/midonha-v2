# Cooking Duck

A 3D arcade-style co-op cooking simulation game built with **Unity 6 (`6000.3.8f1`)** and **C#**, inspired by *Overcooked*. Players work together in a fast-paced kitchen to prepare ingredients, cook dishes, assemble orders onto plates, and deliver them before order timers expire.

---

## Demo & Playable Build

- **Gameplay Demo Video:** [Watch Demo Video](https://youtu.be/pRmJiNsqyKw)
- **Playable Build (Download):** [GitHub Releases (Windows / Linux / macOS)](https://github.com/so-dawg/midonha-v2/releases)

---

## Gameplay Overview & Features

- **Order-Driven Kitchen Loop:** Incoming customer orders spawn dynamically in `DeliveryManager` (up to 4 active orders, 10 orders per round). Orders must be assembled and delivered before their individual timers run out.
- **6 Deliverable Recipes:**
  - **Burger** — Cooked Meat Patty + Bread
  - **CheeseBurger** — Cooked Meat Patty + Bread + Sliced Cheese
  - **MEGABurger** — Cooked Meat Patty + Bread + Sliced Cheese + Sliced Cabbage + Sliced Tomato
  - **Salad** — Sliced Cabbage + Sliced Tomato
  - **French Fries** — Potato (Cut → Fry)
  - **Pizza** — Raw Pizza (Bake on Stove → Cut into Pizza Slice)
- **Interactive Kitchen Workstations:** Ingredient containers (`ContainerCounter`), preparation counters (`ClearCounter`), slicing stations (`CuttingCounter`), stoves with cook/burn states (`StoveCounter`), plate dispenser (`PlatesCounter`), trash bin (`TrashCounter`), and serving counter (`DeliveryCounter`).
- **In-Hand & Counter Burger Stacking:** `BurgerStack` lets players stack burger ingredients directly onto bread on counters or in hand before transferring onto a plate.
- **Local Co-op & Randomized Duck Skins:** `PlayerSpawner` spawns joining players at configured spawn points with randomized duck character visuals (`PlayerGreen`, `PlayerBlue`, `PlayerYellow`, `PlayerRed`, etc.).
- **Customizable Controls & Audio:** Built on Unity's **New Input System** (`InputSystem_Actions`), supporting runtime rebinding for both keyboard and gamepad (`GameInput` & `OptionsUI`) plus sound effects and music volume controls.
- **Decoupled Event Architecture:** Game logic communicates with visuals, audio (`SoundManger`), and UI via C# events, `IKitchenObjectParrent`, `IHasProgress`, and `ScriptableObject` recipe definitions.

---

## Controls

| Action | Keyboard (Default) | Gamepad (Default) |
| :--- | :--- | :--- |
| **Move** | `W A S D` / Arrow Keys | Left Stick |
| **Interact** (Pick Up / Place / Serve) | `E` | South Button (`A` / Cross) |
| **Interact Alternate** (Cut / Slice) | `F` | West Button (`X` / Square) |
| **Stack** (Combine Ingredients / Plate) | `Space` | North Button (`Y` / Triangle) |
| **Pause** | `Esc` | Start |

> All bindings can be customized in-game from the **Options** menu.

---

## Menu & Recipes

| Recipe | Ingredients / Preparation | Order Timer |
| :--- | :--- | :--- |
| **Burger** | Bread + Meat Patty (Cook on Stove) | 15s |
| **CheeseBurger** | Bread + Meat Patty (Cook) + Cheese (Cut) | 20s |
| **MEGABurger** | Bread + Meat Patty (Cook) + Cheese (Cut) + Cabbage (Cut) + Tomato (Cut) | 30s |
| **Salad** | Cabbage (Cut) + Tomato (Cut) | 15s |
| **French Fries** | Potato → Cut (`FrenchFriesRaw`) → Fry on Stove (`FrenchFriesCooked`) | 10s |
| **Pizza** | Raw Pizza → Bake on Stove (`Pizza`) → Cut (`PizzaSlice`) | 12s |

---

## Architecture Overview

```mermaid
classDiagram
    class KitchenGameManager {
        +WaitingToStart / CountdownToStart / GamePlaying / GameOver
        +TogglePauseGame()
        +EndGame()
    }

    class DeliveryManager {
        -RecipeListSO recipeListSO
        -List~WaitingRecipe~ waitingRecipeList
        +DeliverRecipe(PlateKitchenObject)
    }

    class Player {
        +HandleMovement()
        +HandleInteractions()
        +GetKitchenObjectFollowTranform()
    }

    class BaseCounter {
        <<abstract>>
        +Interact(Player)
        +InteractAlternate(Player)
        +InteractStack(Player)
    }

    class KitchenObject {
        -KitchenObjectSO kitchenObjectSO
        +SetKitchenObjectParrent(IKitchenObjectParrent)
        +SpawnKitchenObject(KitchenObjectSO, IKitchenObjectParrent)
    }

    class PlateKitchenObject {
        -List~KitchenObjectSO~ validKitchenObjectSOList
        +TryAddIngredient(KitchenObjectSO)
    }

    class BurgerStack {
        +TryAddIngredient(KitchenObjectSO)
        +TryTransferToPlate(PlateKitchenObject)
    }

    KitchenGameManager --> DeliveryManager : controls round state
    Player --> BaseCounter : interacts with
    BaseCounter <|-- ClearCounter
    BaseCounter <|-- ContainerCounter
    BaseCounter <|-- CuttingCounter
    BaseCounter <|-- StoveCounter
    BaseCounter <|-- PlatesCounter
    BaseCounter <|-- DeliveryCounter
    BaseCounter <|-- TrashCounter
    DeliveryCounter --> DeliveryManager : validates delivery
    KitchenObject <|-- PlateKitchenObject
    KitchenObject --> BurgerStack : optional stack component
```

---

## Repository Structure

```text
midonha-v2/
├── README.md
└── cooking_duck/                      # Unity project root (Unity 6000.3.8f1)
    ├── Assets/
    │   ├── Scenes/                    # MainMenuScene, LoadingScene, GameScene
    │   ├── Scripts/                   # Gameplay, Counters, ScriptableObjects, UI
    │   ├── Prafabs/                   # Counters, KitchenObjects, Player, CharactersMainMenu
    │   ├── scriptAbleObject/          # KitchenObjectSO, RecipeSO, Cutting/Frying/BurningSO
    │   ├── _Assets/                   # Meshes, Materials, Textures, Audio, PrefabsVisuals
    │   ├── Shaders/                   # Custom shaders
    │   ├── Settings/                  # URP & renderer settings
    │   ├── InputSystem_Actions.inputactions
    │   └── Ultimate_Food_Pack/        # Food 3D models and prefabs
    ├── Packages/                      # Unity package manifest & lockfile
    └── ProjectSettings/               # Build scenes, player, graphics & input settings
```

---

## Getting Started (Running from Source)

1. Install **Unity Hub** and **Unity Editor `6000.3.8f1`** (Unity 6) with the Universal Render Pipeline (URP).
2. Clone the repository:
   ```bash
   git clone https://github.com/so-dawg/midonha-v2.git
   cd midonha-v2
   ```
3. Open **Unity Hub** → **Add** → select the `cooking_duck/` folder.
4. Open `Assets/Scenes/MainMenuScene.unity` and press **Play** (build scene order: `MainMenuScene` → `LoadingScene` → `GameScene`).
5. To export a standalone executable, go to **File → Build Profiles → Build** and select your target platform.

---

## Team Contributors

- **lazysal5489**
- **so-dawg**
- **NUTTSOTEATIREACHH**
- **sokhamuny**
- **HENG368**
