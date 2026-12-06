using UnityEngine;

public class SpriteLoop : MonoBehaviour
{
    [Header("Loop")]
    [Tooltip("Frames shown one after another")]
    [SerializeField] private Sprite[] _frames;
    [Tooltip("How long one frame stays, in seconds")]
    [SerializeField] private float _frameTime = 0.4f;

    private SpriteRenderer _renderer;
    private float _timer;
    private int _frame;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _timer = Random.Range(0f, _frameTime);
    }

    private void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        _frame = (_frame + 1) % _frames.Length;
        _renderer.sprite = _frames[_frame];
        _timer = _frameTime;
    }
}
