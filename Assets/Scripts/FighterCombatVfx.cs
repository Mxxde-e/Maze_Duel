using System.Collections.Generic;
using UnityEngine;

/// <summary>Reusable, world-sized slash and shield meshes; these never change the attack hitbox.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerMovement))]
public sealed class FighterCombatVfx : MonoBehaviour
{
    [SerializeField] private Material effectMaterial;
    [SerializeField, Range(.15f, .6f)] private float slashDuration = .34f;
    [SerializeField, Range(.5f, 1.5f)] private float slashScale = 1f;
    [SerializeField, Range(.4f, 1.2f)] private float shieldHeight = .78f;
    [SerializeField] private Color slashColor = new Color(.26f, .65f, 1f, 1f);
    [SerializeField] private Color shieldColor = new Color(1f, .64f, .13f, 1f);
    private const float BlockDuration = .26f;
    private PlayerMovement movement;
    private Health health;
    private Layer slash, shield, block;
    private Vector2 slashDirection, shieldDirection, blockDirection;
    private float slashAge = -1f, blockAge = -1f, slashRadius;
    private bool shielding;

    // Rebuilt in-place; no GameObjects, meshes, or lists are allocated per attack.
    private sealed class Layer
    {
        public readonly Transform transform;
        public readonly Mesh mesh;
        public readonly MeshRenderer renderer;
        public readonly List<Vector3> vertices = new List<Vector3>(1024);
        public readonly List<Color> colors = new List<Color>(1024);
        public readonly List<int> triangles = new List<int>(1536);
        public Layer(string name, Transform parent, Material material, int order)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.layer = parent.gameObject.layer;
            transform = go.transform;
            transform.SetParent(parent, false);
            mesh = new Mesh { name = name };
            mesh.MarkDynamic();
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = order;
            renderer.enabled = false;
        }
        public void Begin() { vertices.Clear(); colors.Clear(); triangles.Clear(); }
        public void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color color)
        {
            int i = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
            for (int j = 0; j < 4; j++) colors.Add(color);
            triangles.Add(i); triangles.Add(i + 1); triangles.Add(i + 2);
            triangles.Add(i); triangles.Add(i + 2); triangles.Add(i + 3);
        }
        public void Line(Vector2 a, Vector2 b, float width, Color color)
        {
            var dir = (b - a).normalized;
            var edge = new Vector2(-dir.y, dir.x) * width * .5f;
            Quad(a - edge, b - edge, b + edge, a + edge, color);
        }
        public void Commit()
        {
            mesh.Clear();
            if (vertices.Count == 0) { renderer.enabled = false; return; }
            mesh.SetVertices(vertices); mesh.SetColors(colors); mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds(); renderer.enabled = true;
        }
    }

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<Health>();
        if (effectMaterial == null) { enabled = false; return; }
        slash = new Layer("SwordCrescentVfx", transform, effectMaterial, 24);
        shield = new Layer("ShieldWardVfx", transform, effectMaterial, 25);
        block = new Layer("ShieldBlockFlashVfx", transform, effectMaterial, 26);
    }

    public void PlaySwing(Vector2 direction, float reach)
    {
        if (!isActiveAndEnabled || !movement.MovementEnabled || Time.timeScale <= 0f) return;
        slashDirection = direction.sqrMagnitude > .001f ? direction.normalized : Vector2.down;
        slashRadius = Mathf.Clamp(reach, 1.2f, 1.8f) * slashScale;
        slashAge = 0f;
    }

    public void SetShield(bool value, Vector2 direction)
    {
        shielding = value;
        if (direction.sqrMagnitude > .001f) shieldDirection = direction.normalized;
        if (value) slashAge = -1f;
    }

    public void PlayBlock(Vector2 incomingDirection)
    {
        if (!isActiveAndEnabled || !movement.MovementEnabled || Time.timeScale <= 0f) return;
        blockDirection = incomingDirection.sqrMagnitude > .001f ? -incomingDirection.normalized : shieldDirection;
        blockAge = 0f;
    }

    private void LateUpdate()
    {
        if (slash == null || Time.timeScale <= 0f) return;
        if (!movement.MovementEnabled || health.IsDefeated)
        {
            ClearEffects();
            return;
        }
        Position(slash); Position(shield); Position(block);
        DrawSlash(); DrawShield(); DrawBlock();
        if (slashAge >= 0f) { slashAge += Time.deltaTime; if (slashAge >= slashDuration) slashAge = -1f; }
        if (blockAge >= 0f) { blockAge += Time.deltaTime; if (blockAge >= BlockDuration) blockAge = -1f; }
    }

    private void Position(Layer layer)
    {
        // Actor roots are scaled up. Cancel that scale so effects keep their world-unit size.
        Vector3 scale = transform.lossyScale;
        layer.transform.localScale = new Vector3(1f / Mathf.Max(.001f, Mathf.Abs(scale.x)),
            1f / Mathf.Max(.001f, Mathf.Abs(scale.y)), 1f / Mathf.Max(.001f, Mathf.Abs(scale.z)));
        layer.transform.SetPositionAndRotation(transform.position + Vector3.up * .16f, Quaternion.identity);
    }

    private static Color Alpha(Color color, float alpha) { color.a = alpha; return color; }
    private static Vector2 Polar(float angle, float radius) => new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

    private static float CrescentTaper(float progress)
    {
        // Sin(float PI) can be slightly negative. Fractional Pow would then produce NaN vertices.
        // Pin both tips to exactly zero and keep the fractional-power base nonnegative.
        if (progress <= 0f || progress >= 1f) return 0f;
        return Mathf.Pow(Mathf.Max(0f, Mathf.Sin(progress * Mathf.PI)), .7f);
    }

    private static void Arc(Layer layer, float heading, float radius, float width, float alpha, Color color)
    {
        const int steps = 28;
        for (int i = 0; i < steps; i++)
        {
            float t0 = i / (float)steps, t1 = (i + 1f) / steps;
            float a = heading + Mathf.Lerp(-82f, 82f, t0) * Mathf.Deg2Rad;
            float b = heading + Mathf.Lerp(-82f, 82f, t1) * Mathf.Deg2Rad;
            float w0 = width * CrescentTaper(t0);
            float w1 = width * CrescentTaper(t1);
            layer.Quad(Polar(a, radius), Polar(b, radius), Polar(b, radius - w1), Polar(a, radius - w0), Alpha(color, alpha));
        }
    }

    private void DrawSlash()
    {
        slash.Begin();
        if (slashAge < 0f) { slash.Commit(); return; }
        float p = Mathf.Clamp01(slashAge / slashDuration);
        float opacity = Mathf.Clamp01(.25f + p * 16f) * Mathf.Pow(1f - p, .65f);
        float heading = Mathf.Atan2(slashDirection.y, slashDirection.x) + Mathf.Lerp(-32f, 32f, p) * Mathf.Deg2Rad;
        float radius = slashRadius * Mathf.Lerp(.88f, 1.04f, p);
        Arc(slash, heading, radius + .13f, .60f, opacity * .16f, slashColor);
        Arc(slash, heading, radius + .06f, .40f, opacity * .55f, slashColor);
        Arc(slash, heading, radius, .25f, opacity, new Color(.88f, .96f, 1f));
        Arc(slash, heading - .16f, radius - .18f, .10f, opacity * .65f, slashColor);
        // Bright speed streaks break up the crescent and make the swing read at arena zoom.
        for (int i = 0; i < 5; i++)
        {
            float angle = heading + (-62f + i * 29f) * Mathf.Deg2Rad;
            slash.Line(Polar(angle, radius - .18f), Polar(angle - .22f, radius + .15f), .035f,
                Alpha(new Color(.8f, .94f, 1f), opacity * .8f));
        }
        slash.Commit();
    }

    private void Ring(Layer layer, Vector2 center, Vector2 forward, float width, float height, float thickness, Color color)
    {
        var side = new Vector2(-forward.y, forward.x);
        const int steps = 32;
        for (int i = 0; i < steps; i++)
        {
            float a = i * Mathf.PI * 2f / steps, b = (i + 1) * Mathf.PI * 2f / steps;
            Vector2 Point(float angle, float w, float h) => center + forward * (Mathf.Cos(angle) * w) + side * (Mathf.Sin(angle) * h);
            layer.Quad(Point(a, width, height), Point(b, width, height),
                Point(b, Mathf.Max(.01f, width - thickness), height - thickness),
                Point(a, Mathf.Max(.01f, width - thickness), height - thickness), color);
        }
    }

    private void DrawShield()
    {
        shield.Begin();
        if (!shielding && blockAge < 0f) { shield.Commit(); return; }
        float flash = blockAge >= 0f ? 1f - blockAge / BlockDuration : 0f;
        Vector2 direction = flash > 0f ? blockDirection : shieldDirection;
        Vector2 side = new Vector2(-direction.y, direction.x);
        Vector2 center = direction * .67f;
        float pulse = .5f + .5f * Mathf.Sin(Time.time * 8f);
        float h = shieldHeight * (1f + flash * .2f);
        // Translucent plate, soft outer ring, gold rim and hot inner highlight.
        shield.Quad(center - side * h - direction * .06f, center + side * h - direction * .06f,
            center + side * (h * .75f) + direction * .23f, center - side * (h * .75f) + direction * .23f,
            Alpha(shieldColor, .10f + flash * .18f));
        Ring(shield, center, direction, .34f, h + .10f, .15f, Alpha(shieldColor, .12f + pulse * .05f + flash * .2f));
        Ring(shield, center, direction, .25f, h, .065f, Alpha(shieldColor, .75f + pulse * .15f));
        Ring(shield, center, direction, .20f, h - .05f, .026f, new Color(1f, .95f, .65f, .85f));
        for (int i = -1; i <= 1; i++)
            shield.Line(center + side * (i * .27f) - direction * .06f, center + side * (i * .27f) + direction * .12f,
                .032f, Alpha(new Color(1f, .9f, .5f), .6f + flash * .4f));
        shield.Commit();
    }

    private void DrawBlock()
    {
        block.Begin();
        if (blockAge < 0f) { block.Commit(); return; }
        float p = Mathf.Clamp01(blockAge / BlockDuration), alpha = 1f - p;
        Vector2 center = blockDirection * .78f;
        for (int i = 0; i < 12; i++)
        {
            float angle = i * Mathf.PI * 2f / 12f + .15f;
            float length = (i % 3 == 0 ? .85f : .52f) * (1f + p * .4f);
            Vector2 a = center + Polar(angle, .1f + p * .2f);
            Vector2 b = center + Polar(angle, length);
            block.Line(a, b, .10f * (1f - p), Alpha(shieldColor, alpha * .45f));
            block.Line(a, b, .035f * (1f - p), new Color(1f, .98f, .78f, alpha));
        }
        block.Commit();
    }

    private void ClearEffects()
    {
        slashAge = blockAge = -1f; shielding = false;
        if (slash == null) return;
        slash.renderer.enabled = shield.renderer.enabled = block.renderer.enabled = false;
    }
    private void OnDisable() { ClearEffects(); }
    private void OnDestroy()
    {
        if (slash == null) return;
        Destroy(slash.mesh); Destroy(shield.mesh); Destroy(block.mesh);
    }
}
