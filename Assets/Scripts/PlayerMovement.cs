using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private InputAction upAction;
    private InputAction downAction;
    private InputAction leftAction;
    private InputAction rightAction;

    [HideInInspector] public Vector2 moveInput;

    private Rigidbody2D rb;
    private HungerBar hungerBar;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        hungerBar = GetComponent<HungerBar>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;

        upAction = InputSystem.actions.FindAction("MoveUp");
        downAction = InputSystem.actions.FindAction("MoveDown");
        leftAction = InputSystem.actions.FindAction("MoveLeft");
        rightAction = InputSystem.actions.FindAction("MoveRight");
    }

    void Update()
    {
        bool up = upAction.IsPressed();
        bool down = downAction.IsPressed();
        bool left = leftAction.IsPressed();
        bool right = rightAction.IsPressed();

        if ((up && down) || (left && right))
        {
            moveInput = Vector2.zero;
            Hungering();
            return;
        }

        moveInput = Vector2.zero;
        if (up) moveInput.y = 1;
        if (down) moveInput.y = -1;
        if (left) moveInput.x = -1;
        if (right) moveInput.x = 1;

        moveInput = moveInput.normalized;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * hungerBar.GetWalkSpeed();
    }

    void Hungering()
    {

    }
}
