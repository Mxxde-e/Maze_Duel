using UnityEngine;
using UnityEngine.InputSystem;

// Visual input bridge. Damage and actual blocking belong to the combat system.
public class KnightVisualInput : MonoBehaviour
{
    public bool playerOne;
    public bool artworkFacesRight;
    private KnightAnimator knight;
    private SpriteRenderer sprite;
    private PlayerMovement movement;
    private float nextSwing;

    private void Awake()
    {
        knight = GetComponent<KnightAnimator>();
        sprite = GetComponent<SpriteRenderer>();
        movement = GetComponentInParent<PlayerMovement>();
    }

    private void Update()
    {
        var keys = Keyboard.current;
        if (keys == null) return;
        bool enabled = movement == null || movement.MovementEnabled;
        bool shield = enabled && (playerOne ? keys.eKey : keys.periodKey).isPressed;
        knight.SetShield(shield);
        if (enabled && !shield && Time.time >= nextSwing &&
            (playerOne ? keys.qKey : keys.commaKey).wasPressedThisFrame)
        {
            knight.Swing();
            nextSwing = Time.time + 0.5f;
        }
        if (movement != null && Mathf.Abs(movement.FacingDirection.x) > 0.1f)
            sprite.flipX = (movement.FacingDirection.x > 0f) != artworkFacesRight;
    }
}
