using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float regenPerSecond = 20f;
    [SerializeField] private float regenDelay = 1f;   // pause before regen after spending

    [Header("Costs")]
    [SerializeField] private float meleeCost = 25f;               // one sword swing
    [SerializeField] private float castCost = 30f;                // one fireball
    [SerializeField] private float shieldDrainPerSecond = 25f;    // while the shield is held
    [SerializeField] private float shieldMinToRaise = 15f;        // stamina needed to start shielding
    [SerializeField] private float exhaustedRecoverAt = 30f;      // after hitting 0, wait until this much is back

    [Header("Stamina bar (built automatically)")]
    [SerializeField] private bool showBar = true;
    [SerializeField] private Vector2 barSize = new Vector2(1.1f, 0.14f);   // world units
    [SerializeField] private Vector2 barOffset = new Vector2(0f, -0.9f);  // from the player's centre
    [SerializeField] private Color barColor = new Color(1f, 0.85f, 0.2f, 1f);
    [SerializeField] private Color exhaustedColor = new Color(0.9f, 0.25f, 0.2f, 1f);

    [Header("Runtime (watch this in Play mode)")]
    [SerializeField] private float current;

    public float Current => current;
    public float Max => maxStamina;
    public float MeleeCost => meleeCost;
    public float CastCost => castCost;
    public bool Exhausted { get; private set; }
    public event Action<float, float> Changed;        // (current, max), for a UI bar

    private float regenTimer;
    private bool shieldHeld;
    private Transform barRoot;
    private SpriteRenderer barBack;
    private SpriteRenderer barFill;

    private void Awake()
    {
        current = maxStamina;
        Exhausted = false;
        if (showBar) BuildBar();
    }

    private void Update()
    {
        if (shieldHeld)
        {
            // holding the shield drains stamina and pauses regeneration
            Set(current - shieldDrainPerSecond * Time.deltaTime);
            regenTimer = regenDelay;
            if (current <= 0f) Exhausted = true;
        }
        else if (regenTimer > 0f) regenTimer -= Time.deltaTime;
        else if (current < maxStamina) Set(current + regenPerSecond * Time.deltaTime);

        if (Exhausted && current >= exhaustedRecoverAt) Exhausted = false;
    }

    public bool CanSpend(float amount) => !Exhausted && current >= amount;

    // Returns true and spends the stamina, or returns false if there isn't enough.
    public bool TrySpend(float amount)
    {
        if (!CanSpend(amount)) return false;
        Set(current - amount);
        regenTimer = regenDelay;
        if (current <= 0.01f) Exhausted = true;
        return true;
    }

    // True while the shield is allowed to be up. KnightVisualInput asks this every frame.
    public bool ShieldAvailable => shieldHeld
        ? (!Exhausted && current > 0f)
        : (!Exhausted && current >= shieldMinToRaise);

    // KnightVisualInput tells us each frame whether the shield is up.
    public void SetShielding(bool value) => shieldHeld = value;

    private void Set(float value)
    {
        current = Mathf.Clamp(value, 0f, maxStamina);
        Changed?.Invoke(current, maxStamina);
    }

    // ---- small stamina bar under the player (created in code, so no scene or prefab edits) ----

    private void BuildBar()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        Sprite square = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);

        // reuse a fighter sprite's material so the bar draws the same way in the Editor and in a build
        SpriteRenderer reference = GetComponentInChildren<SpriteRenderer>(true);

        barRoot = new GameObject(name + "_StaminaBar").transform;
        barBack = MakeBarPart("Back", square, new Color(0f, 0f, 0f, 0.65f), 60, reference);
        barFill = MakeBarPart("Fill", square, barColor, 61, reference);
        barRoot.gameObject.SetActive(false);
    }

    private SpriteRenderer MakeBarPart(string partName, Sprite sprite, Color color, int order, SpriteRenderer reference)
    {
        GameObject go = new GameObject(partName);
        go.transform.SetParent(barRoot, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        if (reference != null)
        {
            sr.sharedMaterial = reference.sharedMaterial;
            sr.sortingLayerID = reference.sortingLayerID;
        }
        return sr;
    }

    private void LateUpdate()
    {
        if (barRoot == null) return;

        float fraction = maxStamina > 0f ? current / maxStamina : 0f;
        bool visible = Exhausted || fraction < 0.999f;   // hidden while full
        barRoot.gameObject.SetActive(visible);
        if (!visible) return;

        barRoot.position = transform.position + (Vector3)barOffset;
        barBack.transform.localPosition = new Vector3(-barSize.x * 0.5f, 0f, 0f);
        barBack.transform.localScale = new Vector3(barSize.x, barSize.y, 1f);
        barFill.transform.localPosition = barBack.transform.localPosition;
        barFill.transform.localScale = new Vector3(barSize.x * fraction, barSize.y, 1f);
        barFill.color = Exhausted ? exhaustedColor : barColor;
    }

    private void OnDestroy()
    {
        if (barRoot != null) Destroy(barRoot.gameObject);
    }
}