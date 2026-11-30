using UnityEngine;
using UnityEngine.InputSystem;

// Visual input bridge. Damage and actual blocking belong to the combat system.
public class KnightVisualInput : MonoBehaviour
{
    public bool playerOne;
    public bool artworkFacesRight;

    [Header("Sound (optional)")]
    public AudioClip swingSound;
    [Range(0f, 1f)] public float swingVolume = 0.8f;

    private KnightAnimator knight;
    private SpriteRenderer sprite;
    private PlayerMovement movement;
    private KnightDirectionalVisual directional;
    private FighterCombatVfx combatVfx;
    private PlayerStamina stamina;
    public bool IsShielding
    {
        get
        {
            var keys = Keyboard.current;
            bool held = keys != null && (movement == null || movement.MovementEnabled) &&
                (playerOne ? keys.yKey : keys.periodKey).isPressed;
            // the shield only stays up while the player has stamina for it
            return held && (stamina == null || stamina.ShieldAvailable);
        }
    }

    // PlayerAttack calls this once per real swing (after the cooldown / enabled checks), so the sound fires then too.
    public void PlaySwing()
    {
        if (knight != null) knight.Swing();
        Sfx.Play(swingSound, swingVolume);
    }

    private void Awake()
    {
        knight = GetComponent<KnightAnimator>();
        sprite = GetComponent<SpriteRenderer>();
        movement = GetComponentInParent<PlayerMovement>();
        combatVfx = GetComponentInParent<FighterCombatVfx>();
        stamina = GetComponentInParent<PlayerStamina>();
        directional = GetComponent<KnightDirectionalVisual>();
    }

    private void OnDisable()
    {
        if (combatVfx != null) combatVfx.SetShield(false, Vector2.down);
        if (stamina != null) stamina.SetShielding(false);
    }

    private void Update()
    {
        var keys = Keyboard.current;
        if (keys == null) return;
        bool enabled = movement == null || movement.MovementEnabled;
        bool shield = enabled && IsShielding;
        if (stamina != null) stamina.SetShielding(shield);   // tells stamina to drain while the shield is up
        knight.SetShield(shield);
        if (combatVfx != null && movement != null) combatVfx.SetShield(shield, movement.FacingDirection);
        if (directional == null && movement != null && Mathf.Abs(movement.FacingDirection.x) > 0.1f)
            sprite.flipX = (movement.FacingDirection.x > 0f) != artworkFacesRight;
    }
}