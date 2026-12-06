using UnityEngine;

public class NpcTalk : MonoBehaviour
{
    [Header("Talk")]
    [Tooltip("What this character says when the hero presses E")]
    [SerializeField] private DialogueLine[] _lines;

    private Interactable _interactable;
    private DialogueBox _dialogueBox;

    public bool IsTalked { get; private set; }

    private void Awake()
    {
        _interactable = GetComponent<Interactable>();
    }

    private void Start()
    {
        _dialogueBox = FindFirstObjectByType<DialogueBox>();
    }

    private void OnEnable()
    {
        _interactable.OnInteracted += Talk;
    }

    private void OnDisable()
    {
        _interactable.OnInteracted -= Talk;
    }

    public void Talk()
    {
        _dialogueBox.StartDialogue(_lines);
        IsTalked = true;
    }
}
