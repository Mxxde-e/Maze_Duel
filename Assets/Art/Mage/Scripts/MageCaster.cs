using UnityEngine;

/// <summary>
/// Lives on the mage's visual (same object as its Animator). Cast(direction) plays the cast animation;
/// an Animation Event on the release frame calls OnCastRelease(), which spawns the fireball exactly when
/// the staff thrusts forward. MageAttack (on the player root) calls Cast for you.
/// </summary>
[RequireComponent(typeof(Animator))]
public class MageCaster : MonoBehaviour
{
    public GameObject fireballPrefab;
    public Vector2 defaultAim = Vector2.right;

    [Header("Where the staff orb is at the release frame (relative to the feet)")]
    public float muzzleForward = 0.8f;
    public float muzzleHeight = 1.03f;
    [Tooltip("Compensates for visual positioning without shifting the projectile collision origin.")]
    public Vector2 visualOriginOffset;

    [Header("Timing")]
    public float cooldown = 0.8f;

    [Header("Sound (optional)")]
    public AudioClip castSound;
    [Range(0f, 1f)] public float castVolume = 0.8f;

    static readonly int CastHash = Animator.StringToHash("Cast");

    Animator animator;
    KnightDirectionalVisual directional;
    Vector2 aim;
    float nextCastTime;

    void Awake()
    {
        animator = GetComponent<Animator>();
        directional = GetComponent<KnightDirectionalVisual>();
        aim = defaultAim.normalized;
    }

    /// <summary>Cast in the last aim direction (or the default).</summary>
    public bool Cast() => Cast(aim);

    /// <summary>Cast toward a direction, e.g. PlayerMovement.FacingDirection. Returns false while on cooldown.</summary>
    public bool Cast(Vector2 direction)
    {
        if (Time.time < nextCastTime) return false;
        nextCastTime = Time.time + cooldown;

        if (direction.sqrMagnitude > 0.0001f) aim = direction.normalized;
        if (directional != null) directional.PlayCast(aim);
        else animator.SetTrigger(CastHash);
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

        Vector3 pos = transform.position + new Vector3(aim.x * muzzleForward + visualOriginOffset.x, muzzleHeight + aim.y * muzzleForward + visualOriginOffset.y, 0f);
        float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;   // the fireball sprite is drawn facing right
        GameObject go = Instantiate(fireballPrefab, pos, Quaternion.Euler(0f, 0f, angle));

        Sfx.Play(castSound, castVolume);

        // The shooter is whichever object holds the Health script, so a collider on the player root is ignored too.
        Health health = GetComponentInParent<Health>();
        Transform shooterRoot = health != null ? health.transform : transform;

        Fireball fireball = go.GetComponent<Fireball>();
        if (fireball != null) fireball.Launch(aim, shooterRoot);
    }
}
