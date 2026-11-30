using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Health))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] private string attackBinding = "<Keyboard>/t";

    [Header("Attack")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float cooldown = 0.5f;
    [SerializeField] private float attackRange = 0.8f;   // how far in front of the player the swing is centred
    [SerializeField] private float attackRadius = 0.5f;  // size of the swing area
    [SerializeField] private float hitboxBonus = 0.15f;  // extra size added to every swing area

    public bool AttackEnabled { get; private set; } = true;

    // NEW: FighterLoadout reads these as the player's own (knight) values
    public int Damage => damage;
    public float Cooldown => cooldown;
    public float AttackRange => attackRange;
    public float AttackRadius => attackRadius;

    private InputAction attackAction;
    private PlayerMovement movement;
    private Health health;
    private KnightVisualInput visuals;
    private FighterCombatVfx combatVfx;
    private PlayerStamina stamina;
    private float nextAttackTime;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<Health>();
        combatVfx = GetComponent<FighterCombatVfx>();
        stamina = GetComponent<PlayerStamina>();
        visuals = GetComponentInChildren<KnightVisualInput>();
        attackAction = new InputAction("Attack", InputActionType.Button, attackBinding);
    }

    private void OnEnable() => attackAction.Enable();
    private void OnDisable() => attackAction.Disable();

    private void Update()
    {
        if (attackAction.WasPressedThisFrame())
            TryAttack();
    }

    private void TryAttack()
    {
        if (!AttackEnabled || health.IsDefeated || Time.time < nextAttackTime || (visuals != null && visuals.IsShielding)) return;
        if (stamina != null && !stamina.TrySpend(stamina.MeleeCost)) return;   // not enough stamina: no swing
        nextAttackTime = Time.time + cooldown;
        if (visuals != null) visuals.PlaySwing();
        if (combatVfx != null) combatVfx.PlaySwing(movement.FacingDirection, attackRange + attackRadius + hitboxBonus);

        Vector2 origin = transform.position;
        Vector2 center = origin + movement.FacingDirection * attackRange;
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, attackRadius + hitboxBonus);

        HashSet<Health> alreadyHit = new HashSet<Health>();
        foreach (Collider2D hit in hits)
        {
            Health target = hit.GetComponentInParent<Health>();
            if (target == null || target == health || target.IsDefeated) continue;  // only damage the opponent
            if (!alreadyHit.Add(target)) continue;                                   // one swing hits once
            if (WallBetween(origin, target.transform.position)) continue;            // no hitting through walls
            var targetVisuals = target.GetComponentInChildren<KnightVisualInput>();
            if (targetVisuals != null && targetVisuals.IsShielding)
            {
                target.GetComponent<FighterCombatVfx>()?.PlayBlock((Vector2)target.transform.position - origin);
                continue;
            }

            int previousHealth = target.CurrentHealth;
            target.TakeDamage(damage);
            if (target.CurrentHealth < previousHealth)
            {
                Vector2 direction = ((Vector2)target.transform.position - origin).normalized;
                AttackImpactFeedback.Play((Vector2)target.transform.position - direction * .18f, direction);
            }
            if (!target.IsDefeated)
                target.GetComponent<PlayerMovement>()?.ApplyKnockback((Vector2)target.transform.position - origin);
            Debug.Log($"{name} hit {target.name}: {target.CurrentHealth}/{target.MaxHealth}");
        }
    }

    // True if anything solid that isn't a player lies on the line between the two points
    private bool WallBetween(Vector2 from, Vector2 to)
    {
        RaycastHit2D[] hits = Physics2D.LinecastAll(from, to);
        foreach (RaycastHit2D h in hits)
        {
            if (h.collider.isTrigger) continue;
            if (h.collider.GetComponentInParent<Health>() != null) continue;  // a player, not a wall
            return true;
        }
        return false;
    }

    // The round manager calls this
    public void SetAttackEnabled(bool canAttack)
    {
        AttackEnabled = canAttack;
    }

    // NEW: FighterLoadout calls this to give the knight / heavy their own numbers
    public void SetStats(int newDamage, float newCooldown, float newRange, float newRadius)
    {
        damage = newDamage;
        cooldown = newCooldown;
        attackRange = newRange;
        attackRadius = newRadius;
    }

    // NEW: FighterLoadout calls this after switching which visual is active, so the swing animation / shield check
    // use the visual that is actually showing
    public void RefreshVisuals()
    {
        visuals = GetComponentInChildren<KnightVisualInput>();
    }

    // Shows the swing area when the player is selected in the Scene view
    private void OnDrawGizmosSelected()
    {
        PlayerMovement m = GetComponent<PlayerMovement>();
        Vector2 dir = (Application.isPlaying && m != null) ? m.FacingDirection : Vector2.down;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere((Vector2)transform.position + dir * attackRange, attackRadius + hitboxBonus);
    }
}