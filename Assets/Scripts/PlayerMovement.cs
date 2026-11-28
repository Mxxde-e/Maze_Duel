using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] private InputActionReference moveAction;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Vector2 startingFacing = Vector2.down;

    // Other scripts (like attacks) read this to know where to aim.
    public Vector2 FacingDirection { get; private set; }
    public bool MovementEnabled { get; private set; } = true;

    // NEW: FighterLoadout reads and sets the speed (heavy is slower, etc.)
    public float MoveSpeed => moveSpeed;
    public void SetMoveSpeed(float speed) { moveSpeed = speed; }

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;  // collisions must not spin the player
        FacingDirection = startingFacing.normalized;
    }

    private void OnEnable() => moveAction.action.Enable();
    private void OnDisable() => moveAction.action.Disable();

    private void Update()
    {
        if (!MovementEnabled)
        {
            moveInput = Vector2.zero;
            return;
        }

        // ClampMagnitude caps the length at 1, so diagonals can't exceed normal speed
        moveInput = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);

        // Only update facing while actually moving, so it remembers the LAST direction
        if (moveInput.sqrMagnitude > 0.01f)
            FacingDirection = moveInput.normalized;
    }

    private void FixedUpdate()
    {

        rb.linearVelocity = moveInput * moveSpeed;
    }

    // The round manager calls this
    public void SetMovementEnabled(bool canMove)
    {
        MovementEnabled = canMove;
        if (!canMove)
        {
            moveInput = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
        }
    }
}