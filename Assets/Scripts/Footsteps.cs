using UnityEngine;

public class Footsteps : MonoBehaviour
{
    [Header("Steps")]
    [Tooltip("Time between two steps, in seconds")]
    [SerializeField] private float _stepTime = 0.32f;
    [Tooltip("Slower than this counts as standing still")]
    [SerializeField] private float _minSpeed = 0.2f;

    private Rigidbody2D _body;
    private float _timer;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (_body.linearVelocity.magnitude < _minSpeed)
        {
            _timer = 0f;
            return;
        }

        _timer -= Time.deltaTime;
        if (_timer > 0f) return;

        SoundManager.PlayStep();
        _timer = _stepTime;
    }
}
