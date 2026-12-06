using System.Collections;
using UnityEngine;

public class SnackGift : MonoBehaviour
{
    [Header("Gift")]
    [Tooltip("The snack this character gives to the hero, only once")]
    [SerializeField] private Food _food;

    [Header("Talk")]
    [Tooltip("What the character says before the snack is given")]
    [SerializeField] private DialogueLine[] _lines;
    [Tooltip("A and B buttons shown after the talk, before the snack is given")]
    [SerializeField] private DialogueChoice[] _choices;

    private Interactable _interactable;
    private Bag _bag;
    private DialogueBox _dialogueBox;
    private bool _isGiven;

    private void Awake()
    {
        _interactable = GetComponent<Interactable>();
    }

    private void Start()
    {
        _bag = FindFirstObjectByType<Bag>();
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

    private void Talk()
    {
        if (_dialogueBox == null || _lines.Length == 0)
        {
            Give();
            return;
        }

        _dialogueBox.StartDialogue(_lines);
        StartCoroutine(GiveAfterTalk());
    }

    private IEnumerator GiveAfterTalk()
    {
        while (_dialogueBox.IsActive) yield return null;

        if (_choices.Length > 0)
        {
            yield return null;
            _dialogueBox.StartStandaloneChoices(_choices);
            while (_dialogueBox.IsActive) yield return null;
        }

        Give();
    }

    public void Give()
    {
        if (_isGiven) return;
        if (!_bag.TryAdd(_food)) return;

        _isGiven = true;
        Debug.Log("[SnackGift] " + name + " gave " + _food.FoodName);
    }
}
