using UnityEngine;
using UnityEngine.InputSystem;

public class SandboxDialogueDemo : MonoBehaviour
{
    [SerializeField] private DialogueBox dialogueBox;
    [SerializeField] private DialogueLine[] lines;
    [SerializeField] private DialogueLine[] choiceLines;
    [SerializeField] private DialogueChoice[] twoOptions;
    [SerializeField] private DialogueChoice[] threeOptions;
    [SerializeField] private DialogueChoice[] fourOptions;
    [SerializeField] private DialogueChoice[] standaloneOptions;
    [SerializeField] private CutscenePlayer cutscene;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;
        if (keyboard.fKey.wasPressedThisFrame)
            dialogueBox.StartDialogue(lines);
        else if (keyboard.gKey.wasPressedThisFrame)
            dialogueBox.StartDialogue(choiceLines, twoOptions);
        else if (keyboard.hKey.wasPressedThisFrame)
            dialogueBox.StartDialogue(choiceLines, threeOptions);
        else if (keyboard.jKey.wasPressedThisFrame)
            dialogueBox.StartDialogue(choiceLines, fourOptions);
        else if (keyboard.kKey.wasPressedThisFrame)
            dialogueBox.StartStandaloneChoices(standaloneOptions);
        else if (keyboard.lKey.wasPressedThisFrame && cutscene != null)
            cutscene.Play();
    }
}
