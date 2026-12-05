using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(HungerBar))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private DialogueBox dialogueBox;

    private InputAction moveAction;

    [HideInInspector] public Vector2 moveInput;

    private Rigidbody2D rb;
    private HungerBar hungerBar;

    private bool IsDialogueActive => dialogueBox != null && dialogueBox.IsActive;

    void Start()
    {
        if (dialogueBox == null)
            dialogueBox = FindFirstObjectByType<DialogueBox>();

        rb = GetComponent<Rigidbody2D>();
        hungerBar = GetComponent<HungerBar>();
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        moveAction = InputSystem.actions.FindAction("Move");
    }

    void Update()
    {
        moveInput = IsDialogueActive ? Vector2.zero : moveAction.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = IsDialogueActive ? Vector2.zero : moveInput.normalized * hungerBar.GetWalkSpeed();
    }
}
