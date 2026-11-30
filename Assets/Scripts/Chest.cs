using System.Collections;
using UnityEngine;

public enum PowerupType { Heal, Shield, Speed }

/// <summary>
/// A treasure chest. The first player to walk into it opens it and instantly gets a random powerup:
///   Heal   - health back to full (with a green burst)
///   Shield - Health.Invulnerable for shieldSeconds (with a bubble around the player)
///   Speed  - player speed x speedMultiplier for speedSeconds (with a glowing aura at their feet)
/// The sprite arrays are filled in by  Tools > Pickups > Build Chest Prefab.
/// ChestSpawner places the chests; this script only handles one chest.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Collider2D))]
public class Chest : MonoBehaviour
{
    [Header("Sprites (filled in by the Build Chest Prefab menu)")]
    public Sprite[] closedFrames;
    public Sprite[] openFrames;
    public Sprite[] healIconFrames;
    public Sprite[] shieldIconFrames;
    public Sprite[] speedIconFrames;
    public Sprite[] healBurstFrames;
    public Sprite[] shieldBubbleFrames;
    public Sprite[] speedAuraFrames;

    [Header("Powerups this chest can give")]
    public PowerupType[] possiblePowerups = { PowerupType.Heal, PowerupType.Shield, PowerupType.Speed };
    public float shieldSeconds = 5f;
    public float speedMultiplier = 1.5f;   // 1.5 = 50% faster
    public float speedSeconds = 6f;

    [Header("Look")]
    public int sortingOrder = 5;                 // raise this if the chest hides behind the floor tiles
    public Vector2 bubbleOffset = Vector2.zero;  // nudge the bubble / burst if they don't line up with a fighter
    public float bubbleScale = 1f;

    [Header("Sound (optional)")]
    public AudioClip openSound;
    public AudioClip healSound;
    public AudioClip shieldSound;
    public AudioClip speedSound;
    [Range(0f, 1f)] public float volume = 0.8f;

    private const float OpenFrameTime = 0.1f;
    private const int GrantOnFrame = 2;   // the frame where the light pours out

    private SpriteRenderer sr;
    private bool opened;
    public bool IsOpened => opened;
    private bool despawning;
    public float VisualOpacity { get; private set; } = 1f;

    public void SetDespawnProgress(float progress)
    {
        despawning = true;
        GetComponent<Collider2D>().enabled = false;
        VisualOpacity = 1f - Mathf.Clamp01(progress);
        if (sr != null) sr.color = new Color(1f, 1f, 1f, VisualOpacity);
    }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
        if (closedFrames != null && closedFrames.Length > 0) sr.sprite = closedFrames[0];
    }

    private void Update()
    {
        if (opened || closedFrames == null || closedFrames.Length == 0) return;
        sr.sprite = closedFrames[Mathf.FloorToInt(Time.time * 3f) % closedFrames.Length];   // idle shimmer
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (opened || despawning) return;

        // Only players have Health, so fireballs and other triggers don't open it.
        Health player = other.GetComponentInParent<Health>();
        if (player == null || player.IsDefeated) return;

        opened = true;
        GetComponent<Collider2D>().enabled = false;
        StartCoroutine(OpenRoutine(player));
    }

    private IEnumerator OpenRoutine(Health player)
    {
        if (possiblePowerups == null || possiblePowerups.Length == 0) yield break;
        PowerupType type = possiblePowerups[Random.Range(0, possiblePowerups.Length)];

        Sfx.Play(openSound, volume);

        if (openFrames == null || openFrames.Length == 0)
        {
            Grant(type, player);
            yield break;
        }

        for (int i = 0; i < openFrames.Length; i++)
        {
            sr.sprite = openFrames[i];
            if (i == GrantOnFrame) Grant(type, player);
            yield return new WaitForSeconds(OpenFrameTime);
        }
        // The spawner removes the open chest shortly after its reward has been granted.
    }

    private void Grant(PowerupType type, Health player)
    {
        if (player == null) return;

        switch (type)
        {
            case PowerupType.Heal:
                player.HealToFull();
                SpawnBurst(healBurstFrames, player.transform);
                Sfx.Play(healSound, volume);
                break;
            case PowerupType.Shield:
                ShieldBuff.Apply(player, shieldSeconds, shieldBubbleFrames, bubbleOffset, bubbleScale);
                Sfx.Play(shieldSound, volume);
                break;
            case PowerupType.Speed:
                PlayerMovement movement = player.GetComponent<PlayerMovement>();
                if (movement != null)
                    SpeedBuff.Apply(movement, speedMultiplier, speedSeconds, speedAuraFrames, bubbleOffset, bubbleScale);
                Sfx.Play(speedSound, volume);
                break;
        }

        SpawnPopup(type == PowerupType.Heal ? healIconFrames
                 : type == PowerupType.Shield ? shieldIconFrames
                 : speedIconFrames);
    }

    // Plays once on the player, then removes itself.
    private void SpawnBurst(Sprite[] frames, Transform player)
    {
        if (frames == null || frames.Length == 0) return;

        var go = new GameObject("HealBurst");
        Transform visual = ShieldBuff.FindVisual(player);
        go.transform.position = (Vector2)visual.position + bubbleOffset;
        go.transform.localScale = Vector3.one * bubbleScale;
        go.transform.SetParent(player, true);   // follows the player while it plays

        var r = go.AddComponent<SpriteRenderer>();
        r.sortingOrder = 30;
        var a = go.AddComponent<SpriteFrameAnimator>();
        a.frames = frames;
        a.fps = 12f;
        a.loop = false;
        a.destroyWhenDone = true;
    }

    // The powerup's icon floats up from the chest and fades out.
    private void SpawnPopup(Sprite[] frames)
    {
        if (frames == null || frames.Length == 0) return;

        var go = new GameObject("PowerupPopup");
        go.transform.position = transform.position + new Vector3(0f, 0.9f, 0f);

        var r = go.AddComponent<SpriteRenderer>();
        r.sortingOrder = 31;
        var a = go.AddComponent<SpriteFrameAnimator>();
        a.frames = frames;
        a.fps = 6f;
        a.loop = true;
        a.lifetime = 1.4f;
        a.riseSpeed = 0.6f;
        a.fadeOut = true;
    }
}
