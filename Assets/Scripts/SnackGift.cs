using UnityEngine;

public class SnackGift : MonoBehaviour
{
    [Header("Gift")]
    [Tooltip("The snack this character gives to the hero, only once")]
    [SerializeField] private Food _food;

    private Interactable _interactable;
    private Bag _bag;
    private bool _isGiven;

    private void Awake()
    {
        _interactable = GetComponent<Interactable>();
    }

    private void Start()
    {
        _bag = FindFirstObjectByType<Bag>();
    }

    private void OnEnable()
    {
        _interactable.OnInteracted += Give;
    }

    private void OnDisable()
    {
        _interactable.OnInteracted -= Give;
    }

    public void Give()
    {
        if (_isGiven) return;
        if (!_bag.TryAdd(_food)) return;

        _isGiven = true;
        Debug.Log("[SnackGift] " + name + " gave " + _food.FoodName);
    }
}
