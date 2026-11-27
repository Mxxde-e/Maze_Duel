using UnityEngine;

/// <summary>
/// The projectile. Flies in a straight line, explodes on the first solid thing it touches,
/// and calls Health.TakeDamage on any player it hits.
/// Needs on the same object: Rigidbody2D (Kinematic), a trigger Collider2D, and an Animator with a
/// Fly state and an "Explode" trigger. MageSetup builds all of that for you.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Fireball : MonoBehaviour
{
    public float speed = 8f;           // world units per second (players move at 5)
    public int damage = 15;            // players have 100 health, so 15 = 7 hits
    public float lifetime = 3f;        // explodes on its own after this long
    public float explodeTime = 0.45f;  // how long the explosion animation stays before the object is destroyed

    static readonly int ExplodeHash = Animator.StringToHash("Explode");

    Rigidbody2D rb;
    Collider2D col;
    Animator animator;
    bool exploded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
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

        rb.linearVelocity = direction.normalized * speed;
        Invoke(nameof(Explode), lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (exploded) return;

        Health target = other.GetComponentInParent<Health>();

        // Ignore trigger zones (pickups, sensors) unless they belong to a player.
        if (other.isTrigger && target == null) return;

        if (target != null) target.TakeDamage(damage);
        Explode();
    }

    void Explode()
    {
        if (exploded) return;
        exploded = true;
        CancelInvoke();

        rb.linearVelocity = Vector2.zero;
        col.enabled = false;
        if (animator != null) animator.SetTrigger(ExplodeHash);
        Destroy(gameObject, explodeTime);
    }
}
