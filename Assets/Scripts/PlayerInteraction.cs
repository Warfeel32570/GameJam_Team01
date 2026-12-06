using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private Interactable _current;
    private DialogueBox dialogueBox;

    private void Start()
    {
        dialogueBox = FindFirstObjectByType<DialogueBox>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || (dialogueBox != null && (dialogueBox.IsActive || dialogueBox.ClosedThisFrame)))
            return;

        if (_current == null) return;

        if (Input.GetKeyDown(KeyCode.E)) _current.Interact();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var interactable = other.GetComponent<Interactable>();
        if (interactable == null) return;

        if (_current != null) _current.ShowPrompt(false);
        _current = interactable;
        _current.ShowPrompt(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var interactable = other.GetComponent<Interactable>();
        if (_current == null || interactable != _current) return;

        _current.ShowPrompt(false);
        _current = null;
    }
}
