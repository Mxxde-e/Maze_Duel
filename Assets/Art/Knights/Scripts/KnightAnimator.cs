using UnityEngine;

/// <summary>
/// Thin wrapper around the knight's Animator so the rest of your game never
/// has to know parameter names. Call Swing() / SetShield() from your own input code.
/// </summary>
[RequireComponent(typeof(Animator))]
public class KnightAnimator : MonoBehaviour
{
    static readonly int SwingHash = Animator.StringToHash("Swing");
    static readonly int ShieldHash = Animator.StringToHash("Shield");

    Animator animator;
    KnightDirectionalVisual directional;

    void Awake()
    {
        animator = GetComponent<Animator>();
        directional = GetComponent<KnightDirectionalVisual>();
    }

    /// <summary>Plays the sword swing once, then returns to idle.</summary>
    public void Swing()
    {
        if (directional != null) directional.PlaySwing();
        else animator.SetTrigger(SwingHash);
    }

    /// <summary>true = raise the shield and hold it, false = lower it.</summary>
    public void SetShield(bool raised)
    {
        if (directional != null) directional.SetShield(raised);
        else animator.SetBool(ShieldHash, raised);
    }
}
