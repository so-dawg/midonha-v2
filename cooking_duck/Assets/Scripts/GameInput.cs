using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public const string PLAYER_PREFS_BINDINGS = "InputBindings";

    public static GameInput Instance { get; private set; }
    public static event EventHandler OnAnyPauseGame;
    public static event EventHandler OnAnyBindingsChanged;

    public event EventHandler OnInteractAction;
    public event EventHandler OnInteractAlternateAction;
    public event EventHandler OnStackAction;
    public event EventHandler OnPauseGame;

    public enum Binding
    {
        Up, Down, Left, Right, Interact, InteractAlt, Stack, Pause,
        Gamepad_Move, Gamepad_Interact, Gamepad_InteractAlt, Gamepad_Stack, Gamepad_Pause
    }

    private struct BindingTarget
    {
        public readonly string ActionName;
        public readonly string BindingId;
        public readonly bool IsGamepad;
        public readonly bool IsVector2;

        public BindingTarget(string actionName, string bindingId, bool isGamepad = false, bool isVector2 = false)
        {
            ActionName = actionName;
            BindingId = bindingId;
            IsGamepad = isGamepad;
            IsVector2 = isVector2;
        }
    }

    private const string PLAYER_ACTION_MAP = "Player";

    private static readonly Dictionary<Binding, BindingTarget> BindingTargets = new Dictionary<Binding, BindingTarget>
    {
        // Keyboard bindings
        { Binding.Up, new BindingTarget("Move", "e2062cb9-1b15-46a2-838c-2f8d72a0bdd9") },
        { Binding.Down, new BindingTarget("Move", "320bffee-a40b-4347-ac70-c210eb8bc73a") },
        { Binding.Left, new BindingTarget("Move", "d2581a9b-1d11-4566-b27d-b92aff5fabbc") },
        { Binding.Right, new BindingTarget("Move", "fcfe95b8-67b9-4526-84b5-5d0bc98d6400") },
        { Binding.Interact, new BindingTarget("Interact", "1c04ea5f-b012-41d1-a6f7-02e963b52893") },
        { Binding.InteractAlt, new BindingTarget("InteractAlternate", "b21ad703-a221-46c9-9fdc-7e792e62ad27") },
        { Binding.Stack, new BindingTarget("Stack", "b1d2e3f4-5a6b-4c7d-8e9f-0a1b2c3d4e5f") },
        { Binding.Pause, new BindingTarget("Pause", "0041a437-c38c-4735-b152-1581097ba955") },

        // Gamepad / controller bindings
        { Binding.Gamepad_Move, new BindingTarget("Move", "978bfe49-cc26-4a3d-ab7b-7d7a29327403", isGamepad: true, isVector2: true) },
        { Binding.Gamepad_Interact, new BindingTarget("Interact", "b3f66d0b-7751-423f-908b-a11c5bd95930", isGamepad: true) },
        { Binding.Gamepad_InteractAlt, new BindingTarget("InteractAlternate", "59d3797f-ac89-457c-ac36-137658bfd678", isGamepad: true) },
        { Binding.Gamepad_Stack, new BindingTarget("Stack", "c2e3f4a5-6b7c-4d8e-9f0a-1b2c3d4e5f6a", isGamepad: true) },
        { Binding.Gamepad_Pause, new BindingTarget("Pause", "8f7a85f0-f730-451c-bcfc-62318b630073", isGamepad: true) },
    };

    private static readonly List<GameInput> activeInstances = new List<GameInput>();
    private static InputSystem_Actions fallbackWrapper;
    private static InputActionRebindingExtensions.RebindingOperation activeRebindOperation;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction interactAction;
    private InputAction interactAlternateAction;
    private InputAction stackAction;
    private InputAction pauseAction;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        CancelActiveRebind();
        fallbackWrapper?.Dispose();
        fallbackWrapper = null;
        activeInstances.Clear();
        Instance = null;
        OnAnyPauseGame = null;
        OnAnyBindingsChanged = null;
    }

    private void Awake()
    {
        activeInstances.Add(this);
        if (Instance == null)
        {
            Instance = this;
        }

        playerInput = GetComponent<PlayerInput>();

        if (playerInput == null || playerInput.actions == null)
        {
            Debug.LogError("GameInput requires a PlayerInput component with an actions asset.", this);
            return;
        }

        ApplySavedOverridesToAsset(playerInput.actions);

        moveAction = playerInput.actions.FindAction("Move", throwIfNotFound: true);
        interactAction = playerInput.actions.FindAction("Interact", throwIfNotFound: true);
        interactAlternateAction = playerInput.actions.FindAction("InteractAlternate", throwIfNotFound: true);
        stackAction = playerInput.actions.FindAction("Stack", throwIfNotFound: false);
        pauseAction = playerInput.actions.FindAction("Pause", throwIfNotFound: true);
    }

    private void OnEnable()
    {
        if (interactAction != null) interactAction.performed += Interact_performed;
        if (interactAlternateAction != null) interactAlternateAction.performed += InteractAlternate_performed;
        if (stackAction != null) stackAction.performed += Stack_performed;
        if (pauseAction != null) pauseAction.performed += Pause_performed;
    }

    private void OnDisable()
    {
        if (interactAction != null) interactAction.performed -= Interact_performed;
        if (interactAlternateAction != null) interactAlternateAction.performed -= InteractAlternate_performed;
        if (stackAction != null) stackAction.performed -= Stack_performed;
        if (pauseAction != null) pauseAction.performed -= Pause_performed;
    }

    private void OnDestroy()
    {
        activeInstances.Remove(this);
        if (Instance == this)
        {
            Instance = activeInstances.Count > 0 ? activeInstances[0] : null;
        }
    }

    private void Interact_performed(InputAction.CallbackContext obj)
    {
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }

    private void InteractAlternate_performed(InputAction.CallbackContext obj)
    {
        OnInteractAlternateAction?.Invoke(this, EventArgs.Empty);
    }

    private void Stack_performed(InputAction.CallbackContext obj)
    {
        OnStackAction?.Invoke(this, EventArgs.Empty);
    }

    private void Pause_performed(InputAction.CallbackContext obj)
    {
        OnPauseGame?.Invoke(this, EventArgs.Empty);
        OnAnyPauseGame?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMovementVectorNormalized()
    {
        if (moveAction == null)
        {
            return Vector2.zero;
        }

        Vector2 inputVector = moveAction.ReadValue<Vector2>();
        inputVector = inputVector.normalized;
        return inputVector;
    }

    public static bool IsRebinding => activeRebindOperation != null;

    public static bool IsGamepadBinding(Binding binding)
    {
        return BindingTargets.TryGetValue(binding, out BindingTarget target) && target.IsGamepad;
    }

    public static bool IsVector2Binding(Binding binding)
    {
        return BindingTargets.TryGetValue(binding, out BindingTarget target) && target.IsVector2;
    }

    public static string GetBindingText(Binding binding)
    {
        InputActionAsset actions = GetActiveOrFallbackActions();
        if (!TryResolveBinding(actions, binding, out InputAction action, out int bindingIndex))
        {
            return "?";
        }

        return action.GetBindingDisplayString(bindingIndex);
    }

    public static Binding? GetConflictingBinding(Binding binding)
    {
        InputActionAsset actions = GetActiveOrFallbackActions();
        if (!TryResolveBinding(actions, binding, out InputAction action, out int bindingIndex))
        {
            return null;
        }

        string effectivePath = action.bindings[bindingIndex].effectivePath;
        if (string.IsNullOrEmpty(effectivePath))
        {
            return null;
        }

        bool isGamepad = IsGamepadBinding(binding);

        foreach (Binding other in Enum.GetValues(typeof(Binding)))
        {
            if (other == binding) continue;
            if (IsGamepadBinding(other) != isGamepad) continue;
            if (!TryResolveBinding(actions, other, out InputAction otherAction, out int otherIndex)) continue;

            if (string.Equals(otherAction.bindings[otherIndex].effectivePath, effectivePath, StringComparison.OrdinalIgnoreCase))
            {
                return other;
            }
        }

        return null;
    }

    public static void RebindBinding(Binding binding, Action onActionRebound, Action onCancel = null)
    {
        CancelActiveRebind();

        InputActionAsset sourceActions = GetActiveOrFallbackActions();
        if (!TryResolveBinding(sourceActions, binding, out InputAction targetAction, out int bindingIndex))
        {
            Debug.LogWarning($"Could not resolve binding for {binding}.");
            onCancel?.Invoke();
            return;
        }

        List<InputActionMap> disabledMaps = DisableActivePlayerMaps();
        bool reEnabledTarget = false;
        if (targetAction.enabled)
        {
            targetAction.Disable();
            reEnabledTarget = true;
        }

        BindingTarget target = BindingTargets[binding];
        string cancelPath = binding == Binding.Pause ? "<Mouse>/rightButton" : "<Keyboard>/escape";

        InputActionRebindingExtensions.RebindingOperation operation = targetAction
            .PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough(cancelPath);

        if (target.IsGamepad)
        {
            operation
                .WithControlsHavingToMatchPath("<Gamepad>")
                .WithExpectedControlType(target.IsVector2 ? "Vector2" : "Button")
                .WithMagnitudeHavingToBeGreaterThan(0.5f);
        }
        else
        {
            operation
                .WithControlsHavingToMatchPath("<Keyboard>")
                .WithControlsExcluding("<Keyboard>/anyKey");
        }

        void FinishRebind()
        {
            if (activeRebindOperation == operation)
            {
                activeRebindOperation = null;
            }

            operation.Dispose();

            for (int i = 0; i < disabledMaps.Count; i++)
            {
                disabledMaps[i]?.Enable();
            }

            if (reEnabledTarget)
            {
                targetAction.Enable();
            }
        }

        operation.OnComplete(_ =>
        {
            FinishRebind();

            string overridesJson = sourceActions.SaveBindingOverridesAsJson();
            PlayerPrefs.SetString(PLAYER_PREFS_BINDINGS, overridesJson);
            PlayerPrefs.Save();

            ReloadOverridesEverywhere(overridesJson);
            OnAnyBindingsChanged?.Invoke(null, EventArgs.Empty);
            onActionRebound?.Invoke();
        });

        operation.OnCancel(_ =>
        {
            FinishRebind();
            onCancel?.Invoke();
        });

        activeRebindOperation = operation;
        operation.Start();
    }

    public static void CancelActiveRebind()
    {
        if (activeRebindOperation != null)
        {
            activeRebindOperation.Cancel();
        }
    }

    public static void ResetBindings()
    {
        CancelActiveRebind();

        PlayerPrefs.DeleteKey(PLAYER_PREFS_BINDINGS);
        PlayerPrefs.Save();

        ReloadOverridesEverywhere(string.Empty);
        OnAnyBindingsChanged?.Invoke(null, EventArgs.Empty);
    }

    private static InputActionAsset GetActiveOrFallbackActions()
    {
        for (int i = 0; i < activeInstances.Count; i++)
        {
            GameInput instance = activeInstances[i];
            if (instance != null && instance.playerInput != null && instance.playerInput.actions != null)
            {
                return instance.playerInput.actions;
            }
        }

        if (fallbackWrapper == null)
        {
            fallbackWrapper = new InputSystem_Actions();
            ApplySavedOverridesToAsset(fallbackWrapper.asset);
        }

        return fallbackWrapper.asset;
    }

    private static bool TryResolveBinding(InputActionAsset actions, Binding binding, out InputAction action, out int bindingIndex)
    {
        action = null;
        bindingIndex = -1;

        if (actions == null || !BindingTargets.TryGetValue(binding, out BindingTarget target))
        {
            return false;
        }

        InputActionMap map = actions.FindActionMap(PLAYER_ACTION_MAP, throwIfNotFound: false);
        if (map == null)
        {
            return false;
        }

        action = map.FindAction(target.ActionName, throwIfNotFound: false);
        if (action == null)
        {
            return false;
        }

        for (int i = 0; i < action.bindings.Count; i++)
        {
            if (string.Equals(action.bindings[i].id.ToString(), target.BindingId, StringComparison.OrdinalIgnoreCase))
            {
                bindingIndex = i;
                return true;
            }
        }

        return false;
    }

    private static List<InputActionMap> DisableActivePlayerMaps()
    {
        List<InputActionMap> disabledMaps = new List<InputActionMap>();

        for (int i = 0; i < activeInstances.Count; i++)
        {
            GameInput instance = activeInstances[i];
            if (instance == null || instance.playerInput == null || instance.playerInput.actions == null)
            {
                continue;
            }

            InputActionMap map = instance.playerInput.actions.FindActionMap(PLAYER_ACTION_MAP, throwIfNotFound: false);
            if (map != null && map.enabled)
            {
                map.Disable();
                disabledMaps.Add(map);
            }
        }

        return disabledMaps;
    }

    private static void ApplySavedOverridesToAsset(InputActionAsset actions)
    {
        if (actions == null) return;

        actions.RemoveAllBindingOverrides();

        if (PlayerPrefs.HasKey(PLAYER_PREFS_BINDINGS))
        {
            string overridesJson = PlayerPrefs.GetString(PLAYER_PREFS_BINDINGS);
            if (!string.IsNullOrEmpty(overridesJson))
            {
                actions.LoadBindingOverridesFromJson(overridesJson);
            }
        }
    }

    private static void ReloadOverridesEverywhere(string overridesJson)
    {
        for (int i = 0; i < activeInstances.Count; i++)
        {
            GameInput instance = activeInstances[i];
            if (instance == null || instance.playerInput == null || instance.playerInput.actions == null)
            {
                continue;
            }

            instance.playerInput.actions.RemoveAllBindingOverrides();
            if (!string.IsNullOrEmpty(overridesJson))
            {
                instance.playerInput.actions.LoadBindingOverridesFromJson(overridesJson);
            }
        }

        if (fallbackWrapper != null)
        {
            fallbackWrapper.asset.RemoveAllBindingOverrides();
            if (!string.IsNullOrEmpty(overridesJson))
            {
                fallbackWrapper.asset.LoadBindingOverridesFromJson(overridesJson);
            }
        }
    }
}
