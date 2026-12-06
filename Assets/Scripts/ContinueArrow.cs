using UnityEngine;

public class ContinueArrow : MonoBehaviour
{
    [Header("Flow")]
    [Tooltip("How far the arrow slides to the right before it starts again, in canvas pixels")]
    [SerializeField] private float _distance = 6f;
    [Tooltip("How fast the arrow slides, in canvas pixels per second")]
    [SerializeField] private float _speed = 10f;
    [Tooltip("Size of one art pixel on the canvas, so the arrow moves pixel by pixel")]
    [SerializeField] private float _pixel = 2f;

    private RectTransform _rect;
    private Vector2 _start;

    private void Awake()
    {
        _rect = (RectTransform)transform;
        _start = _rect.anchoredPosition;
    }

    private void OnEnable()
    {
        _rect.anchoredPosition = _start;
    }

    private void Update()
    {
        var offset = Mathf.Repeat(Time.unscaledTime * _speed, _distance);
        offset = Mathf.Floor(offset / _pixel) * _pixel;

        _rect.anchoredPosition = _start + Vector2.right * offset;
    }
}
