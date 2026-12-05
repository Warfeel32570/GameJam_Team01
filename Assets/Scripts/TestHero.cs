using UnityEngine;

public class TestHero : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Walking speed in the sandbox until the real player movement is merged")]
    [SerializeField] private float _speed = 4f;

    private Rigidbody2D _body;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        var direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        _body.linearVelocity = direction.normalized * _speed;
    }
}
