using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpikeTrap : MonoBehaviour
{
    public enum TrapPhase { Dormant, Warning, Raised }
    [SerializeField] private Sprite dormantSprite;
    [SerializeField] private Sprite warningSprite;
    [SerializeField] private Sprite raisedSprite;
    [SerializeField] private int damage = 12;
    [SerializeField] private float warningDuration = 1.25f;
    [SerializeField] private float activeDuration = 0.65f;
    [SerializeField] private Vector2 cooldownRange = new Vector2(3.5f, 6.5f);
    [SerializeField] private Vector2 damageArea = new Vector2(0.8f, 0.8f);
    private readonly HashSet<Health> hitThisActivation = new HashSet<Health>();
    private MazeRoundManager round;
    private SpriteRenderer visual;
    private float remaining;
    public TrapPhase Phase { get; private set; }
    public float SecondsUntilNextPhase => remaining;

    private void Awake()
    {
        round = UnityEngine.Object.FindAnyObjectByType<MazeRoundManager>();
        visual = GetComponent<SpriteRenderer>();
        remaining = Random.Range(2f, 5f);
        Phase = TrapPhase.Dormant;
        visual.sprite = dormantSprite;
    }

    private void Update()
    {
        if (round == null || !round.IsMatchRunning)
        {
            if (round == null || !round.IsPaused) { visual.sprite = dormantSprite; visual.color = Color.white; }
            return;
        }
        remaining -= Time.deltaTime;
        if (remaining <= 0f) AdvancePhase();
        if (Phase == TrapPhase.Warning)
            visual.color = Color.Lerp(Color.white, new Color(1f, 0.48f, 0.08f), 0.5f + 0.5f * Mathf.Sin(Time.time * 18f));
        else visual.color = Color.white;
        if (Phase == TrapPhase.Raised) DamageOccupants();
    }

    private void AdvancePhase()
    {
        if (Phase == TrapPhase.Dormant)
        {
            Phase = TrapPhase.Warning;
            remaining = warningDuration;
            visual.sprite = warningSprite;
        }
        else if (Phase == TrapPhase.Warning)
        {
            Phase = TrapPhase.Raised;
            remaining = activeDuration;
            hitThisActivation.Clear();
            visual.sprite = raisedSprite;
        }
        else
        {
            Phase = TrapPhase.Dormant;
            remaining = Random.Range(cooldownRange.x, cooldownRange.y);
            visual.sprite = dormantSprite;
        }
    }

    private void DamageOccupants()
    {
        foreach (var collider in Physics2D.OverlapBoxAll(transform.position, damageArea, 0f))
        {
            var health = collider.GetComponentInParent<Health>();
            if (health == null || health.IsDefeated || !hitThisActivation.Add(health)) continue;
            health.TakeDamage(damage);
            if (!round.IsMatchRunning) break;
        }
    }
}
