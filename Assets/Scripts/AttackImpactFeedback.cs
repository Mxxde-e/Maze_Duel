using UnityEngine;

/// <summary>Shared, pooled pixel sparks and a small camera kick for confirmed attack damage.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class AttackImpactFeedback : MonoBehaviour
{
    [SerializeField] private Shader sparkShader;
    [Header("Hit sparks")]
    [SerializeField, Range(4, 12)] private int sparksPerHit = 8;
    [SerializeField, Range(.1f, .6f)] private float sparkLifetime = .28f;
    [SerializeField] private Color swordColor = new Color(1f, .76f, .3f);
    [SerializeField] private Color fireballColor = new Color(1f, .39f, .12f);
    [Header("Camera shake")]
    [SerializeField, Range(0f, .15f)] private float shakeDistance = .055f;
    [SerializeField, Range(.05f, .3f)] private float shakeDuration = .13f;

    private const int PoolSize = 48;
    private sealed class Spark
    {
        public SpriteRenderer renderer;
        public Vector3 position;
        public Vector2 velocity;
        public Color color;
        public float age, size;
    }
    private Spark[] sparks;
    private int nextSpark;
    private Transform sparkRoot;
    private Texture2D pixelTexture;
    private Sprite pixelSprite;
    private Material sparkMaterial;
    private Vector3 cameraOffset;
    private float shakeRemaining, shakeStrength;

    public static void Play(Vector2 contact, Vector2 direction, bool fireball = false)
    {
        if (!Application.isPlaying || Time.timeScale <= 0f) return;
        Camera camera = Camera.main;
        if (camera == null) return;
        var feedback = camera.GetComponent<AttackImpactFeedback>();
        if (feedback == null) feedback = camera.gameObject.AddComponent<AttackImpactFeedback>();
        if (feedback.isActiveAndEnabled) feedback.Burst(contact, direction, fireball);
    }

    private void Awake()
    {
        // These squares are geometry, with no external art or package dependency.
        pixelTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        pixelTexture.name = "Impact pixel (runtime)";
        pixelTexture.filterMode = FilterMode.Point;
        pixelTexture.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
        pixelTexture.Apply();
        pixelSprite = Sprite.Create(pixelTexture, new Rect(0, 0, 2, 2), new Vector2(.5f, .5f), 2f);
        var shader = sparkShader != null ? sparkShader : Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        sparkMaterial = new Material(shader);
        sparkRoot = new GameObject("Attack hit sparks (pooled)").transform;
        sparkRoot.gameObject.layer = gameObject.layer;
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(sparkRoot.gameObject, gameObject.scene);
        sparks = new Spark[PoolSize];
        for (int i = 0; i < sparks.Length; i++)
        {
            var go = new GameObject("Spark");
            go.transform.SetParent(sparkRoot, false);
            go.layer = gameObject.layer;
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = pixelSprite;
            renderer.sharedMaterial = sparkMaterial;
            renderer.sortingOrder = 30;
            renderer.enabled = false;
            sparks[i] = new Spark { renderer = renderer };
        }
    }

    private void Burst(Vector2 contact, Vector2 direction, bool fireball)
    {
        float heading = Mathf.Atan2(direction.y, direction.x);
        Color accent = fireball ? fireballColor : swordColor;
        for (int i = 0; i < sparksPerHit; i++)
        {
            Spark spark = sparks[nextSpark++ % sparks.Length];
            float angle = heading + i * Mathf.PI * 2f / sparksPerHit;
            spark.age = 0f;
            spark.position = new Vector3(contact.x, contact.y, 0f);
            spark.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (1.4f + (i % 3) * .45f);
            spark.color = i % 3 == 0 ? new Color(1f, .92f, .67f) : accent;
            spark.size = i % 2 == 0 ? .105f : .075f;
            spark.renderer.transform.SetPositionAndRotation(spark.position, Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg));
            spark.renderer.transform.localScale = new Vector3(spark.size * 1.8f, spark.size, 1f);
            spark.renderer.color = spark.color;
            spark.renderer.enabled = true;
        }
        shakeRemaining = shakeDuration;
        shakeStrength = shakeDistance;
    }

    private void Update()
    {
        RemoveCameraOffset();
        float dt = Time.deltaTime;
        if (Time.timeScale <= 0f || dt <= 0f) return;
        foreach (Spark spark in sparks)
        {
            if (!spark.renderer.enabled) continue;
            spark.age += dt;
            float progress = spark.age / sparkLifetime;
            if (progress >= 1f) { spark.renderer.enabled = false; continue; }
            spark.position += (Vector3)spark.velocity * dt;
            spark.velocity *= Mathf.Exp(-6f * dt);
            spark.renderer.transform.position = spark.position;
            float size = spark.size * (1f - progress);
            spark.renderer.transform.localScale = new Vector3(size * 1.8f, size, 1f);
            Color color = spark.color;
            color.a = 1f - progress;
            spark.renderer.color = color;
        }
        shakeRemaining = Mathf.Max(0f, shakeRemaining - dt);
    }

    private void LateUpdate()
    {
        if (Time.timeScale <= 0f || shakeRemaining <= 0f) return;
        float strength = shakeStrength * shakeRemaining / shakeDuration;
        cameraOffset = new Vector3(Mathf.Sin(Time.time * 173f), Mathf.Cos(Time.time * 139f), 0f) * strength;
        transform.localPosition += cameraOffset;
    }

    private void RemoveCameraOffset()
    {
        transform.localPosition -= cameraOffset;
        cameraOffset = Vector3.zero;
    }

    private void OnDisable()
    {
        RemoveCameraOffset();
        shakeRemaining = 0f;
        if (sparks != null)
            foreach (Spark spark in sparks) if (spark.renderer != null) spark.renderer.enabled = false;
    }

    private void OnDestroy()
    {
        RemoveCameraOffset();
        if (sparkRoot != null) Destroy(sparkRoot.gameObject);
        if (pixelSprite != null) Destroy(pixelSprite);
        if (pixelTexture != null) Destroy(pixelTexture);
        if (sparkMaterial != null) Destroy(sparkMaterial);
    }
}
