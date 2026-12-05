using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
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
    [SerializeField] private GameObject panel;
    [SerializeField] private Image portrait;
    [SerializeField] private TMP_Text speakerName;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField, Min(1f)] private float charactersPerSecond = 35f;

    private InputAction interact;
    private DialogueLine[] lines;
    private int lineIndex;
    private int characterCount;
    private int openedFrame;
    private int closedFrame = -1;
    private float visibleCharacters;

    public bool IsActive => lines != null;
    public bool ClosedThisFrame => closedFrame == Time.frameCount;

    private void Awake()
    {
        interact = InputSystem.actions.FindAction("Player/Interact", true);
        panel.SetActive(false);
    }

    public void StartDialogue(DialogueLine[] dialogue)
    {
        if (!isActiveAndEnabled || IsActive || ClosedThisFrame || Time.timeScale == 0f || dialogue == null || dialogue.Length == 0)
            return;

        lines = dialogue;
        lineIndex = 0;
        openedFrame = Time.frameCount;
        panel.SetActive(true);
        ShowLine();
    }

    private void Update()
    {
        if (!IsActive || Time.timeScale == 0f)
            return;

        if (Time.frameCount != openedFrame && interact.WasPressedThisFrame())
        {
            if (dialogueText.maxVisibleCharacters < characterCount)
            {
                dialogueText.maxVisibleCharacters = characterCount;
                visibleCharacters = characterCount;
            }
            else if (++lineIndex < lines.Length)
            {
                ShowLine();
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
        dialogueText.ForceMeshUpdate();
        characterCount = dialogueText.textInfo.characterCount;
        visibleCharacters = 0f;
    }

    private void OnDisable()
    {
        CloseDialogue();
    }

    private void CloseDialogue()
    {
        if (IsActive)
            closedFrame = Time.frameCount;

        lines = null;
        panel.SetActive(false);
    }
}
