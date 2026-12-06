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

    [Header("Slide")]
    [Tooltip("Panel height above the bottom edge when open")]
    [SerializeField] private float _openY = 6f;
    [Tooltip("Panel height when hidden under the screen")]
    [SerializeField] private float _closedY = -60f;
    [Tooltip("How fast the panel slides, in pixels per second")]
    [SerializeField] private float _slideSpeed = 400f;

    [Header("Eating")]
    [Tooltip("Slot picture under the mouse and for a moment when its snack is eaten")]
    [SerializeField] private Sprite _highlight;
    [Tooltip("How long the flash lasts, in seconds")]
    [SerializeField] private float _flashTime = 0.20f;

    [Header("Messages")]
    [Tooltip("The box that says the bag is full or the hero is not hungry")]
    [SerializeField] private GameObject _fullMessage;
    [Tooltip("The text inside the message box")]
    [SerializeField] private TMP_Text _messageText;
    [Tooltip("How long the message stays, in seconds")]
    [SerializeField] private float _messageTime = 1.5f;

    private RectTransform _rect;
    private Bag _bag;
    private bool _isOpen;
    private Sprite _slotSprite;
    private int _flashIndex = -1;
    private Coroutine _messageRoutine;
    private DialogueBox dialogueBox;

    private void Awake()
    {
        _rect = GetComponent<RectTransform>();
        _bag = FindFirstObjectByType<Bag>();
        _slotSprite = _slots[0].sprite;
    }

    private void OnEnable()
    {
        _bag.OnChanged += Redraw;
        _bag.OnEaten += FlashEatenSlot;
        _bag.OnFull += ShowFullMessage;
        _bag.OnNotHungry += ShowNotHungry;
    }

    private void OnDisable()
    {
        _bag.OnChanged -= Redraw;
        _bag.OnEaten -= FlashEatenSlot;
        _bag.OnFull -= ShowFullMessage;
        _bag.OnNotHungry -= ShowNotHungry;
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
        {
            _isOpen = !_isOpen;

            if (_isOpen)
                SoundManager.PlayBagOpen();
            else
                SoundManager.PlayBagClose();
        }

        var targetY = _isOpen ? _openY : _closedY;
        var position = _rect.anchoredPosition;
        position.y = Mathf.MoveTowards(position.y, targetY, _slideSpeed * Time.deltaTime);
        _rect.anchoredPosition = position;

        UpdateHighlight();
    }

    
    //highlight when cursor is on slot
    private void UpdateHighlight()
    {
        for (var i = 0; i < _slots.Length; i++)
        {
            var hasSnack = i < _bag.Foods.Count;
            var isHovered = hasSnack && RectTransformUtility.RectangleContainsScreenPoint(_slots[i].rectTransform, Input.mousePosition);
            _slots[i].sprite = isHovered || i == _flashIndex ? _highlight : _slotSprite;
        }
    }

    private void Redraw()
    {
        for (var i = 0; i < _icons.Length; i++)
        {
            var hasSnack = i < _bag.Foods.Count;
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
        _flashIndex = index;
        yield return new WaitForSeconds(_flashTime);
        _flashIndex = -1;
    }

    private void ShowFullMessage()
    {
        ShowMessage("My bag is full");
    }

    private void ShowNotHungry()
    {
        ShowMessage("I'm not hungry");
    }

    private void ShowMessage(string text)
    {
        _messageText.text = text;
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
