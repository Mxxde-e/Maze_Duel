using UnityEngine;

// Supplies fixed torch positions to the decorative material. No gameplay dependencies.
[ExecuteAlways]
public class CryptAtmosphere : MonoBehaviour
{
    [SerializeField] private Material lightingMaterial;
    [SerializeField] private Transform[] torchLights;
    private readonly Vector4[] positions = new Vector4[16];

    private void OnEnable() { ApplyLights(); }
    private void OnValidate() { ApplyLights(); }
    private void LateUpdate() { ApplyLights(); }

    private void ApplyLights()
    {
        if (lightingMaterial == null || torchLights == null) return;
        int count = Mathf.Min(torchLights.Length, positions.Length);
        for (int i = 0; i < count; i++)
        {
            if (torchLights[i] == null) continue;
            Vector3 p = torchLights[i].position;
            positions[i] = new Vector4(p.x, p.y, 3.3f, i * 1.731f);
        }
        lightingMaterial.SetVectorArray("_TorchPositions", positions);
        lightingMaterial.SetFloat("_TorchCount", count);
    }
}
