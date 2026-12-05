using UnityEngine;

public class FoodPickup : MonoBehaviour
{
    [Header("Food")]
    [Tooltip("Which food this is")]
    [SerializeField] private Food _food;

    private Interactable _interactable;
    private Bag _bag;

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
        _interactable.OnInteracted += PickUp;
    }

    private void OnDisable()
    {
        _interactable.OnInteracted -= PickUp;
    }

    private void PickUp()
    {
        if (!_bag.TryAdd(_food))
        {
            Debug.Log("[FoodPickup] bag is full");
            return;
        }

        Destroy(gameObject);
    }
}
