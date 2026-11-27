using UnityEngine;

// Visual-only torch: no colliders, damage or gameplay state.
[RequireComponent(typeof(SpriteRenderer))]
public class CryptTorch : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 8f;
    [SerializeField] private float phase;
    private SpriteRenderer spriteRenderer;

    private void Awake() { spriteRenderer = GetComponent<SpriteRenderer>(); }

    private void Update()
    {
        float clock = Time.time + phase;
        if (frames != null && frames.Length > 0)
            spriteRenderer.sprite = frames[Mathf.FloorToInt(clock * framesPerSecond) % frames.Length];
    }
}
