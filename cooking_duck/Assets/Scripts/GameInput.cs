using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static event EventHandler OnAnyPauseGame;

    public event EventHandler OnInteractAction;
    public event EventHandler OnInteractAlternateAction;
    public event EventHandler OnStackAction;
    public event EventHandler OnPauseGame;

    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction interactAction;
    private InputAction interactAlternateAction;
    private InputAction stackAction;
    private InputAction pauseAction;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        if (playerInput == null || playerInput.actions == null)
        {
            Debug.LogError("GameInput requires a PlayerInput component with an actions asset.", this);
            return;
        }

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
}
