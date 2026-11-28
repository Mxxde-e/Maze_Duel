using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;

    public UnityEvent<int, int> onHealthChanged;  // (current, max) - for Matthew's health bars
    public UnityEvent onDefeated;                 // fires once when health reaches 0

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public bool IsDefeated { get; private set; }

    void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDefeated || amount <= 0) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        onHealthChanged.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth == 0)
        {
            IsDefeated = true;
            onDefeated.Invoke();
        }
    }

    // Matthew calls this when the round restarts
    public void ResetHealth()
    {
        CurrentHealth = maxHealth;
        IsDefeated = false;
        onHealthChanged.Invoke(CurrentHealth, maxHealth);
    }
    // FighterLoadout calls this (before the match starts) when a fighter with different health is chosen.
    public void SetMaxHealth(int value)
    {
        maxHealth = Mathf.Max(1, value);
        CurrentHealth = maxHealth;
        IsDefeated = false;
        onHealthChanged.Invoke(CurrentHealth, maxHealth);
    }
}