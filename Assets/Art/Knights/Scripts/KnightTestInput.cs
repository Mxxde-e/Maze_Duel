using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Throwaway test harness: drop it on a knight to check the animations in Play mode.
///   Player One: F = swing, hold G = shield
///   Player Two: J = swing, hold K = shield
/// Delete it once your real input is wired to KnightAnimator.
/// </summary>
[RequireComponent(typeof(KnightAnimator))]
public class KnightTestInput : MonoBehaviour
{
    public enum Player { One, Two }
    public Player player = Player.One;

    KnightAnimator knight;

    void Awake()
    {
        knight = GetComponent<KnightAnimator>();
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        var swingKey = player == Player.One ? kb.fKey : kb.jKey;
        var shieldKey = player == Player.One ? kb.gKey : kb.kKey;

        if (swingKey.wasPressedThisFrame) knight.Swing();
        knight.SetShield(shieldKey.isPressed);
#else
        KeyCode swing = player == Player.One ? KeyCode.F : KeyCode.J;
        KeyCode shield = player == Player.One ? KeyCode.G : KeyCode.K;

        if (Input.GetKeyDown(swing)) knight.Swing();
        knight.SetShield(Input.GetKey(shield));
#endif
    }
}
