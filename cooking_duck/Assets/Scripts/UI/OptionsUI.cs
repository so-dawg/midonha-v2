using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OptionsUI : MonoBehaviour
{
    public static OptionsUI Instance { get; private set; }

    [SerializeField] private Button soundEffectsButton;
    [SerializeField] private TextMeshProUGUI soundEffectsText;
    [SerializeField] private Button musicButton;
    [SerializeField] private TextMeshProUGUI musicText;
    [SerializeField] private Button backButton;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Button moveUpButton;
    [SerializeField] private Button moveRightButton;
    [SerializeField] private Button moveLeftButton;
    [SerializeField] private Button moveDownButton;
    [SerializeField] private Button interactButton;
    [SerializeField] private Button interactAltButton;
    [SerializeField] private Button stackButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button gamepadMoveButton;
    [SerializeField] private Button gamepadInteractButton;
    [SerializeField] private Button gamepadInteractAltButton;
    [SerializeField] private Button gamepadStackButton;
    [SerializeField] private Button gamepadPauseButton;
    [SerializeField] private Button keyboardTabButton;
    [SerializeField] private Button controllerTabButton;
    [SerializeField] private Button resetBindingsButton;
    [SerializeField] private TextMeshProUGUI moveUpText;
    [SerializeField] private TextMeshProUGUI moveRightText;
    [SerializeField] private TextMeshProUGUI moveLeftText;
    [SerializeField] private TextMeshProUGUI moveDownText;
    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private TextMeshProUGUI interactAltText;
    [SerializeField] private TextMeshProUGUI stackText;
    [SerializeField] private TextMeshProUGUI pauseText;
    [SerializeField] private TextMeshProUGUI gamepadMoveText;
    [SerializeField] private TextMeshProUGUI gamepadInteractText;
    [SerializeField] private TextMeshProUGUI gamepadInteractAltText;
    [SerializeField] private TextMeshProUGUI gamepadStackText;
    [SerializeField] private TextMeshProUGUI gamepadPauseText;
    [SerializeField] private Transform pressToRebindKeyTransform;
    [SerializeField] private TextMeshProUGUI pressToRebindKeyText;

    private static readonly Color ActiveTabColor = new Color(0.55f, 0.42f, 0.14f, 1f);
    private static readonly Color InactiveTabColor = new Color(0.2f, 0.2f, 0.2f, 1f);

    private float MusicVolume = .3f;
    private GameObject keyboardKeybindsGroup;
    private GameObject controllerKeybindsGroup;
    private TextMeshProUGUI conflictWarningText;
    private EventSystem lockedEventSystem;
    private bool previousSendNavigationEvents;
    private GameInput.Binding? lastReboundBinding;

    private void Awake()
    {
        Instance = this;

        soundEffectsButton.onClick.AddListener(() =>
        {
            SoundManger.Instance.ChangeVolume();
            UpdateVisual();
        });

        musicButton.onClick.AddListener(() =>
        {
            ChangeVolumeOfMusic();
            UpdateVisual();
        });

        backButton.onClick.AddListener(() =>
        {
            Hide();
        });

        if (!HasConfiguredKeybindUI())
        {
            EnsureKeybindUI();
        }

        if (pressToRebindKeyTransform == null)
        {
            CreatePressToRebindOverlay();
        }

        if (keyboardTabButton != null)
        {
            keyboardTabButton.onClick.AddListener(() => SetActiveTab(controllerTab: false));
        }

        if (controllerTabButton != null)
        {
            controllerTabButton.onClick.AddListener(() => SetActiveTab(controllerTab: true));
        }

        BindRebindButton(moveUpButton, GameInput.Binding.Up);
        BindRebindButton(moveDownButton, GameInput.Binding.Down);
        BindRebindButton(moveLeftButton, GameInput.Binding.Left);
        BindRebindButton(moveRightButton, GameInput.Binding.Right);
        BindRebindButton(interactButton, GameInput.Binding.Interact);
        BindRebindButton(interactAltButton, GameInput.Binding.InteractAlt);
        BindRebindButton(stackButton, GameInput.Binding.Stack);
        BindRebindButton(pauseButton, GameInput.Binding.Pause);

        BindRebindButton(gamepadMoveButton, GameInput.Binding.Gamepad_Move);
        BindRebindButton(gamepadInteractButton, GameInput.Binding.Gamepad_Interact);
        BindRebindButton(gamepadInteractAltButton, GameInput.Binding.Gamepad_InteractAlt);
        BindRebindButton(gamepadStackButton, GameInput.Binding.Gamepad_Stack);
        BindRebindButton(gamepadPauseButton, GameInput.Binding.Gamepad_Pause);

        if (resetBindingsButton != null)
        {
            resetBindingsButton.onClick.AddListener(() =>
            {
                lastReboundBinding = null;
                GameInput.ResetBindings();
                UpdateVisual();
            });
        }

        if (keyboardKeybindsGroup != null && controllerKeybindsGroup != null)
        {
            SetActiveTab(controllerTab: false);
        }
    }

    private void Start()
    {
        if (KitchenGameManager.Instance != null)
        {
            KitchenGameManager.Instance.OnGameUnpaused += KitchenGameManager_OnGameUnpaused;
        }
        GameInput.OnAnyBindingsChanged += GameInput_OnAnyBindingsChanged;

        if (audioSource != null)
        {
            audioSource.volume = MusicVolume;
        }

        UpdateVisual();
        HidePressToRebindKey();
        Hide();
    }

    private void OnDestroy()
    {
        GameInput.CancelActiveRebind();
        RestoreEventSystem();

        if (KitchenGameManager.Instance != null)
        {
            KitchenGameManager.Instance.OnGameUnpaused -= KitchenGameManager_OnGameUnpaused;
        }
        GameInput.OnAnyBindingsChanged -= GameInput_OnAnyBindingsChanged;

        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void KitchenGameManager_OnGameUnpaused(object sender, EventArgs e)
    {
        Hide();
    }

    private void GameInput_OnAnyBindingsChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        if (soundEffectsText != null && SoundManger.Instance != null)
        {
            soundEffectsText.text = "Sound Effects: " + Mathf.Round(SoundManger.Instance.getVolume() * 10f);
        }

        if (musicText != null)
        {
            musicText.text = "Music: " + Mathf.Round(MusicVolume * 10f);
        }

        SetBindingLabel(moveUpText, GameInput.Binding.Up);
        SetBindingLabel(moveDownText, GameInput.Binding.Down);
        SetBindingLabel(moveLeftText, GameInput.Binding.Left);
        SetBindingLabel(moveRightText, GameInput.Binding.Right);
        SetBindingLabel(interactText, GameInput.Binding.Interact);
        SetBindingLabel(interactAltText, GameInput.Binding.InteractAlt);
        SetBindingLabel(stackText, GameInput.Binding.Stack);
        SetBindingLabel(pauseText, GameInput.Binding.Pause);

        SetBindingLabel(gamepadMoveText, GameInput.Binding.Gamepad_Move);
        SetBindingLabel(gamepadInteractText, GameInput.Binding.Gamepad_Interact);
        SetBindingLabel(gamepadInteractAltText, GameInput.Binding.Gamepad_InteractAlt);
        SetBindingLabel(gamepadStackText, GameInput.Binding.Gamepad_Stack);
        SetBindingLabel(gamepadPauseText, GameInput.Binding.Gamepad_Pause);

        UpdateConflictWarning();
    }

    private void SetActiveTab(bool controllerTab)
    {
        lastReboundBinding = null;

        if (keyboardKeybindsGroup != null)
        {
            keyboardKeybindsGroup.SetActive(!controllerTab);
        }

        if (controllerKeybindsGroup != null)
        {
            controllerKeybindsGroup.SetActive(controllerTab);
        }

        SetTabButtonVisual(keyboardTabButton, !controllerTab);
        SetTabButtonVisual(controllerTabButton, controllerTab);

        UpdateConflictWarning();
    }

    private static void SetTabButtonVisual(Button button, bool isActive)
    {
        if (button == null) return;

        Image img = button.GetComponent<Image>();
        if (img != null)
        {
            img.color = isActive ? ActiveTabColor : InactiveTabColor;
        }

        TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label != null)
        {
            label.color = isActive ? Color.white : new Color(0.75f, 0.75f, 0.75f, 1f);
        }
    }

    private static void SetBindingLabel(TextMeshProUGUI label, GameInput.Binding binding)
    {
        if (label != null)
        {
            label.text = GameInput.GetBindingText(binding);
        }
    }

    private void UpdateConflictWarning()
    {
        if (conflictWarningText == null) return;

        if (lastReboundBinding.HasValue)
        {
            GameInput.Binding? conflict = GameInput.GetConflictingBinding(lastReboundBinding.Value);
            if (conflict.HasValue)
            {
                string keyName = GameInput.GetBindingText(lastReboundBinding.Value);
                conflictWarningText.text = $"Note: '{keyName}' is also bound to {GetDisplayName(conflict.Value)}";
                conflictWarningText.gameObject.SetActive(true);
                return;
            }
        }

        conflictWarningText.text = string.Empty;
        conflictWarningText.gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        UpdateVisual();
    }

    public void Hide()
    {
        GameInput.CancelActiveRebind();
        RestoreEventSystem();
        HidePressToRebindKey();
        gameObject.SetActive(false);
    }

    private void ChangeVolumeOfMusic()
    {
        int volumeStep = Mathf.RoundToInt(MusicVolume * 10f);
        volumeStep = (volumeStep + 1) % 10;
        MusicVolume = volumeStep / 10f;
        if (audioSource != null)
        {
            audioSource.volume = MusicVolume;
        }
    }

    private void BindRebindButton(Button button, GameInput.Binding binding)
    {
        if (button == null) return;

        button.onClick.AddListener(() => RebindBinding(binding));
    }

    private void RebindBinding(GameInput.Binding binding)
    {
        ShowPressToRebindKey(binding);
        LockEventSystem();

        GameInput.RebindBinding(
            binding,
            onActionRebound: () =>
            {
                lastReboundBinding = binding;
                RestoreEventSystem();
                HidePressToRebindKey();
                UpdateVisual();
            },
            onCancel: () =>
            {
                RestoreEventSystem();
                HidePressToRebindKey();
            }
        );
    }

    private void ShowPressToRebindKey(GameInput.Binding binding)
    {
        if (pressToRebindKeyTransform == null) return;

        if (pressToRebindKeyText != null)
        {
            string cancelHint = binding == GameInput.Binding.Pause ? "Right-Click to cancel" : "Esc to cancel";
            string prompt;
            if (GameInput.IsVector2Binding(binding))
            {
                prompt = $"Move a stick or press D-Pad for {GetDisplayName(binding)}";
            }
            else if (GameInput.IsGamepadBinding(binding))
            {
                prompt = $"Press a controller button for {GetDisplayName(binding)}";
            }
            else
            {
                prompt = $"Press a key for {GetDisplayName(binding)}";
            }

            pressToRebindKeyText.text = $"{prompt}\n<size=60%><color=#CCCCCC>({cancelHint})</color></size>";
        }

        pressToRebindKeyTransform.SetAsLastSibling();
        pressToRebindKeyTransform.gameObject.SetActive(true);
    }

    private void HidePressToRebindKey()
    {
        if (pressToRebindKeyTransform != null)
        {
            pressToRebindKeyTransform.gameObject.SetActive(false);
        }
    }

    private void LockEventSystem()
    {
        RestoreEventSystem();

        EventSystem current = EventSystem.current;
        if (current != null)
        {
            lockedEventSystem = current;
            previousSendNavigationEvents = current.sendNavigationEvents;
            current.sendNavigationEvents = false;
            current.SetSelectedGameObject(null);
        }
    }

    private void RestoreEventSystem()
    {
        if (lockedEventSystem != null)
        {
            lockedEventSystem.sendNavigationEvents = previousSendNavigationEvents;
            lockedEventSystem = null;
        }
    }

    private bool HasConfiguredKeybindUI()
    {
        return moveUpButton != null
            && moveDownButton != null
            && moveLeftButton != null
            && moveRightButton != null
            && interactButton != null
            && interactAltButton != null
            && pauseButton != null
            && gamepadMoveButton != null
            && gamepadInteractButton != null
            && gamepadInteractAltButton != null
            && gamepadStackButton != null
            && gamepadPauseButton != null;
    }

    private void EnsureKeybindUI()
    {
        if (soundEffectsButton == null || musicButton == null || backButton == null)
        {
            Debug.LogWarning("OptionsUI is missing base buttons needed to build keybind controls.", this);
            return;
        }

        // Arrange existing header and buttons into a two-column layout (Audio left, Keybinds right)
        TextMeshProUGUI titleText = FindTitleText();
        TMP_FontAsset fontAsset = soundEffectsText != null ? soundEffectsText.font : (titleText != null ? titleText.font : null);
        Material fontMaterial = soundEffectsText != null ? soundEffectsText.fontSharedMaterial : (titleText != null ? titleText.fontSharedMaterial : null);

        if (titleText != null)
        {
            SetRectTransform(titleText.rectTransform, new Vector2(0f, 405f), new Vector2(800f, 120f));
            titleText.fontSize = 110f;
            titleText.alignment = TextAlignmentOptions.Center;
        }

        ConfigureStyledButton(soundEffectsButton, soundEffectsText, new Vector2(-520f, 160f), new Vector2(560f, 100f), 38f);
        ConfigureStyledButton(musicButton, musicText, new Vector2(-520f, 45f), new Vector2(560f, 100f), 38f);
        ConfigureStyledButton(backButton, backButton.GetComponentInChildren<TextMeshProUGUI>(true), new Vector2(0f, -405f), new Vector2(500f, 110f), 48f);

        CreateHeaderLabel("AudioHeader", "Audio", new Vector2(-520f, 265f), new Vector2(560f, 60f), fontAsset, fontMaterial);
        CreateHeaderLabel("KeybindsHeader", "Keybinds", new Vector2(330f, 265f), new Vector2(920f, 60f), fontAsset, fontMaterial);

        if (resetBindingsButton == null)
        {
            (Button resetBtn, TextMeshProUGUI resetTxt) = CloneButton(transform, "ResetBindingsButton", new Vector2(-520f, -70f), new Vector2(560f, 100f), 36f);
            resetBtn.GetComponent<Image>().color = new Color(0.38f, 0.2f, 0.2f, 1f);
            resetTxt.text = "Reset Keybinds";
            resetBindingsButton = resetBtn;
        }

        if (keyboardTabButton == null)
        {
            (Button kbTab, TextMeshProUGUI kbTabText) = CloneButton(transform, "KeyboardTabButton", new Vector2(185f, 198f), new Vector2(270f, 58f), 30f);
            kbTabText.text = "Keyboard";
            keyboardTabButton = kbTab;
        }

        if (controllerTabButton == null)
        {
            (Button gpTab, TextMeshProUGUI gpTabText) = CloneButton(transform, "ControllerTabButton", new Vector2(475f, 198f), new Vector2(270f, 58f), 30f);
            gpTabText.text = "Controller";
            controllerTabButton = gpTab;
        }

        keyboardKeybindsGroup = CreateGroupObject("KeyboardKeybindsGroup");
        var keyboardRows = new List<(GameInput.Binding binding, Vector2 pos, Action<Button, TextMeshProUGUI> assign)>
        {
            (GameInput.Binding.Up, new Vector2(80f, 100f), (b, t) => { moveUpButton = b; moveUpText = t; }),
            (GameInput.Binding.Down, new Vector2(80f, -5f), (b, t) => { moveDownButton = b; moveDownText = t; }),
            (GameInput.Binding.Left, new Vector2(80f, -110f), (b, t) => { moveLeftButton = b; moveLeftText = t; }),
            (GameInput.Binding.Right, new Vector2(80f, -215f), (b, t) => { moveRightButton = b; moveRightText = t; }),
            (GameInput.Binding.Interact, new Vector2(580f, 100f), (b, t) => { interactButton = b; interactText = t; }),
            (GameInput.Binding.InteractAlt, new Vector2(580f, -5f), (b, t) => { interactAltButton = b; interactAltText = t; }),
            (GameInput.Binding.Stack, new Vector2(580f, -110f), (b, t) => { stackButton = b; stackText = t; }),
            (GameInput.Binding.Pause, new Vector2(580f, -215f), (b, t) => { pauseButton = b; pauseText = t; }),
        };

        for (int i = 0; i < keyboardRows.Count; i++)
        {
            var row = keyboardRows[i];
            CreateKeybindRow(keyboardKeybindsGroup.transform, row.binding, row.pos, fontAsset, fontMaterial, row.assign);
        }

        controllerKeybindsGroup = CreateGroupObject("ControllerKeybindsGroup");
        var controllerRows = new List<(GameInput.Binding binding, Vector2 pos, Action<Button, TextMeshProUGUI> assign)>
        {
            (GameInput.Binding.Gamepad_Move, new Vector2(80f, 100f), (b, t) => { gamepadMoveButton = b; gamepadMoveText = t; }),
            (GameInput.Binding.Gamepad_Interact, new Vector2(80f, -5f), (b, t) => { gamepadInteractButton = b; gamepadInteractText = t; }),
            (GameInput.Binding.Gamepad_InteractAlt, new Vector2(80f, -110f), (b, t) => { gamepadInteractAltButton = b; gamepadInteractAltText = t; }),
            (GameInput.Binding.Gamepad_Stack, new Vector2(580f, 100f), (b, t) => { gamepadStackButton = b; gamepadStackText = t; }),
            (GameInput.Binding.Gamepad_Pause, new Vector2(580f, -5f), (b, t) => { gamepadPauseButton = b; gamepadPauseText = t; }),
        };

        for (int i = 0; i < controllerRows.Count; i++)
        {
            var row = controllerRows[i];
            CreateKeybindRow(controllerKeybindsGroup.transform, row.binding, row.pos, fontAsset, fontMaterial, row.assign);
        }

        GameObject tipGO = new GameObject("ControllerTipText", typeof(RectTransform), typeof(TextMeshProUGUI));
        tipGO.transform.SetParent(controllerKeybindsGroup.transform, false);
        SetRectTransform(tipGO.GetComponent<RectTransform>(), new Vector2(330f, -215f), new Vector2(900f, 50f));
        TextMeshProUGUI tipText = tipGO.GetComponent<TextMeshProUGUI>();
        if (fontAsset != null) tipText.font = fontAsset;
        if (fontMaterial != null) tipText.fontSharedMaterial = fontMaterial;
        tipText.text = "Tip: For Move, tilt Left Stick, Right Stick, or press D-Pad";
        tipText.fontSize = 26f;
        tipText.alignment = TextAlignmentOptions.Center;
        tipText.color = new Color(0.8f, 0.8f, 0.8f, 1f);
        tipText.textWrappingMode = TextWrappingModes.NoWrap;

        controllerKeybindsGroup.SetActive(false);

        GameObject warningGO = new GameObject("ConflictWarningText", typeof(RectTransform), typeof(TextMeshProUGUI));
        warningGO.transform.SetParent(transform, false);
        RectTransform warningRect = warningGO.GetComponent<RectTransform>();
        SetRectTransform(warningRect, new Vector2(330f, -295f), new Vector2(920f, 50f));
        conflictWarningText = warningGO.GetComponent<TextMeshProUGUI>();
        if (fontAsset != null) conflictWarningText.font = fontAsset;
        if (fontMaterial != null) conflictWarningText.fontSharedMaterial = fontMaterial;
        conflictWarningText.fontSize = 28f;
        conflictWarningText.alignment = TextAlignmentOptions.Center;
        conflictWarningText.color = new Color(1f, 0.82f, 0.35f, 1f);
        conflictWarningText.textWrappingMode = TextWrappingModes.NoWrap;
        warningGO.SetActive(false);
    }

    private GameObject CreateGroupObject(string objectName)
    {
        GameObject group = new GameObject(objectName, typeof(RectTransform));
        group.transform.SetParent(transform, false);
        SetRectTransform(group.GetComponent<RectTransform>(), Vector2.zero, Vector2.zero);
        return group;
    }

    private void CreateKeybindRow(
        Transform parent,
        GameInput.Binding binding,
        Vector2 rowPosition,
        TMP_FontAsset fontAsset,
        Material fontMaterial,
        Action<Button, TextMeshProUGUI> assign)
    {
        string displayName = GetDisplayName(binding);

        GameObject labelGO = new GameObject($"{binding}Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGO.transform.SetParent(parent, false);
        RectTransform labelRect = labelGO.GetComponent<RectTransform>();
        SetRectTransform(labelRect, rowPosition + new Vector2(-115f, 0f), new Vector2(230f, 80f));
        TextMeshProUGUI label = labelGO.GetComponent<TextMeshProUGUI>();
        if (fontAsset != null) label.font = fontAsset;
        if (fontMaterial != null) label.fontSharedMaterial = fontMaterial;
        label.text = displayName;
        label.fontSize = 34f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.MidlineRight;
        label.color = Color.white;
        label.textWrappingMode = TextWrappingModes.NoWrap;

        (Button btn, TextMeshProUGUI btnText) = CloneButton(parent, $"{binding}Button", rowPosition + new Vector2(115f, 0f), new Vector2(200f, 80f), 32f);
        btnText.enableAutoSizing = true;
        btnText.fontSizeMin = 16f;
        btnText.fontSizeMax = 34f;

        assign(btn, btnText);
    }

    private (Button button, TextMeshProUGUI text) CloneButton(Transform parent, string objectName, Vector2 anchoredPosition, Vector2 size, float fontSize)
    {
        GameObject clone = Instantiate(soundEffectsButton.gameObject, parent);
        clone.name = objectName;
        clone.SetActive(true);

        Button button = clone.GetComponent<Button>();
        button.onClick = new Button.ButtonClickedEvent();

        TextMeshProUGUI text = clone.GetComponentInChildren<TextMeshProUGUI>(true);
        ConfigureStyledButton(button, text, anchoredPosition, size, fontSize);

        return (button, text);
    }

    private static void ConfigureStyledButton(Button button, TextMeshProUGUI text, Vector2 anchoredPosition, Vector2 size, float fontSize)
    {
        RectTransform rect = button.GetComponent<RectTransform>();
        SetRectTransform(rect, anchoredPosition, size);

        if (text != null)
        {
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
        }
    }

    private void CreateHeaderLabel(string objectName, string text, Vector2 anchoredPosition, Vector2 size, TMP_FontAsset fontAsset, Material fontMaterial)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(transform, false);
        SetRectTransform(go.GetComponent<RectTransform>(), anchoredPosition, size);

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        if (fontAsset != null) tmp.font = fontAsset;
        if (fontMaterial != null) tmp.fontSharedMaterial = fontMaterial;
        tmp.text = text;
        tmp.fontSize = 48f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 0.9f, 0.55f, 1f);
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
    }

    private void CreatePressToRebindOverlay()
    {
        TextMeshProUGUI sourceText = soundEffectsText != null ? soundEffectsText : FindTitleText();
        TMP_FontAsset fontAsset = sourceText != null ? sourceText.font : null;
        Material fontMaterial = sourceText != null ? sourceText.fontSharedMaterial : null;

        GameObject overlayGO = new GameObject("PressToRebindKeyUI", typeof(RectTransform), typeof(Image));
        overlayGO.transform.SetParent(transform, false);
        RectTransform overlayRect = overlayGO.GetComponent<RectTransform>();
        SetRectTransform(overlayRect, Vector2.zero, new Vector2(2460f, 1340f));
        Image overlayImage = overlayGO.GetComponent<Image>();
        overlayImage.color = new Color(0f, 0f, 0f, 0.8f);
        overlayImage.raycastTarget = true;

        GameObject boxGO = new GameObject("PromptBox", typeof(RectTransform), typeof(Image), typeof(Outline), typeof(Shadow));
        boxGO.transform.SetParent(overlayGO.transform, false);
        RectTransform boxRect = boxGO.GetComponent<RectTransform>();
        SetRectTransform(boxRect, Vector2.zero, new Vector2(920f, 260f));
        Image boxImage = boxGO.GetComponent<Image>();
        boxImage.color = new Color(0.18f, 0.18f, 0.18f, 1f);
        Outline outline = boxGO.GetComponent<Outline>();
        outline.effectColor = new Color(1f, 1f, 1f, 0.6f);
        outline.effectDistance = new Vector2(3f, 3f);

        GameObject textGO = new GameObject("PromptText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGO.transform.SetParent(boxGO.transform, false);
        RectTransform textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(40f, 20f);
        textRect.offsetMax = new Vector2(-40f, -20f);

        pressToRebindKeyText = textGO.GetComponent<TextMeshProUGUI>();
        if (fontAsset != null) pressToRebindKeyText.font = fontAsset;
        if (fontMaterial != null) pressToRebindKeyText.fontSharedMaterial = fontMaterial;
        pressToRebindKeyText.fontSize = 48f;
        pressToRebindKeyText.fontStyle = FontStyles.Bold;
        pressToRebindKeyText.alignment = TextAlignmentOptions.Center;
        pressToRebindKeyText.color = Color.white;
        pressToRebindKeyText.richText = true;
        pressToRebindKeyText.text = "Press a key to rebind...";

        pressToRebindKeyTransform = overlayGO.transform;
        overlayGO.SetActive(false);
    }

    private TextMeshProUGUI FindTitleText()
    {
        Transform titleTransform = transform.Find("OptionsText");
        return titleTransform != null ? titleTransform.GetComponent<TextMeshProUGUI>() : null;
    }

    private static void SetRectTransform(RectTransform rect, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = sizeDelta;
    }

    private static string GetDisplayName(GameInput.Binding binding)
    {
        return binding switch
        {
            GameInput.Binding.Up => "Move Up",
            GameInput.Binding.Down => "Move Down",
            GameInput.Binding.Left => "Move Left",
            GameInput.Binding.Right => "Move Right",
            GameInput.Binding.Interact => "Interact",
            GameInput.Binding.InteractAlt => "Interact Alt",
            GameInput.Binding.Stack => "Stack",
            GameInput.Binding.Pause => "Pause",
            GameInput.Binding.Gamepad_Move => "Move",
            GameInput.Binding.Gamepad_Interact => "Interact",
            GameInput.Binding.Gamepad_InteractAlt => "Interact Alt",
            GameInput.Binding.Gamepad_Stack => "Stack",
            GameInput.Binding.Gamepad_Pause => "Pause",
            _ => binding.ToString()
        };
    }
}
