using UnityEngine;

// Shared directional frame player for Knight, Heavy and Mage. Feet stay at the same pivot.
[RequireComponent(typeof(SpriteRenderer))]
public class KnightDirectionalVisual : MonoBehaviour
{
    [System.Serializable]
    public class DirectionFrames
    {
        public Sprite[] idle, walk, swing, shield;
    }
    [SerializeField] private DirectionFrames[] directions;
    private SpriteRenderer visual;
    private PlayerMovement movement;
    private Rigidbody2D body;
    private float clock, swingRemaining;
    private bool shielding;
    private int swingDirection;
    private MageCaster mageCaster;
    private bool castReleasePending;
    public string CurrentAction { get; private set; } = "idle";
    public int CurrentFrame { get; private set; }
    public int CurrentDirection { get; private set; }

    private void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        movement = GetComponentInParent<PlayerMovement>();
        body = movement != null ? movement.GetComponent<Rigidbody2D>() : null;
        mageCaster = GetComponent<MageCaster>();
    }
    private void OnDisable()
    {
        castReleasePending = false;
        swingRemaining = 0f;
        shielding = false;
        clock = 0f;
        CurrentAction = "idle";
    }
    public void PlayCast(Vector2 direction)
    {
        swingDirection = DirectionIndex(direction);
        swingRemaining = 0.6f;
        clock = 0f;
        shielding = false;
        castReleasePending = true;
        CurrentAction = "swing";
    }
    public void PlaySwing()
    {
        if (movement != null && !movement.MovementEnabled) return;
        swingDirection = Facing();
        swingRemaining = 0.5f;
        clock = 0f;
        CurrentAction = "swing";
    }
    public void SetShield(bool value)
    {
        shielding = value;
        if (value) swingRemaining = 0f;
    }
    private int Facing()
    {
        Vector2 facing = movement != null ? movement.FacingDirection : Vector2.down;
        return DirectionIndex(facing);
    }
    private static int DirectionIndex(Vector2 facing)
    {
        if (Mathf.Abs(facing.x) > Mathf.Abs(facing.y)) return facing.x < 0f ? 1 : 2;
        return facing.y > 0f ? 3 : 0;
    }
    private void LateUpdate()
    {
        if (Time.timeScale == 0f || directions == null || directions.Length != 4) return;
        bool enabled = movement == null || movement.MovementEnabled;
        if (!enabled) { shielding = false; swingRemaining = 0f; castReleasePending = false; }
        bool walking = enabled && body != null && body.linearVelocity.sqrMagnitude > 0.04f && !movement.IsBeingKnockedBack;
        string action = shielding ? "shield" : swingRemaining > 0f ? "swing" : walking ? "walk" : "idle";
        if (action != CurrentAction) { CurrentAction = action; clock = 0f; }
        CurrentDirection = action == "swing" ? swingDirection : Facing();
        var frames = directions[CurrentDirection];
        Sprite[] sprites = action == "walk" ? frames.walk : action == "swing" ? frames.swing : action == "shield" ? frames.shield : frames.idle;
        if (sprites == null || sprites.Length == 0) return;
        float fps = action == "walk" ? 10f : action == "swing" ? (mageCaster != null ? 10f : 14f) : action == "shield" ? 10f : 4f;
        int frame = Mathf.FloorToInt(clock * fps);
        CurrentFrame = action == "swing" || action == "shield" ? Mathf.Min(frame, sprites.Length - 1) : frame % sprites.Length;
        visual.flipX = false;
        visual.sprite = sprites[CurrentFrame];
        if (castReleasePending && action == "swing" && clock >= 0.3f)
        {
            castReleasePending = false;
            mageCaster.OnCastRelease();
        }
        clock += Time.deltaTime;
        swingRemaining = Mathf.Max(0f, swingRemaining - Time.deltaTime);
    }
}
