using System.Collections;
using UnityEngine;

public class NpcTalk : MonoBehaviour
{
    [Header("Talk")]
    [Tooltip("What this character says when the hero presses E")]
    [SerializeField] private DialogueLine[] _lines;
    [Tooltip("Said instead when the hero is naked; the hero gets dressed afterwards")]
    [SerializeField] private DialogueLine[] _nakedLines;

    [Header("Sound")]
    [SerializeField] private AudioClip _sound;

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
        SoundManager.PlaySound(_sound);

        GameManager game = GameManager.instance;
        if (game != null && game.isNaked && _nakedLines != null && _nakedLines.Length > 0)
        {
            _dialogueBox.StartDialogue(_nakedLines);
            if (_dialogueBox.IsShowing(_nakedLines, 0))
                StartCoroutine(DressAfterTalk(game));
        }
        else
        {
            _dialogueBox.StartDialogue(_lines);
        }

        IsTalked = true;
    }

    private IEnumerator DressAfterTalk(GameManager game)
    {
        while (_dialogueBox.IsActive) yield return null;
        game.isNaked = false;
    }
}
