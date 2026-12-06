using UnityEngine;

public class HeroLook : MonoBehaviour
{
    [Header("Frames")]
    [Tooltip("Walking down: idle frame, then step frame")]
    [SerializeField] private Sprite[] _front;
    [Tooltip("Walking up: idle frame, then step frame")]
    [SerializeField] private Sprite[] _back;
    [Tooltip("Walking sideways, drawn facing right: idle frame, then step frame")]
    [SerializeField] private Sprite[] _side;

    [Header("Walk")]
    [Tooltip("Time between two step frames, in seconds")]
    [SerializeField] private float _stepTime = 0.18f;

    private SpriteRenderer _renderer;
    private PlayerMovement _movement;
    private Sprite[] _frames;
    private float _timer;
    private int _frame;

    private void Awake()
    {
        _renderer = GetComponent<SpriteRenderer>();
        _movement = GetComponent<PlayerMovement>();
        _frames = _front;
    }

    public void LookUp()
    {
        _frames = _back;
        _renderer.flipX = false;
    }

    private void Update()
    {
        var input = _movement.moveInput;

        if (input == Vector2.zero)
        {
            _frame = 0;
            _timer = 0f;
            _renderer.sprite = _frames[0];
            return;
        }

        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
        {
            _frames = _side;
            _renderer.flipX = input.x < 0f;
        }
        else
        {
            _frames = input.y > 0f ? _back : _front;
            _renderer.flipX = false;
        }

        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            _frame = 1 - _frame;
            _timer = _stepTime;
        }

        _renderer.sprite = _frames[_frame];
    }
}
