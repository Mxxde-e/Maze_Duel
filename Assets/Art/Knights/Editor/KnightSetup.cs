#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// One-click setup for the knight sprites.
/// Menu: Tools > Knights > Build Animations and Prefabs
///
/// What it does, per team (Blue / Red):
///   1. Sets every PNG's import settings (Sprite, Point filter, no compression, pivot at the feet).
///   2. Builds three AnimationClips: Idle (loops), Swing, Shield (last frame holds).
///   3. Builds an AnimatorController with a "Swing" trigger and a "Shield" bool.
///   4. Builds a prefab (SpriteRenderer + Animator + KnightAnimator).
///
/// Existing clips / controllers / prefabs are left alone so your edits are never overwritten.
/// To rebuild from scratch, delete Assets/Knights/Animations and Assets/Knights/Prefabs and run it again.
/// </summary>
public static class KnightSetup
{
    // ---- tweak these -------------------------------------------------------
    static string Root = "Assets/Knights";   // filled in by FindRoot(), so the folder can live anywhere
    const int PixelsPerUnit = 32;      // 64px frame = 2 world units wide
    const float PivotY = 0.09375f;     // feet sit 6px above the bottom of the 64px frame (6 / 64)

    // clip name, filename key, frames per second, loops?
    static readonly (string clip, string key, float fps, bool loop)[] Clips =
    {
        ("Idle",   "idle",   6f,  true),
        ("Swing",  "swing",  14f, false),
        ("Shield", "shield", 10f, false),   // not looping: the last frame holds while the state is active
    };
    // ------------------------------------------------------------------------

    [MenuItem("Tools/Knights/Build Animations and Prefabs")]
    public static void BuildAll()
    {
        AssetDatabase.Refresh();
        if (!FindRoot()) return;

        foreach (string team in new[] { "Blue", "Red" })
            BuildTeam(team);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Knights: finished. Prefabs are in " + Root + "/Prefabs");
    }

    // The blue idle frames live in <root>/Sprites/Blue/, so find one and walk up three levels.
    static bool FindRoot()
    {
        foreach (string guid in AssetDatabase.FindAssets("blue_idle_00"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (!p.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
            if (Path.GetFileNameWithoutExtension(p) != "blue_idle_00") continue;

            string teamDir = Path.GetDirectoryName(p).Replace('\\', '/');        // <root>/Sprites/Blue
            string spritesDir = Path.GetDirectoryName(teamDir).Replace('\\', '/');
            Root = Path.GetDirectoryName(spritesDir).Replace('\\', '/');
            Debug.Log("Knights: using the folder " + Root);
            return true;
        }

        Debug.LogError("Knights: couldn't find blue_idle_00.png anywhere in the project. " +
                       "Check that the Knights folder was copied in with its Sprites subfolders.");
        return false;
    }

    static void BuildTeam(string team)
    {
        string lower = team.ToLower();
        string spriteDir = $"{Root}/Sprites/{team}";
        string animDir = $"{Root}/Animations/{team}";
        string prefabDir = $"{Root}/Prefabs";
        EnsureFolder(animDir);
        EnsureFolder(prefabDir);

        var clips = new Dictionary<string, AnimationClip>();
        Sprite previewSprite = null;

        foreach (var c in Clips)
        {
            Sprite[] sprites = LoadSprites(spriteDir, lower, c.key);
            if (sprites.Length == 0)
            {
                Debug.LogError($"Knights: no sprites named {lower}_{c.key}_*.png found in {spriteDir}");
                return;
            }
            if (c.key == "idle") previewSprite = sprites[0];

            string clipPath = $"{animDir}/{team}_{c.clip}.anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null) clip = MakeClip(clipPath, sprites, c.fps, c.loop);
            clips[c.clip] = clip;
        }

        string controllerPath = $"{animDir}/{team}Knight.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (controller == null) controller = MakeController(controllerPath, clips);

        string prefabPath = $"{prefabDir}/{team}Knight.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
        {
            var go = new GameObject($"{team}Knight");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = previewSprite;
            var animator = go.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            go.AddComponent<KnightAnimator>();
            PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            UnityEngine.Object.DestroyImmediate(go);
        }
    }

    // ---- sprites -----------------------------------------------------------
    static Sprite[] LoadSprites(string dir, string lowerTeam, string key)
    {
        if (!Directory.Exists(dir)) return new Sprite[0];

        string[] files = Directory.GetFiles(dir, $"{lowerTeam}_{key}_*.png")
            .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            .Select(f => f.Replace('\\', '/'))
            .OrderBy(f => f, StringComparer.Ordinal)   // names are zero-padded: _00, _01, ...
            .ToArray();

        var result = new List<Sprite>();
        foreach (string f in files)
        {
            ConfigureTexture(f);
            result.Add(AssetDatabase.LoadAssetAtPath<Sprite>(f));
        }
        return result.ToArray();
    }

    static void ConfigureTexture(string path)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.filterMode = FilterMode.Point;                      // crisp pixels, no blur
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;     // pivot at the feet
        settings.spritePivot = new Vector2(0.5f, PivotY);
        importer.SetTextureSettings(settings);

        importer.SaveAndReimport();
    }

    // ---- animation ---------------------------------------------------------
    static AnimationClip MakeClip(string path, Sprite[] frames, float fps, bool loop)
    {
        var clip = new AnimationClip { frameRate = fps };

        var binding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "",
            propertyName = "m_Sprite"
        };

        // One key per frame, plus a copy of the last frame at the very end so the
        // final frame is shown for a full 1/fps instead of zero time.
        var keys = new ObjectReferenceKeyframe[frames.Length + 1];
        for (int i = 0; i < frames.Length; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
        keys[frames.Length] = new ObjectReferenceKeyframe
        {
            time = frames.Length / fps,
            value = frames[frames.Length - 1]
        };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        AnimationClipSettings clipSettings = AnimationUtility.GetAnimationClipSettings(clip);
        clipSettings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, clipSettings);

        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    static AnimatorController MakeController(string path, Dictionary<string, AnimationClip> clips)
    {
        var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        controller.AddParameter("Swing", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Shield", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine sm = controller.layers[0].stateMachine;

        AnimatorState idle = sm.AddState("Idle");
        idle.motion = clips["Idle"];
        AnimatorState swing = sm.AddState("Swing");
        swing.motion = clips["Swing"];
        AnimatorState shield = sm.AddState("Shield");
        shield.motion = clips["Shield"];
        sm.defaultState = idle;

        // Idle -> Swing when the trigger fires (instant, no blending: this is pixel art)
        AnimatorStateTransition toSwing = idle.AddTransition(swing);
        toSwing.hasExitTime = false;
        toSwing.duration = 0f;
        toSwing.AddCondition(AnimatorConditionMode.If, 0, "Swing");

        // Swing -> Idle when the clip has finished playing
        AnimatorStateTransition swingDone = swing.AddTransition(idle);
        swingDone.hasExitTime = true;
        swingDone.exitTime = 1f;
        swingDone.duration = 0f;

        // Idle <-> Shield while the bool is held
        AnimatorStateTransition toShield = idle.AddTransition(shield);
        toShield.hasExitTime = false;
        toShield.duration = 0f;
        toShield.AddCondition(AnimatorConditionMode.If, 0, "Shield");

        AnimatorStateTransition shieldDown = shield.AddTransition(idle);
        shieldDown.hasExitTime = false;
        shieldDown.duration = 0f;
        shieldDown.AddCondition(AnimatorConditionMode.IfNot, 0, "Shield");

        return controller;
    }

    // ---- helpers -----------------------------------------------------------
    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
#endif