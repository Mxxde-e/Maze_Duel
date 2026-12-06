using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The projectile. Briefly steers toward a nearby opponent, explodes on the first solid thing it touches,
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

    [Header("Aim assist")]
    [SerializeField, Min(0f)] float assistRange = 7f;
    [SerializeField, Range(0f, 90f)] float assistHalfAngle = 60f;
    [SerializeField, Min(0f)] float assistDuration = 0.75f;
    [SerializeField, Min(0f)] float turnDegreesPerSecond = 200f;

    [SerializeField, Min(0f)] float maxLeadSeconds = 0.29f;
    [SerializeField, Min(0f)] float stopSteeringDistance = 1.65f;

    Health opponent;
    Rigidbody2D opponentBody;
    Transform owner;
    float assistRemaining;
    readonly List<RaycastHit2D> sightHits = new List<RaycastHit2D>(8);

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

        owner = shooterRoot;
        if (owner != null)
        {
            foreach (var player in FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None))
            {
                if (player.transform == owner) continue;
                opponent = player.GetComponent<Health>();
                opponentBody = player.GetComponent<Rigidbody2D>();
                break;
            }
        }
        assistRemaining = assistDuration;
        travelDirection = direction.normalized;
        rb.linearVelocity = travelDirection * speed;
        Invoke(nameof(Explode), lifetime);
    }

    void FixedUpdate()
    {
        if (exploded || assistRemaining <= 0f || opponent == null || opponent.IsDefeated) return;

        float step = Mathf.Min(Time.fixedDeltaTime, assistRemaining);
        assistRemaining -= step;
        Vector2 offset = (Vector2)opponent.transform.position - rb.position;
        if (offset.sqrMagnitude <= stopSteeringDistance * stopSteeringDistance)
        {
            // Commit to the final approach so a well-timed dodge can clear the shot.
            assistRemaining = 0f;
            return;
        }
        if (offset.sqrMagnitude > assistRange * assistRange) return;

        float angle = Vector2.SignedAngle(travelDirection, offset);
        if (Mathf.Abs(angle) > assistHalfAngle) return;

        // Ignore pickup triggers and the two players when checking for solid cover.
        var filter = new ContactFilter2D { useTriggers = false };
        Physics2D.Linecast(rb.position, opponent.transform.position, filter, sightHits);
        foreach (var hit in sightHits)
        {
            if (!hit.transform.IsChildOf(owner) && !hit.transform.IsChildOf(opponent.transform)) return;
        }

        // Lead a moving fighter by a bounded fraction of a second.
        if (opponentBody != null && speed > 0f)
        {
            float leadTime = Mathf.Min(maxLeadSeconds, offset.magnitude / speed);
            Vector2 predictedOffset = offset + opponentBody.linearVelocity * leadTime;
            angle = Vector2.SignedAngle(travelDirection, predictedOffset);
        }

        float maxTurn = turnDegreesPerSecond * step;
        float heading = Mathf.Atan2(travelDirection.y, travelDirection.x) * Mathf.Rad2Deg;
        heading += Mathf.Clamp(angle, -maxTurn, maxTurn);
        travelDirection = new Vector2(Mathf.Cos(heading * Mathf.Deg2Rad), Mathf.Sin(heading * Mathf.Deg2Rad));
        rb.SetRotation(heading);
        rb.linearVelocity = travelDirection * speed;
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
