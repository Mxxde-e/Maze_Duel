using UnityEngine;

/// <summary>
/// Put this on the mage (same object as the Animator). Call Cast() from your attack input.
/// The Cast animation has an Animation Event on its release frame that calls OnCastRelease(),
/// which spawns the fireball exactly when the staff thrusts forward.
/// </summary>
[RequireComponent(typeof(Animator))]
public class MageCaster : MonoBehaviour
{
    public GameObject fireballPrefab;
    public Vector2 defaultAim = Vector2.right;   // MageSetup sets Red to left

    [Header("Where the staff orb is at the release frame (relative to the feet)")]
    public float muzzleForward = 0.8f;
    public float muzzleHeight = 1.03f;

    [Header("Timing")]
    public float cooldown = 0.8f;

    static readonly int CastHash = Animator.StringToHash("Cast");

    Animator animator;
    Vector2 aim;
    float nextCastTime;

    void Awake()
    {
        animator = GetComponent<Animator>();
        aim = defaultAim.normalized;
    }

    /// <summary>Cast in the last aim direction (or the default).</summary>
    public bool Cast() => Cast(aim);

    /// <summary>Cast toward a direction, e.g. your movement or aim vector. Returns false while on cooldown.</summary>
    public bool Cast(Vector2 direction)
    {
        if (Time.time < nextCastTime) return false;
        nextCastTime = Time.time + cooldown;

        if (direction.sqrMagnitude > 0.0001f) aim = direction.normalized;
        animator.SetTrigger(CastHash);
        return true;
    }

    // Called by the Animation Event on the Cast clip's release frame. Don't call this yourself.
    public void OnCastRelease()
    {
        if (fireballPrefab == null)
        {
            Debug.LogWarning("MageCaster: no fireballPrefab assigned.", this);
            return;
        }

        Vector3 pos = transform.position + new Vector3(aim.x * muzzleForward, muzzleHeight + aim.y * muzzleForward, 0f);
        float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;   // sprite is drawn facing right
        GameObject go = Instantiate(fireballPrefab, pos, Quaternion.Euler(0f, 0f, angle));

        // The shooter is whichever object holds the health script (so a collider on the parent is ignored too).
        IDamageable health = GetComponentInParent<IDamageable>();
        Transform shooterRoot = health is Component c ? c.transform : transform;

        Fireball fireball = go.GetComponent<Fireball>();
        if (fireball != null) fireball.Launch(aim, shooterRoot);
    }
}
