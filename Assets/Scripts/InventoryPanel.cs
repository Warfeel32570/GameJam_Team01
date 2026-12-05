using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryPanel : MonoBehaviour
{
    [Header("Slots")]
    [Tooltip("Backgrounds of the 6 slots, left to right")]
    [SerializeField] private Image[] _slots;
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

    [Header("Eating")]
    [Tooltip("Colour the slot flashes when its snack is eaten")]
    [SerializeField] private Color _flashColor = new Color(1f, 0.95f, 0.6f);
    [Tooltip("How long the flash lasts, in seconds")]
    [SerializeField] private float _flashTime = 0.15f;

    [Header("Bag full")]
    [Tooltip("The box that says the bag is full")]
    [SerializeField] private GameObject _fullMessage;
    [Tooltip("How long the message stays, in seconds")]
    [SerializeField] private float _messageTime = 1.5f;

    private RectTransform _rect;
    private Bag _bag;
    private bool _isOpen;
    private Color _slotColor;
    private Coroutine _messageRoutine;
    private DialogueBox dialogueBox;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        _bag = FindFirstObjectByType<Bag>();
        _slotColor = _slots[0].color;
    }

    private void OnEnable()
    {
        _bag.OnChanged += Redraw;
        _bag.OnEaten += FlashEatenSlot;
        _bag.OnFull += ShowFullMessage;
    }

    private void OnDisable()
    {
        _bag.OnChanged -= Redraw;
        _bag.OnEaten -= FlashEatenSlot;
        _bag.OnFull -= ShowFullMessage;
    }

    private void Start()
    {
        dialogueBox = FindFirstObjectByType<DialogueBox>();
        _fullMessage.SetActive(false);
        Redraw();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I) && (_isOpen || dialogueBox == null || !dialogueBox.IsActive))
            _isOpen = !_isOpen;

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

    private void FlashEatenSlot(Food food, int index)
    {
        StartCoroutine(FlashSlot(index));
    }

    private IEnumerator FlashSlot(int index)
    {
        _slots[index].color = _flashColor;
        yield return new WaitForSeconds(_flashTime);
        _slots[index].color = _slotColor;
    }

    private void ShowFullMessage()
    {
        if (_messageRoutine != null) StopCoroutine(_messageRoutine);
        _messageRoutine = StartCoroutine(ShowMessageForAWhile());
    }

    private IEnumerator ShowMessageForAWhile()
    {
        _fullMessage.SetActive(true);
        yield return new WaitForSeconds(_messageTime);
        _fullMessage.SetActive(false);
    }
}
