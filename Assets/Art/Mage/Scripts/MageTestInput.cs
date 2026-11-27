using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Throwaway test harness: F casts for Player One, J for Player Two. Delete it once your own input calls MageCaster.Cast().
/// </summary>
[RequireComponent(typeof(MageCaster))]
public class MageTestInput : MonoBehaviour
{
    public enum Player { One, Two }
    public Player player = Player.One;

    MageCaster caster;

    void Awake()
    {
        caster = GetComponent<MageCaster>();
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb == null) return;
        var key = player == Player.One ? kb.fKey : kb.jKey;
        if (key.wasPressedThisFrame) caster.Cast();
#else
        KeyCode key = player == Player.One ? KeyCode.F : KeyCode.J;
        if (Input.GetKeyDown(key)) caster.Cast();
#endif
    }
}
