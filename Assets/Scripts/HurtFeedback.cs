using System.Collections;
using UnityEngine;

/// <summary>
/// Red flash + hurt sound whenever this player loses health. Works for ANY fighter because it
/// finds the sprites itself: every SpriteRenderer under the player (the player root has none,
/// the knight / mage visual child does). Put it on the player ROOT, next to Health.
/// </summary>
[RequireComponent(typeof(Health))]
public class HurtFeedback : MonoBehaviour
{
    [Header("Flash")]
    [SerializeField] private Color flashColor = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField] private float flashDuration = 1f;

    [Header("Sound (optional)")]
    [SerializeField] private AudioClip hurtSound;
    [SerializeField, Range(0f, 1f)] private float hurtVolume = 1f;

    private Health health;
    private int lastHealth;
    private int lastMax;
    private SpriteRenderer[] renderers;
    private Color[] originalColors;
    private Coroutine flashRoutine;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    // Start (not Awake/OnEnable) so Health has already set its starting CurrentHealth.
    private void Start()
    {
        lastHealth = health.CurrentHealth;
        lastMax = health.MaxHealth;
        health.onHealthChanged.AddListener(OnHealthChanged);
    }

    private void OnDestroy()
    {
        if (health != null) health.onHealthChanged.RemoveListener(OnHealthChanged);
    }

    private void OnDisable()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
            RestoreColors();
        }
    }

    private void OnHealthChanged(int current, int max)
    {
        // A change of max health means a different fighter was picked (not damage), so just resync.
        bool tookDamage = max == lastMax && current < lastHealth;
        lastHealth = current;   // also tracks ResetHealth, which raises it
        lastMax = max;
        if (!tookDamage) return;

        Sfx.Play(hurtSound, hurtVolume);

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        else CaptureColors();   // only remember the real colours when no flash is already running
        flashRoutine = StartCoroutine(Flash());
    }

    private void CaptureColors()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) originalColors[i] = renderers[i].color;
    }

    private void RestoreColors()
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
            if (renderers[i] != null) renderers[i].color = originalColors[i];
    }

    private IEnumerator Flash()
    {
        foreach (SpriteRenderer r in renderers)
            if (r != null) r.color = flashColor;

        yield return new WaitForSeconds(flashDuration);

        RestoreColors();
        flashRoutine = null;
    }
}