using UnityEngine;

/// <summary>
/// The projectile. Flies in a straight line, explodes on the first solid thing it touches,
/// and calls Health.TakeDamage on any player it hits, unless that player is shielding
/// (same rule as the sword in PlayerAttack).
/// Needs on the same object: Rigidbody2D (Kinematic), a trigger Collider2D, and an Animator with a
/// Fly state and an "Explode" trigger. MageSetup builds all of that.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Fireball : MonoBehaviour
{
    public float speed = 8f;           // world units per second (players move at 5)
    public int damage = 15;            // players have 100 health, so 15 = 7 hits
    public float lifetime = 3f;        // explodes on its own after this long
    public float explodeTime = 0.45f;  // how long the explosion animation stays before the object is destroyed

    [Header("Sound (optional)")]
    public AudioClip hitSound;
    [Range(0f, 1f)] public float hitVolume = 0.8f;

    static readonly int ExplodeHash = Animator.StringToHash("Explode");

    Rigidbody2D rb;
    Collider2D col;
    Animator animator;
    bool exploded;
    Vector2 travelDirection;
    MazeRoundManager round;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        round = UnityEngine.Object.FindAnyObjectByType<MazeRoundManager>();
    }

    /// <param name="direction">Which way to fly.</param>
    /// <param name="shooterRoot">The shooter's root object. Its colliders are ignored so you can't hit yourself.</param>
    public void Launch(Vector2 direction, Transform shooterRoot)
    {
        if (shooterRoot != null)
        {
            foreach (Collider2D c in shooterRoot.GetComponentsInChildren<Collider2D>())
                Physics2D.IgnoreCollision(col, c);
        }

        travelDirection = direction.normalized;
        rb.linearVelocity = travelDirection * speed;
        Invoke(nameof(Explode), lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (exploded) return;
        if (round != null && !round.IsMatchRunning) { Explode(); return; }

        Health target = other.GetComponentInParent<Health>();

        // Ignore trigger zones (pickups, sensors) unless they belong to a player.
        if (other.isTrigger && target == null) return;

        if (target != null)
        {
            // A raised shield blocks the fireball, the same way it blocks the sword.
            KnightVisualInput shield = target.GetComponentInChildren<KnightVisualInput>();
            bool blocked = shield != null && shield.IsShielding;
            if (blocked)
                target.GetComponent<FighterCombatVfx>()?.PlayBlock(travelDirection);
            if (!blocked)
            {
                int previousHealth = target.CurrentHealth;
                target.TakeDamage(damage);
                if (target.CurrentHealth < previousHealth)
                    AttackImpactFeedback.Play((Vector2)target.transform.position - travelDirection * .18f, travelDirection, true);
                if (!target.IsDefeated) target.GetComponent<PlayerMovement>()?.ApplyKnockback(travelDirection, 4f, 0.16f);
            }
        }

        Explode();
    }

    void Explode()
    {
        if (exploded) return;
        exploded = true;
        CancelInvoke();

        rb.linearVelocity = Vector2.zero;
        col.enabled = false;
        Sfx.Play(hitSound, hitVolume);
        if (animator != null) animator.SetTrigger(ExplodeHash);
        Destroy(gameObject, explodeTime);
    }
}
