using UnityEngine;

/// <summary>
/// Tiny frame-by-frame sprite player for effects (heal burst, shield bubble, powerup icon pop-up).
/// Set the public fields, and it cycles the SpriteRenderer through the frames by itself.
/// Used by Chest and ShieldBuff; you never add it by hand.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFrameAnimator : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 8f;
    public bool loop = true;
    public bool destroyWhenDone;   // for play-once effects
    public float lifetime;         // 0 = no time limit
    public float riseSpeed;        // units per second, for the floating icon
    public bool fadeOut;           // fade during the second half of the lifetime

    private SpriteRenderer sr;
    private float t;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (frames != null && frames.Length > 0) sr.sprite = frames[0];
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0) return;
        if (sr == null) sr = GetComponent<SpriteRenderer>();

        t += Time.deltaTime;
        int index = Mathf.FloorToInt(t * fps);
        if (loop)
        {
            index %= frames.Length;
        }
        else if (index >= frames.Length)
        {
            index = frames.Length - 1;
            if (destroyWhenDone) { Destroy(gameObject); return; }
        }
        sr.sprite = frames[index];

        if (riseSpeed != 0f) transform.position += Vector3.up * (riseSpeed * Time.deltaTime);

        if (lifetime > 0f)
        {
            if (fadeOut)
            {
                Color c = sr.color;
                c.a = 1f - Mathf.Clamp01((t / lifetime - 0.5f) * 2f);
                sr.color = c;
            }
            if (t >= lifetime) Destroy(gameObject);
        }
    }
}
