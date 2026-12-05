using UnityEngine;
using UnityEngine.InputSystem;

public class SandboxDialogueDemo : MonoBehaviour
{
    [SerializeField] private DialogueBox dialogueBox;
    [SerializeField] private DialogueLine[] lines;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            dialogueBox.StartDialogue(lines);
    }
}
