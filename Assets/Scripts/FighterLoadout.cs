using UnityEngine;

public enum FighterType { Knight = 0, Mage = 1, Heavy = 2 }   // same order as the dropdown options

/// <summary>
/// Remembers who picked what across scene reloads (Play Again), the same way the player names are remembered.
/// </summary>
public static class FighterSelection
{
    public static FighterType PlayerOne = FighterType.Knight;
    public static FighterType PlayerTwo = FighterType.Knight;

    public static FighterType FromIndex(int index) => (FighterType)Mathf.Clamp(index, 0, 2);

    public static void Reset()
    {
        PlayerOne = FighterType.Knight;
        PlayerTwo = FighterType.Knight;
    }
}

/// <summary>
/// Lives on each player ROOT. The player carries every fighter's visual as a child object;
/// Apply(type) shows only the chosen one, switches on the right attack script and sets that fighter's stats.
/// MazeRoundManager calls Apply when a dropdown changes and when the scene loads.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Health))]
public class FighterLoadout : MonoBehaviour
{
    [System.Serializable]
    public class Fighter
    {
        [Tooltip("The child object that holds this fighter's sprite (the prefab dragged under the player).")]
        public GameObject visual;

        [Header("Stats (0 = keep the player's own value)")]
        public float moveSpeed;
        public int maxHealth;
        public int meleeDamage;
        public float meleeCooldown;
        public float meleeRange;
        public float meleeRadius;
    }

    [SerializeField] private Fighter knight = new Fighter();   // all zeros: keeps the player's normal knight stats
    [SerializeField] private Fighter mage = new Fighter { moveSpeed = 4.5f, maxHealth = 80 };
    [SerializeField]
    private Fighter heavy = new Fighter
    {
        moveSpeed = 3.5f,
        maxHealth = 150,
        meleeDamage = 20,
        meleeCooldown = 1f,
        meleeRange = 1f,
        meleeRadius = 0.65f
    };

    public FighterType Current { get; private set; } = FighterType.Knight;

    private PlayerMovement movement;
    private Health health;
    private PlayerAttack melee;
    private MageAttack spells;

    // The player's own values, remembered so switching back to the knight restores them.
    private float baseSpeed;
    private int baseHealth;
    private int baseDamage;
    private float baseCooldown, baseRange, baseRadius;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<Health>();
        melee = GetComponent<PlayerAttack>();
        spells = GetComponent<MageAttack>();

        baseSpeed = movement.MoveSpeed;
        baseHealth = health.maxHealth;
        if (melee != null)
        {
            baseDamage = melee.Damage;
            baseCooldown = melee.Cooldown;
            baseRange = melee.AttackRange;
            baseRadius = melee.AttackRadius;
        }
    }

    public void Apply(FighterType type)
    {
        Current = type;
        Fighter chosen = type == FighterType.Mage ? mage : type == FighterType.Heavy ? heavy : knight;

        Show(knight, type == FighterType.Knight);
        Show(mage, type == FighterType.Mage);
        Show(heavy, type == FighterType.Heavy);

        // Knight and heavy swing in melee (PlayerAttack); the mage casts (MageAttack).
        bool isMage = type == FighterType.Mage;
        if (melee != null) melee.enabled = !isMage;
        if (spells != null) spells.enabled = isMage;

        movement.SetMoveSpeed(chosen.moveSpeed > 0f ? chosen.moveSpeed : baseSpeed);
        health.SetMaxHealth(chosen.maxHealth > 0 ? chosen.maxHealth : baseHealth);

        if (melee != null)
        {
            melee.SetStats(
                chosen.meleeDamage > 0 ? chosen.meleeDamage : baseDamage,
                chosen.meleeCooldown > 0f ? chosen.meleeCooldown : baseCooldown,
                chosen.meleeRange > 0f ? chosen.meleeRange : baseRange,
                chosen.meleeRadius > 0f ? chosen.meleeRadius : baseRadius);
            melee.RefreshVisuals();   // PlayerAttack must look at the visual that is now active
        }
    }

    private static void Show(Fighter fighter, bool visible)
    {
        if (fighter.visual != null) fighter.visual.SetActive(visible);
    }
}