#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// One-click setup for the heavy soldier.   Menu: Tools > Heavy > Build Heavy Soldier
///
/// Same idea as KnightSetup: imports the frames (Point filter, pivot at the feet), builds Idle / Swing / Shield clips,
/// an Animator Controller (Swing trigger, Shield bool) and a prefab per team with SpriteRenderer, Animator,
/// KnightAnimator and KnightVisualInput, so the heavy plugs into PlayerAttack exactly like a knight.
/// It finds the Heavy folder by itself, so it works wherever you put it.
/// Existing clips / controllers / prefabs are never overwritten; to rebuild, delete <Heavy folder>/Animations and /Prefabs.
/// </summary>
public static class HeavySetup
{
    // ---- tweak these -------------------------------------------------------
    const int PixelsPerUnit = 32;
    const float FeetPivotY = 0.09375f;          // feet are 6px above the bottom of the 64px frame
    // clip name, filename key, frames per second, loops?
    static readonly (string clip, string key, float fps, bool loop)[] Clips =
    {
        ("Idle",   "idle",   5f,  true),
        ("Swing",  "swing",  12f, false),
        ("Shield", "shield", 10f, false),   // last frame holds while the state is active
    };
    // ------------------------------------------------------------------------

    static string root = "Assets/Art/Heavy";   // filled in by FindRoot()

    [MenuItem("Tools/Heavy/Build Heavy Soldier")]
    public static void BuildAll()
    {
        AssetDatabase.Refresh();
        if (!FindRoot()) return;

        foreach (string team in new[] { "Blue", "Red" })
            BuildTeam(team);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Heavy: finished. Prefabs are in " + root + "/Prefabs");
    }

    // The blue idle frames live in <root>/Sprites/Blue/, so find one and walk up three levels.
    static bool FindRoot()
    {
        foreach (string guid in AssetDatabase.FindAssets("heavy_blue_idle_00"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (!p.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
            if (Path.GetFileNameWithoutExtension(p) != "heavy_blue_idle_00") continue;

            string teamDir = Path.GetDirectoryName(p).Replace('\\', '/');       // <root>/Sprites/Blue
            string spritesDir = Path.GetDirectoryName(teamDir).Replace('\\', '/');
            root = Path.GetDirectoryName(spritesDir).Replace('\\', '/');
            Debug.Log("Heavy: using the folder " + root);
            return true;
        }

        Debug.LogError("Heavy: couldn't find heavy_blue_idle_00.png anywhere in the project. " +
                       "Check that the Heavy folder was copied in with its Sprites subfolders.");
        return false;
    }

    static void BuildTeam(string team)
    {
        string lower = team.ToLower();
        string spriteDir = $"{root}/Sprites/{team}";
        string animDir = $"{root}/Animations/{team}";
        string prefabDir = $"{root}/Prefabs";
        EnsureFolder(animDir);
        EnsureFolder(prefabDir);

        Vector2 feet = new Vector2(0.5f, FeetPivotY);
        var clips = new Dictionary<string, AnimationClip>();
        Sprite previewSprite = null;

        foreach (var c in Clips)
        {
            Sprite[] sprites = LoadSprites(spriteDir, $"heavy_{lower}_{c.key}_", feet);
            if (sprites.Length == 0)
            {
                Debug.LogError($"Heavy: expected heavy_{lower}_{c.key}_*.png in {spriteDir}, but found none.");
                return;
            }
            if (c.key == "idle") previewSprite = sprites[0];

            string clipPath = $"{animDir}/Heavy{team}_{c.clip}.anim";
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null) clip = MakeClip(clipPath, sprites, c.fps, c.loop);
            clips[c.clip] = clip;
        }

        string controllerPath = $"{animDir}/Heavy{team}.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if (controller == null) controller = MakeController(controllerPath, clips);

        string prefabPath = $"{prefabDir}/Heavy{team}.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null) return;

        var go = new GameObject($"Heavy{team}");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = previewSprite;
        sr.sortingOrder = 10;

        var animator = go.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        go.AddComponent<KnightAnimator>();

        var input = go.AddComponent<KnightVisualInput>();
        input.playerOne = team == "Blue";              // Blue = P1 (shield key Y), Red = P2 (shield key .)
        input.artworkFacesRight = team == "Blue";      // red is drawn facing left

        PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        UnityEngine.Object.DestroyImmediate(go);
    }

    // ---- sprites -----------------------------------------------------------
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

        AnimatorStateTransition toSwing = idle.AddTransition(swing);
        toSwing.hasExitTime = false;
        toSwing.duration = 0f;
        toSwing.AddCondition(AnimatorConditionMode.If, 0, "Swing");

        AnimatorStateTransition swingDone = swing.AddTransition(idle);
        swingDone.hasExitTime = true;
        swingDone.exitTime = 1f;
        swingDone.duration = 0f;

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

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
#endif
