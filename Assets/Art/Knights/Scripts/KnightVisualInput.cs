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
    public bool IsShielding
    {
        get
        {
            var keys = Keyboard.current;
            return keys != null && (movement == null || movement.MovementEnabled) &&
                (playerOne ? keys.eKey : keys.periodKey).isPressed;
        }
    }

    public void PlaySwing() { if (knight != null) knight.Swing(); }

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
        bool shield = enabled && IsShielding;
        knight.SetShield(shield);
        if (movement != null && Mathf.Abs(movement.FacingDirection.x) > 0.1f)
            sprite.flipX = (movement.FacingDirection.x > 0f) != artworkFacesRight;
    }
}
