using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(HungerBar))]
public class PlayerMovement : MonoBehaviour
{
    private InputAction moveAction;

    [HideInInspector] public Vector2 moveInput;

    private Rigidbody2D rb;
    private HungerBar hungerBar;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        hungerBar = GetComponent<HungerBar>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        moveAction = InputSystem.actions.FindAction("Move");
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * hungerBar.GetWalkSpeed();
    }
}
