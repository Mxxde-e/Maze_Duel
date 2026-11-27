using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The mage's version of PlayerAttack. Put it on the player ROOT (next to PlayerMovement and Health).
/// On the first press of the attack action it asks the MageCaster (on the mage visual child) to cast
/// in the player's facing direction.
/// MazeRoundManager turns it on and off through SetAttackEnabled, the same as PlayerAttack.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
public class MageAttack : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] private InputActionReference attackAction;   // same action this player's sword uses

    private PlayerMovement movement;
    private MageCaster caster;
    private bool attackEnabled = true;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        caster = GetComponentInChildren<MageCaster>();
    }

    private void OnEnable()
    {
        if (attackAction != null) attackAction.action.Enable();
    }

    private void OnDisable()
    {
        if (attackAction != null) attackAction.action.Disable();
    }

    private void Update()
    {
        if (!attackEnabled || caster == null || attackAction == null) return;

        if (attackAction.action.WasPressedThisFrame())
            caster.Cast(movement.FacingDirection);
    }

    // The round manager calls this (pause, round over, before the match starts).
    public void SetAttackEnabled(bool value)
    {
        attackEnabled = value;
    }
}
