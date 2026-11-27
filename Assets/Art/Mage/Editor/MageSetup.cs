#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// One-click setup for the mage + fireball.   Menu: Tools > Mage > Build Mage and Fireball
///
///   1. Finds the Mage folder by itself (it looks for the fireball frames, so it works wherever you put the folder).
///   2. Fireball: imports the frames (pivot on the ball), builds Fly + Explode clips, an Animator Controller
///      and a Fireball prefab (SpriteRenderer, Animator, kinematic Rigidbody2D, trigger CircleCollider2D, Fireball script).
///   3. Mages (Blue / Red): imports the frames (pivot at the feet), builds Idle + Cast clips, a controller with a
///      "Cast" trigger, and a prefab with SpriteRenderer, Animator, MageCaster (fireball assigned) and SpriteFacing.
///   4. Adds an Animation Event on the Cast clip's release frame that calls MageCaster.OnCastRelease().
///
/// Existing clips / controllers / prefabs are never overwritten. To rebuild, delete <Mage folder>/Animations and
/// <Mage folder>/Prefabs, then run it again.
/// </summary>
public static class MageSetup
{
    // ---- tweak these -------------------------------------------------------
    const int PixelsPerUnit = 32;
    const float FeetPivotY = 0.09375f;          // feet are 6px above the bottom of the 64px frame
    const int CastReleaseFrame = 3;             // must match CAST_RELEASE_FRAME in generate_mage.py
    const float IdleFps = 6f, CastFps = 12f, FlyFps = 12f, ExplodeFps = 14f;
    // ------------------------------------------------------------------------

    static string root = "Assets/Mage";         // filled in by FindRoot()

    [MenuItem("Tools/Mage/Build Mage and Fireball")]
    public static void BuildAll()
    {
        AssetDatabase.Refresh();
        if (!FindRoot()) return;

        GameObject fireball = BuildFireball();
        if (fireball == null) return;

        foreach (string team in new[] { "Blue", "Red" })
            BuildMage(team, fireball);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Mage: finished. Prefabs are in " + root + "/Prefabs");
    }

    // The fireball frames live in <root>/Sprites/Fireball/, so find one and walk up three levels.
    static bool FindRoot()
    {
        foreach (string guid in AssetDatabase.FindAssets("fireball_fly_00"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (!p.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
            if (Path.GetFileNameWithoutExtension(p) != "fireball_fly_00") continue;

            string fireballDir = Path.GetDirectoryName(p).Replace('\\', '/');   // <root>/Sprites/Fireball
            string spritesDir = Path.GetDirectoryName(fireballDir).Replace('\\', '/');
            root = Path.GetDirectoryName(spritesDir).Replace('\\', '/');
            Debug.Log("Mage: using the folder " + root);
            return true;
        }

        Debug.LogError("Mage: couldn't find fireball_fly_00.png anywhere in the project. " +
                       "Check that the Mage folder was copied in with its Sprites/Fireball subfolder, " +
                       "and that the files show up in the Project window.");
        return false;
    }

    // ---- fireball ----------------------------------------------------------
    static GameObject BuildFireball()
    {
        string spriteDir = $"{root}/Sprites/Fireball";
        string animDir = $"{root}/Animations/Fireball";
        string prefabPath = $"{root}/Prefabs/Fireball.prefab";
        EnsureFolder(animDir);
        EnsureFolder($"{root}/Prefabs");

        // The ball sits 24px from the left of its 32px frame, so put the pivot there:
        // the object's position is then the centre of the ball, and rotating it spins around the ball.
        Vector2 ballPivot = new Vector2(24f / 32f, 0.5f);
        Sprite[] fly = LoadSprites(spriteDir, "fireball_fly_", ballPivot);
        Sprite[] boom = LoadSprites(spriteDir, "fireball_explode_", new Vector2(0.5f, 0.5f));
        if (fly.Length == 0 || boom.Length == 0)
        {
            Debug.LogError($"Mage: expected fireball_fly_* and fireball_explode_* PNGs in {spriteDir}, " +
                           $"but found {fly.Length} fly and {boom.Length} explode frames.");
            return null;
        }

        AnimationClip flyClip = GetOrMakeClip($"{animDir}/Fireball_Fly.anim", fly, FlyFps, true, -1);
        AnimationClip boomClip = GetOrMakeClip($"{animDir}/Fireball_Explode.anim", boom, ExplodeFps, false, -1);

        string controllerPath = $"{animDir}/Fireball.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.AddParameter("Explode", AnimatorControllerParameterType.Trigger);
            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            AnimatorState flyState = sm.AddState("Fly");
            flyState.motion = flyClip;
            AnimatorState boomState = sm.AddState("Explode");
            boomState.motion = boomClip;
            sm.defaultState = flyState;

            AnimatorStateTransition t = flyState.AddTransition(boomState);
            t.hasExitTime = false;
            t.duration = 0f;
            t.AddCondition(AnimatorConditionMode.If, 0, "Explode");
        }

        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (existing != null) return existing;

        var go = new GameObject("Fireball");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = fly[0];
        sr.sortingOrder = 20;

        var animator = go.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        var circle = go.AddComponent<CircleCollider2D>();
        circle.isTrigger = true;
        circle.radius = 0.2f;

        go.AddComponent<Fireball>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        UnityEngine.Object.DestroyImmediate(go);
        return prefab;
    }

    // ---- mage --------------------------------------------------------------
    static void BuildMage(string team, GameObject fireballPrefab)
    {
        string lower = team.ToLower();
        string spriteDir = $"{root}/Sprites/{team}";
        string animDir = $"{root}/Animations/{team}";
        EnsureFolder(animDir);
        EnsureFolder($"{root}/Prefabs");

        Vector2 feet = new Vector2(0.5f, FeetPivotY);
        Sprite[] idle = LoadSprites(spriteDir, $"mage_{lower}_idle_", feet);
        Sprite[] cast = LoadSprites(spriteDir, $"mage_{lower}_cast_", feet);
        if (idle.Length == 0 || cast.Length == 0)
        {
            Debug.LogError($"Mage: expected mage_{lower}_idle_* and mage_{lower}_cast_* PNGs in {spriteDir}, " +
                           $"but found {idle.Length} idle and {cast.Length} cast frames.");
            return;
        }

        AnimationClip idleClip = GetOrMakeClip($"{animDir}/Mage{team}_Idle.anim", idle, IdleFps, true, -1);
        AnimationClip castClip = GetOrMakeClip($"{animDir}/Mage{team}_Cast.anim", cast, CastFps, false, CastReleaseFrame);

        string controllerPath = $"{animDir}/Mage{team}.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.AddParameter("Cast", AnimatorControllerParameterType.Trigger);
            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            AnimatorState idleState = sm.AddState("Idle");
            idleState.motion = idleClip;
            AnimatorState castState = sm.AddState("Cast");
            castState.motion = castClip;
            sm.defaultState = idleState;

            AnimatorStateTransition toCast = idleState.AddTransition(castState);
            toCast.hasExitTime = false;
            toCast.duration = 0f;
            toCast.AddCondition(AnimatorConditionMode.If, 0, "Cast");

            AnimatorStateTransition back = castState.AddTransition(idleState);
            back.hasExitTime = true;
            back.exitTime = 1f;
            back.duration = 0f;
        }

        string prefabPath = $"{root}/Prefabs/Mage{team}.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null) return;

        var go = new GameObject($"Mage{team}");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = idle[0];
        sr.sortingOrder = 10;

        var animator = go.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;

        var caster = go.AddComponent<MageCaster>();
        caster.fireballPrefab = fireballPrefab;
        caster.defaultAim = team == "Red" ? Vector2.left : Vector2.right;   // red is drawn facing left

        var facing = go.AddComponent<SpriteFacing>();
        facing.spriteFacesLeft = team == "Red";

        PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        UnityEngine.Object.DestroyImmediate(go);
    }

    // ---- shared helpers ----------------------------------------------------
    static Sprite[] LoadSprites(string dir, string prefix, Vector2 pivot)
    {
        if (!AssetDatabase.IsValidFolder(dir)) return new Sprite[0];

        string[] paths = AssetDatabase.FindAssets("t:Texture2D", new[] { dir })
            .Select(g => AssetDatabase.GUIDToAssetPath(g))
            .Where(p => p.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                        && Path.GetFileName(p).StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .Distinct()
            .OrderBy(p => p, StringComparer.Ordinal)      // names are zero-padded: _00, _01, ...
            .ToArray();

        var result = new List<Sprite>();
        foreach (string p in paths)
        {
            ConfigureTexture(p, pivot);
            result.Add(AssetDatabase.LoadAssetAtPath<Sprite>(p));
        }
        return result.ToArray();
    }

    static void ConfigureTexture(string path, Vector2 pivot)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.filterMode = FilterMode.Point;                        // crisp pixels
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = pivot;
        importer.SetTextureSettings(settings);

        importer.SaveAndReimport();
    }

    static AnimationClip GetOrMakeClip(string path, Sprite[] frames, float fps, bool loop, int eventFrame)
    {
        AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (existing != null) return existing;

        var clip = new AnimationClip { frameRate = fps };
        var binding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "",
            propertyName = "m_Sprite"
        };

        // One key per frame plus a copy of the last frame at the end, so the last frame lasts a full 1/fps.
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

        if (eventFrame >= 0)
        {
            AnimationUtility.SetAnimationEvents(clip, new[]
            {
                new AnimationEvent { time = eventFrame / fps, functionName = "OnCastRelease" }
            });
        }

        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
#endif
