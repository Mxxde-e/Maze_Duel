using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The mage's version of PlayerAttack. Lives on the player ROOT (next to PlayerMovement and Health).
/// Uses the same per-player key setup as PlayerAttack: a string binding such as "<Keyboard>/t".
/// On a press it asks the MageCaster (on the mage visual child) to cast toward PlayerMovement.FacingDirection.
/// The cooldown lives on MageCaster. MazeRoundManager switches it on and off through SetAttackEnabled.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Health))]
public class MageAttack : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] private string attackBinding = "<Keyboard>/t";   // copy this player's value from their PlayerAttack

    public bool AttackEnabled { get; private set; } = true;

    private InputAction attackAction;
    private PlayerMovement movement;
    private Health health;
    private MageCaster caster;
    private PlayerStamina stamina;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<Health>();
        stamina = GetComponent<PlayerStamina>();
        caster = GetComponentInChildren<MageCaster>(true);
        attackAction = new InputAction("Attack", InputActionType.Button, attackBinding);
    }

    private void OnEnable() => attackAction.Enable();
    private void OnDisable() => attackAction.Disable();

    private void Update()
    {
        if (attackAction.WasPressedThisFrame()) TryAttack();
    }

    public bool TryAttack()
    {
        if (!AttackEnabled || health.IsDefeated || caster == null) return false;
        if (stamina != null && !stamina.CanSpend(stamina.CastCost)) return false;   // not enough stamina
        if (!caster.Cast(movement.FacingDirection)) return false;                    // still on cooldown: no stamina spent
        if (stamina != null) stamina.TrySpend(stamina.CastCost);
        return true;
    }

    private void OnDestroy() => attackAction?.Dispose();

    // The round manager calls this
    public void SetAttackEnabled(bool canAttack)
    {
        AttackEnabled = canAttack;
    }
}