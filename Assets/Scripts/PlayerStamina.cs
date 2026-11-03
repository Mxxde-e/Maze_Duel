using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float regenPerSecond = 20f;
    [SerializeField] private float regenDelay = 1f;   // pause before regen after spending

    [Header("Runtime (watch this in Play mode)")]
    [SerializeField] private float current;

    public float Current => current;
    public float Max => maxStamina;
    public event Action<float, float> Changed;        // (current, max), for a UI bar later

    private float regenTimer;

    private void Awake() => current = maxStamina;

    private void Update()
    {
        if (regenTimer > 0f) { regenTimer -= Time.deltaTime; return; }
        if (current < maxStamina) Set(current + regenPerSecond * Time.deltaTime);
    }

    // Returns true and spends the stamina, or returns false if there isn't enough.
    public bool TrySpend(float amount)
    {
        if (current < amount) return false;
        Set(current - amount);
        regenTimer = regenDelay;
        return true;
    }

    private void Set(float value)
    {
        current = Mathf.Clamp(value, 0f, maxStamina);
        Changed?.Invoke(current, maxStamina);
    }
}
