using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    private PlayerMovement movement;

    void Start()
    {
        movement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        Vector2 input = movement.moveInput;

        if (input == Vector2.zero)
        {
            animator.SetBool("IsWalking", false);
            return;
        }

        animator.SetBool("IsWalking", true);

        if (input.x != 0)
        {
            animator.SetInteger("Direction", 2);
            spriteRenderer.flipX = input.x < 0;
        }
        else if (input.y > 0)
        {
            animator.SetInteger("Direction", 1);
        }
        else
        {
            animator.SetInteger("Direction", 0);
        }
    }
}
