using UnityEngine;
using UnityEngine.UI;

public class HungerHud : MonoBehaviour
{
    [Header("Bar")]
    [Tooltip("The bar picture that gets shorter when the hero is hungry")]
    [SerializeField] private Image _fill;
    [Tooltip("Width of the bar picture in pixels, so it shrinks one pixel at a time")]
    [SerializeField] private int _pixels = 76;

    private HungerBar _hunger;

    private void Start()
    {
        _hunger = FindFirstObjectByType<HungerBar>();
    }

    private void Update()
    {
        var amount = _hunger.hunger / _hunger.maxHunger;
        _fill.fillAmount = Mathf.Ceil(amount * _pixels) / _pixels;
    }
}
