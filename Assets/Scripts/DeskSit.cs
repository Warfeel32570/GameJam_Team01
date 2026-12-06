using UnityEngine;

public class DeskSit : MonoBehaviour
{
    [Header("Seat")]
    [Tooltip("Where the hero stands when sitting, from the desk position")]
    [SerializeField] private Vector2 _seatOffset = new Vector2(0f, -0.35f);

    private Interactable _interactable;

    public bool IsSitting { get; private set; }

    private void Awake()
    {
        _interactable = GetComponent<Interactable>();
    }

    private void OnEnable()
    {
        _interactable.OnInteracted += Sit;
    }

    private void OnDisable()
    {
        _interactable.OnInteracted -= Sit;
    }

    public void Sit()
    {
        if (IsSitting) return;

        var player = GameObject.FindWithTag("Player");
        var movement = player.GetComponent<PlayerMovement>();
        var body = player.GetComponent<Rigidbody2D>();
        var seat = (Vector2)transform.position + _seatOffset;

        movement.moveInput = Vector2.zero;
        movement.enabled = false;
        body.linearVelocity = Vector2.zero;
        body.position = seat;
        player.transform.position = seat;
        player.GetComponent<HeroLook>().LookUp();

        foreach (var box in GetComponents<BoxCollider2D>())
            if (box.isTrigger) box.enabled = false;

        _interactable.ShowPrompt(false);
        IsSitting = true;
        SoundManager.PlayYawn();
    }
}
