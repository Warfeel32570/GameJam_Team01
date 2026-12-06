using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[Serializable]
public class CutsceneFrame
{
    [SerializeField] private Texture2D image;
    [SerializeField, TextArea] private string text;
    [SerializeField] private DialogueChoice[] choices;

    public Texture2D Image => image;
    public string Text => text;
    public DialogueChoice[] Choices => choices;
}

public class CutscenePlayer : MonoBehaviour
{
    [SerializeField] private DialogueBox dialogueBox;
    [SerializeField] private CanvasGroup overlay;
    [SerializeField] private RawImage image;
    [SerializeField] private AspectRatioFitter imageFit;
    [SerializeField] private TMP_Text caption;
    [SerializeField] private GameObject continueHint;
    [SerializeField, Min(0.01f)] private float fadeDuration = 0.4f;
    [SerializeField, Min(1f)] private float charactersPerSecond = 35f;
    [SerializeField] private CutsceneFrame[] frames;

    private InputAction interact;
    private int frameIndex = -1;
    private int readyFrame;
    private int characterCount;
    private float visibleCharacters;
    private bool waitingForChoice;
    private bool fadingOut;
    private Action afterFade;

    public bool IsPlaying => frameIndex >= 0;

    private void Awake()
    {
        interact = InputSystem.actions.FindAction("Player/Interact", true);
        if (dialogueBox == null)
            dialogueBox = FindFirstObjectByType<DialogueBox>();

        overlay.gameObject.SetActive(false);
    }

    public void Play()
    {
        if (!isActiveAndEnabled || frameIndex >= 0 || frames == null || frames.Length == 0 ||
            dialogueBox == null || !dialogueBox.TryBeginCutscene(this))
            return;

        frameIndex = 0;
        overlay.alpha = 0f;
        continueHint.SetActive(false);
        overlay.gameObject.SetActive(true);
        ShowFrame();
    }

    private void Update()
    {
        if (frameIndex < 0 || Time.timeScale == 0f)
            return;

        if (fadingOut || overlay.alpha < 1f)
        {
            float target = fadingOut ? 0f : 1f;
            overlay.alpha = Mathf.MoveTowards(
                overlay.alpha, target, Time.deltaTime / fadeDuration);

            if (overlay.alpha == target)
            {
                if (fadingOut)
                    Finish();
                else
                    BeginCaption();
            }

            return;
        }

        if (visibleCharacters < characterCount)
        {
            if (Time.frameCount != readyFrame && ContinuePressed())
                visibleCharacters = characterCount;
            else
                visibleCharacters = Mathf.Min(
                    characterCount,
                    visibleCharacters + Time.deltaTime * charactersPerSecond);

            caption.maxVisibleCharacters = (int)visibleCharacters;

            if (visibleCharacters >= characterCount)
                WaitForInput();

            return;
        }

        if (waitingForChoice)
        {
            if (!dialogueBox.HasCutsceneChoices)
                Advance();
        }
        else if (Time.frameCount != readyFrame && ContinuePressed())
        {
            Advance();
        }
    }

    private bool ContinuePressed()
    {
        return interact.WasPressedThisFrame() || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
    }

    private void ShowFrame()
    {
        CutsceneFrame frame = frames[frameIndex];
        image.texture = frame.Image;
        image.enabled = frame.Image != null;

        if (frame.Image != null)
            imageFit.aspectRatio = (float)frame.Image.width / frame.Image.height;

        caption.text = frame.Text;
        caption.maxVisibleCharacters = 0;
        caption.ForceMeshUpdate();
        characterCount = caption.textInfo.characterCount;
        visibleCharacters = 0f;
        continueHint.SetActive(false);
    }

    private void BeginCaption()
    {
        readyFrame = Time.frameCount;
        waitingForChoice = false;

        if (characterCount == 0)
            WaitForInput();
    }

    private void WaitForInput()
    {
        readyFrame = Time.frameCount;
        waitingForChoice = dialogueBox.TryShowCutsceneChoices(this, frames[frameIndex].Choices);
        continueHint.SetActive(!waitingForChoice);
    }

    private void Advance()
    {
        if (frameIndex + 1 == frames.Length)
        {
            FadeOut();
            return;
        }

        frameIndex++;
        ShowFrame();
        BeginCaption();
    }

    internal void FadeOut(Action outcome = null)
    {
        afterFade = outcome;
        fadingOut = true;
        waitingForChoice = false;
        continueHint.SetActive(false);
    }

    private void Finish()
    {
        Action outcome = afterFade;
        Stop();
        outcome?.Invoke();
    }

    internal void Stop()
    {
        if (frameIndex < 0)
            return;

        frameIndex = -1;
        waitingForChoice = false;
        fadingOut = false;
        afterFade = null;
        overlay.gameObject.SetActive(false);

        if (dialogueBox != null)
            dialogueBox.EndCutscene(this);
    }

    private void OnDisable()
    {
        Stop();
    }
}