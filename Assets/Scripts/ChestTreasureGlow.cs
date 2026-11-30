using System.Collections.Generic;
using UnityEngine;

/// <summary>One reusable mesh per chest: warm floor halo and a few gold glints.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Chest))]
public sealed class ChestTreasureGlow : MonoBehaviour
{
    [SerializeField] private Material glowMaterial;
    private Chest chest;
    private Mesh mesh;
    private GameObject visual;
    private MeshRenderer meshRenderer;
    private readonly List<Vector3> vertices = new List<Vector3>(256);
    private readonly List<Color> colors = new List<Color>(256);
    private readonly List<int> triangles = new List<int>(384);
    private float phase;
    private float fade = 1f;

    private void OnEnable()
    {
        chest = GetComponent<Chest>();
        if (glowMaterial == null) return;
        phase = transform.position.x * .71f + transform.position.y * .37f;
        visual = new GameObject("TreasureGlow", typeof(MeshFilter), typeof(MeshRenderer));
        visual.transform.SetParent(transform, false);
        mesh = new Mesh { name = "TreasureGlow" };
        mesh.MarkDynamic();
        visual.GetComponent<MeshFilter>().sharedMesh = mesh;
        meshRenderer = visual.GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = glowMaterial;
        meshRenderer.sortingOrder = chest.sortingOrder - 1;
    }

    private void LateUpdate()
    {
        if (mesh == null) return;
        fade = Mathf.MoveTowards(fade, chest.IsOpened ? 0f : 1f, Time.deltaTime * 3f);
        meshRenderer.enabled = true;
        vertices.Clear(); colors.Clear(); triangles.Clear();
        float t = Time.time + phase;
        float pulse = .88f + .12f * Mathf.Sin(t * 2.4f);
        // Flatten the light onto the ground, with a tight dark contact shadow ABOVE it.
        // The old tall halo surrounded the whole chest and made it appear suspended.
        Ellipse(new Vector2(0f, .08f), .66f, .20f,
            new Color(1f, .61f, .13f, .25f * pulse * fade), new Color(1f, .46f, .06f, 0f));
        Ellipse(new Vector2(0f, .055f), .40f, .105f,
            new Color(.025f, .018f, .012f, .83f), new Color(.025f, .018f, .012f, 0f));
        // Fixed reusable glints; staggered and slowed so they read as treasure, not fire.
        for (int i = 0; i < 4; i++)
        {
            float life = Mathf.Repeat(t * .4f + i * .27f, 1f);
            float alpha = Mathf.Sin(life * Mathf.PI) * fade;
            float x = Mathf.Sin(i * 2.4f + phase) * .43f;
            Vector2 p = new Vector2(x, .42f + life * .5f);
            float size = (.035f + .025f * Mathf.Sin(life * Mathf.PI)) * pulse;
            Color c = new Color(1f, .87f, .48f, alpha);
            Diamond(p, size * .35f, size * 1.7f, c);
            Diamond(p, size * 1.4f, size * .35f, c);
        }
        mesh.Clear();
        for (int i = 0; i < colors.Count; i++)
        {
            Color c = colors[i];
            c.a *= chest.VisualOpacity;
            colors[i] = c;
        }
        mesh.SetVertices(vertices); mesh.SetColors(colors); mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
    }

    private void Ellipse(Vector2 center, float x, float y, Color middle, Color edge)
    {
        for (int i = 0; i < 32; i++)
        {
            float a = i * Mathf.PI * 2f / 32f;
            float b = (i + 1) * Mathf.PI * 2f / 32f;
            Triangle(center, center + new Vector2(Mathf.Cos(a) * x, Mathf.Sin(a) * y),
                center + new Vector2(Mathf.Cos(b) * x, Mathf.Sin(b) * y), middle, edge);
        }
    }

    private void Triangle(Vector2 a, Vector2 b, Vector2 c, Color center, Color edge)
    {
        int n = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c);
        colors.Add(center); colors.Add(edge); colors.Add(edge);
        triangles.Add(n); triangles.Add(n + 1); triangles.Add(n + 2);
    }

    private void Diamond(Vector2 p, float x, float y, Color c)
    {
        Triangle(p + Vector2.up * y, p + Vector2.right * x, p - Vector2.up * y, c, c);
        Triangle(p + Vector2.up * y, p - Vector2.up * y, p - Vector2.right * x, c, c);
    }

    private void OnDisable()
    {
        if (visual != null) Destroy(visual);
        if (mesh != null) Destroy(mesh);
    }
}
