using UnityEngine;
using UnityEngine.UI;

public class HungerHud : MonoBehaviour
{
    [Header("Bar")]
    [Tooltip("The bar picture that gets shorter when the hero is hungry")]
    [SerializeField] private Image _fill;
    [Tooltip("Width of the bar picture in pixels, so it shrinks one pixel at a time")]
    [SerializeField] private int _pixels = 76;

    [Header("Hungry warning")]
    [Tooltip("The onigiri icon that shakes when the hero is very hungry")]
    [SerializeField] private RectTransform _icon;
    [Tooltip("Below this part of the bar the warning starts, 0.25 is a quarter")]
    [SerializeField] private float _lowLevel = 0.25f;
    [Tooltip("How many times per second the bar blinks")]
    [SerializeField] private float _blinkSpeed = 4f;
    [Tooltip("How fast the icon shakes")]
    [SerializeField] private float _shakeSpeed = 25f;
    [Tooltip("How far the icon shakes, one art pixel on screen")]
    [SerializeField] private float _shakeSize = 5f / 3f;

    private HungerBar _hunger;
    private Vector2 _iconStart;
    private bool _isLow;

    private void Start()
    {
        _hunger = FindFirstObjectByType<HungerBar>();
        _iconStart = _icon.anchoredPosition;
    }

    private void Update()
    {
        var amount = _hunger.hunger / _hunger.maxHunger;
        _fill.fillAmount = Mathf.Ceil(amount * _pixels) / _pixels;

        if (amount < _lowLevel)
        {
            if (!_isLow) SoundManager.PlayHungry();
            _isLow = true;

            _fill.enabled = Mathf.Repeat(Time.time * _blinkSpeed, 1f) < 0.5f;
            var side = Mathf.Sin(Time.time * _shakeSpeed) > 0f ? 1f : -1f;
            _icon.anchoredPosition = _iconStart + new Vector2(side * _shakeSize, 0f);
            return;
        }

        _isLow = false;
        _fill.enabled = true;
        _icon.anchoredPosition = _iconStart;
    }
}
