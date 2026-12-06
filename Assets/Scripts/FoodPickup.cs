using UnityEngine;

public class FoodPickup : MonoBehaviour
{
    [Header("Food")]
    [Tooltip("Which food this is")]
    [SerializeField] private Food _food;
    [Tooltip("Shows the food lying in the world, gets the world sprite of the food")]
    [SerializeField] private SpriteRenderer _sprite;

    private Interactable _interactable;
    private Bag _bag;

    private void Awake()
    {
        _interactable = GetComponent<Interactable>();
        ShowFood();
    }

    private void OnValidate()
    {
        ShowFood();
    }

    private void ShowFood()
    {
        if (_food == null || _sprite == null || _food.WorldSprite == null) return;

        _sprite.sprite = _food.WorldSprite;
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
