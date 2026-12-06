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
    [Tooltip("A and B options shown inside the dialogue box on the last line")]
    [SerializeField] private DialogueChoice[] _choices;

    [Header("Arrival")]
    [Tooltip("Hidden object that shows up during the talk")]
    [SerializeField] private GameObject _arrival;
    [Tooltip("Index of the line on which the arrival shows up")]
    [SerializeField, Min(0)] private int _arrivalLine;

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

        _dialogueBox.StartDialogue(_lines, _choices);
        StartCoroutine(GiveAfterTalk());
    }

    private IEnumerator GiveAfterTalk()
    {
        while (_dialogueBox.IsActive)
        {
            if (_arrival != null && !_arrival.activeSelf && _dialogueBox.IsShowing(_lines, _arrivalLine))
                _arrival.SetActive(true);
            yield return null;
        }

        if (_arrival != null)
            _arrival.SetActive(true);
        Give();
    }

    public void Give()
    {
        if (_isGiven) return;
        if (!_bag.TryAdd(_food)) return;

        _isGiven = true;
        SoundManager.PlayGift();
        Debug.Log("[SnackGift] " + name + " gave " + _food.FoodName);
    }
}
