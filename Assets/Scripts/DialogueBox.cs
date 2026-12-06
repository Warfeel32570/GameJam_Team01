using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class DialogueLine
{
    [SerializeField] private string speakerName;
    [SerializeField] private Sprite portrait;
    [SerializeField, TextArea] private string text;

    public string SpeakerName => speakerName;
    public Sprite Portrait => portrait;
    public string Text => text;
}

public class DialogueBox : MonoBehaviour
{
    private const int ChoicesPerPage = 6;

    [SerializeField] private GameObject panel;
    [SerializeField] private Image portrait;
    [SerializeField] private TMP_Text speakerName;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField, Min(1f)] private float charactersPerSecond = 35f;
    [SerializeField] private Image choiceTemplate;
    [SerializeField] private Color choiceColor = new Color(0.09f, 0.12f, 0.18f);
    [SerializeField] private Color selectedChoiceColor = new Color(0.23f, 0.34f, 0.52f);
    [SerializeField] private Sprite cutsceneButton;
    [SerializeField] private Sprite selectedCutsceneButton;
    [SerializeField] private GameObject continueArrow;

    private InputAction interact;
    private DialogueLine[] lines;
    private int lineIndex;
    private int characterCount;
    private int openedFrame;
    private int closedFrame = -1;
    private float visibleCharacters;
    private DialogueChoice[] choices;
    private RectTransform choiceList;
    private TMP_Text[] choiceLabels;
    private int selectedChoice;
    private bool standaloneChoices;
    private RectTransform panelRect;
    private Vector2 panelSize;
    private Vector2 panelPosition;
    private Vector2 portraitPosition;
    private CutscenePlayer cutscene;

    public bool IsActive => lines != null || choices != null || cutscene != null;
    public bool ClosedThisFrame => closedFrame == Time.frameCount;
    internal bool HasCutsceneChoices => cutscene != null && choiceList != null;

    public bool IsShowing(DialogueLine[] dialogue, int index) => lines == dialogue && lineIndex >= index;

    private void Awake()
    {
        interact = InputSystem.actions.FindAction("Player/Interact", true);
        panelRect = (RectTransform)panel.transform;
        panelSize = panelRect.sizeDelta;
        panelPosition = panelRect.anchoredPosition;
        portraitPosition = portrait.rectTransform.anchoredPosition;
        panel.SetActive(false);
    }

    public void StartDialogue(DialogueLine[] dialogue)
    {
        StartDialogue(dialogue, null);
    }

    public void StartDialogue(DialogueLine[] dialogue, DialogueChoice[] options)
    {
        if (!CanStart() || dialogue == null || dialogue.Length == 0)
            return;

        choices = GetChoices(options);
        OpenDialogue(dialogue);
    }

    public void StartStandaloneChoices(DialogueChoice[] options)
    {
        if (!CanStart())
            return;

        ShowStandaloneChoices(options);
    }

    internal bool TryBeginCutscene(CutscenePlayer player)
    {
        if (!CanStart())
            return false;

        cutscene = player;
        return true;
    }

    internal bool TryShowCutsceneChoices(CutscenePlayer player, DialogueChoice[] options)
    {
        return cutscene == player && choiceList == null && ShowStandaloneChoices(options);
    }

    internal void EndCutscene(CutscenePlayer player)
    {
        if (cutscene != player)
            return;

        CloseDialogue();
        cutscene = null;
    }

    private bool ShowStandaloneChoices(DialogueChoice[] options)
    {
        choices = GetChoices(options);
        if (choices == null)
            return false;

        standaloneChoices = true;
        openedFrame = Time.frameCount;
        ShowChoices();
        return true;
    }

    private bool CanStart()
    {
        return isActiveAndEnabled && !IsActive && !ClosedThisFrame && Time.timeScale != 0f;
    }

    private static DialogueChoice[] GetChoices(DialogueChoice[] options)
    {
        if (options == null)
            return null;

        DialogueChoice[] available = Array.FindAll(options, option => option != null && !string.IsNullOrWhiteSpace(option.Text));
        return available.Length == 0 ? null : available;
    }

    private void OpenDialogue(DialogueLine[] dialogue)
    {
        lines = dialogue;
        lineIndex = 0;
        openedFrame = Time.frameCount;
        panel.SetActive(true);
        ShowLine();
        ShowChoicesIfReady();
    }

    private void Update()
    {
        SoundManager.SetTalking(lines != null && Time.timeScale > 0f && dialogueText.maxVisibleCharacters < characterCount);

        if ((lines == null && choices == null) || Time.timeScale == 0f)
            return;

        continueArrow.SetActive(lines != null && choiceList == null && dialogueText.maxVisibleCharacters >= characterCount);

        if (choiceList != null)
        {
            if (Time.frameCount != openedFrame)
                UpdateChoices();
            return;
        }

        bool clicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        if (Time.frameCount != openedFrame && (interact.WasPressedThisFrame() || clicked))
        {
            if (dialogueText.maxVisibleCharacters < characterCount)
            {
                dialogueText.maxVisibleCharacters = characterCount;
                visibleCharacters = characterCount;
                ShowChoicesIfReady();
            }
            else if (++lineIndex < lines.Length)
            {
                ShowLine();
                ShowChoicesIfReady();
            }
            else
            {
                CloseDialogue();
            }

            return;
        }

        if (visibleCharacters < characterCount)
        {
            visibleCharacters = Mathf.Min(characterCount, visibleCharacters + Time.deltaTime * charactersPerSecond);
            dialogueText.maxVisibleCharacters = (int)visibleCharacters;
            ShowChoicesIfReady();
        }
    }

    private void ShowLine()
    {
        DialogueLine line = lines[lineIndex];
        speakerName.text = line.SpeakerName;
        portrait.sprite = line.Portrait;
        portrait.enabled = line.Portrait != null;
        dialogueText.text = line.Text;
        dialogueText.maxVisibleCharacters = 0;
        continueArrow.SetActive(false);
        dialogueText.ForceMeshUpdate();
        characterCount = dialogueText.textInfo.characterCount;
        visibleCharacters = 0f;
    }

    private void ShowChoicesIfReady()
    {
        if (choices != null && lineIndex == lines.Length - 1 && dialogueText.maxVisibleCharacters >= characterCount)
            ShowChoices();
    }

    private void ShowChoices()
    {
        choiceList = new GameObject("Choices", typeof(RectTransform)).GetComponent<RectTransform>();
        choiceList.SetParent(standaloneChoices ? transform : panelRect, false);
        choiceList.anchorMin = Vector2.zero;
        choiceList.anchorMax = Vector2.one;
        choiceList.offsetMin = Vector2.zero;
        choiceList.offsetMax = Vector2.zero;
        int count = Mathf.Min(choices.Length, ChoicesPerPage);
        choiceLabels = new TMP_Text[count];
        selectedChoice = standaloneChoices ? -1 : 0;
        openedFrame = Time.frameCount;

        if (!standaloneChoices)
        {
            float extraHeight = 18f * count;
            panelRect.sizeDelta = panelSize + Vector2.up * extraHeight;
            panelRect.anchoredPosition = panelPosition + Vector2.up * (extraHeight / 2f);
            portrait.rectTransform.anchoredPosition = portraitPosition + Vector2.up * extraHeight;
        }

        for (int i = 0; i < count; i++)
            choiceLabels[i] = CreateChoiceLabel(i, count);

        RefreshChoices();
    }

    private TMP_Text CreateChoiceLabel(int index, int count)
    {
        Image background = Instantiate(choiceTemplate, choiceList);
        background.gameObject.SetActive(true);
        RectTransform row = background.rectTransform;

        if (standaloneChoices)
        {
            float left = index % 2 == 0 ? -180f : 20f;
            float top = 22f * Mathf.CeilToInt(count / 2f) - 44f * (index / 2);
            row.anchorMin = new Vector2(0.5f, 0.15f);
            row.anchorMax = new Vector2(0.5f, 0.15f);
            row.offsetMin = new Vector2(left, top - 40f);
            row.offsetMax = new Vector2(left + 160f, top);
        }
        else
        {
            float bottom = 8f + 18f * (count - index - 1);
            row.anchorMin = new Vector2(0, 0);
            row.anchorMax = new Vector2(0, 0);
            row.offsetMin = new Vector2(12f, bottom);
            row.offsetMax = new Vector2(252f, bottom + 16f);
        }

        int slot = index;
        background.GetComponent<Button>().onClick.AddListener(() => ClickChoice(slot));

        TMP_Text label = background.GetComponentInChildren<TMP_Text>(true);
        label.alignment = standaloneChoices ? TextAlignmentOptions.Center : TextAlignmentOptions.MidlineLeft;
        if (standaloneChoices)
        {
            label.rectTransform.offsetMin = new Vector2(8f, 0);
            label.rectTransform.offsetMax = new Vector2(-8f, 0);
        }
        return label;
    }

    private void RefreshChoices()
    {
        int first = selectedChoice / ChoicesPerPage * ChoicesPerPage;
        for (int i = 0; i < choiceLabels.Length; i++)
        {
            int index = first + i;
            TMP_Text label = choiceLabels[i];
            Image background = label.transform.parent.GetComponent<Image>();
            background.gameObject.SetActive(index < choices.Length);
            if (index >= choices.Length)
                continue;

            bool selected = index == selectedChoice;
            label.text = choices[index].Text;
            if (standaloneChoices)
            {
                background.sprite = selected ? selectedCutsceneButton : cutsceneButton;
                background.color = Color.white;
            }
            else
            {
                background.color = selected ? selectedChoiceColor : choiceColor;
            }
        }
    }

    private void UpdateChoices()
    {
        Mouse mouse = Mouse.current;
        if (standaloneChoices && mouse != null && (selectedChoice < 0 || mouse.delta.ReadValue() != Vector2.zero))
        {
            int hovered = GetHoveredChoice(mouse.position.ReadValue());
            if (hovered != selectedChoice)
            {
                selectedChoice = hovered;
                RefreshChoices();
            }
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            bool previous = keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame ||
                (standaloneChoices && (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame));
            bool next = keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame ||
                (standaloneChoices && (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame));
            if (previous != next)
            {
                selectedChoice = (selectedChoice + (next ? 1 : -1) + choices.Length) % choices.Length;
                RefreshChoices();
            }
        }

        if (interact.WasPressedThisFrame() && selectedChoice >= 0)
            ConfirmChoice();
    }

    private int GetHoveredChoice(Vector2 mousePosition)
    {
        for (int i = 0; i < choiceLabels.Length; i++)
        {
            RectTransform row = (RectTransform)choiceLabels[i].transform.parent;
            if (row.gameObject.activeSelf && RectTransformUtility.RectangleContainsScreenPoint(row, mousePosition))
                return i;
        }

        return -1;
    }

    private void ClickChoice(int slot)
    {
        if (Time.frameCount == openedFrame || Time.timeScale == 0f || choiceList == null || choices == null ||
            slot < 0 || slot >= choiceLabels.Length)
            return;

        int index = selectedChoice / ChoicesPerPage * ChoicesPerPage + slot;
        if (index >= choices.Length)
            return;

        selectedChoice = index;
        ConfirmChoice();
    }

    private void ConfirmChoice()
    {
        SoundManager.PlayChoice();
        DialogueChoice choice = choices[selectedChoice];
        choice.ApplyRouteFlag();

        bool hasScene = !string.IsNullOrWhiteSpace(choice.SceneName);
        if (hasScene && !Application.CanStreamedLevelBeLoaded(choice.SceneName))
        {
            Debug.LogWarning("Scene is not in Build Settings: " + choice.SceneName);
            hasScene = false;
        }

        if (cutscene != null && (hasScene || HasFollowUp(choice)))
        {
            HideChoices();
            cutscene.FadeOut(() => CompleteChoice(choice, hasScene));
            return;
        }

        CompleteChoice(choice, hasScene);
    }

    private static bool HasFollowUp(DialogueChoice choice)
    {
        return choice.FollowUp != null && choice.FollowUp.Length > 0;
    }

    private void CompleteChoice(DialogueChoice choice, bool hasScene)
    {
        if (hasScene)
        {
            CloseDialogue();
            if (GameManager.instance != null)
                GameManager.instance.SaveGame(choice.SceneName);
            SceneManager.LoadScene(choice.SceneName);
        }
        else if (HasFollowUp(choice))
        {
            HideChoices();
            OpenDialogue(choice.FollowUp);
        }
        else
        {
            CloseDialogue();
        }
    }

    private void HideChoices()
    {
        choices = null;
        standaloneChoices = false;
        if (choiceList == null)
            return;

        choiceList.gameObject.SetActive(false);
        Destroy(choiceList.gameObject);
        choiceList = null;
        choiceLabels = null;
        panelRect.sizeDelta = panelSize;
        panelRect.anchoredPosition = panelPosition;
        portrait.rectTransform.anchoredPosition = portraitPosition;
    }

    private void OnDisable()
    {
        SoundManager.SetTalking(false);

        if (cutscene != null)
            cutscene.Stop();
        else
            CloseDialogue();
    }

    private void CloseDialogue()
    {
        if (IsActive)
            closedFrame = Time.frameCount;

        lines = null;
        HideChoices();
        panel.SetActive(false);
    }
}
