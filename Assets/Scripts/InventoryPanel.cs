using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryPanel : MonoBehaviour
{
    [Header("Slots")]
    [Tooltip("Snack icons of the 6 slots, left to right")]
    [SerializeField] private Image[] _icons;
    [Tooltip("Snack names of the 6 slots, left to right")]
    [SerializeField] private TMP_Text[] _names;

    [Header("Slide")]
    [Tooltip("Panel height above the bottom edge when open")]
    [SerializeField] private float _openY = 6f;
    [Tooltip("Panel height when hidden under the screen")]
    [SerializeField] private float _closedY = -60f;
    [Tooltip("How fast the panel slides, in pixels per second")]
    [SerializeField] private float _slideSpeed = 400f;

    private RectTransform _rect;
    private Bag _bag;
    private bool _isOpen;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        _bag = FindFirstObjectByType<Bag>();
    }

    private void OnEnable()
    {
        _bag.OnChanged += Redraw;
    }

    private void OnDisable()
    {
        _bag.OnChanged -= Redraw;
    }

    private void Start()
    {
        Redraw();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I)) _isOpen = !_isOpen;

        var targetY = _isOpen ? _openY : _closedY;
        var position = _rect.anchoredPosition;
        position.y = Mathf.MoveTowards(position.y, targetY, _slideSpeed * Time.deltaTime);
        _rect.anchoredPosition = position;
    }

    private void Redraw()
    {
        for (var i = 0; i < _icons.Length; i++)
        {
            var hasSnack = i < _bag.Foods.Count;

            _names[i].text = hasSnack ? _bag.Foods[i].FoodName : "";
            _icons[i].enabled = hasSnack && _bag.Foods[i].Icon != null;
            if (hasSnack) _icons[i].sprite = _bag.Foods[i].Icon;
        }
    }
}
