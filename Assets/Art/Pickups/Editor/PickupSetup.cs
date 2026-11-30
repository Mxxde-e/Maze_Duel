#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Menu: Tools > Pickups > Build Chest Prefab
/// Builds Chest.prefab (SpriteRenderer, trigger BoxCollider2D, Chest script) and fills in all of its sprite
/// frames (chest, powerup icons, heal burst, shield bubble) from the Pickups folder.
/// It also runs the sprite import fix first, so you don't need to do that separately.
/// An existing Chest.prefab is never overwritten; delete it to rebuild.
/// </summary>
public static class PickupSetup
{
    [MenuItem("Tools/Pickups/Build Chest Prefab")]
    public static void BuildChestPrefab()
    {
        PickupSpriteSetup.FixImportSettings();   // makes every PNG a crisp, correctly pivoted Sprite

        string root = FindRoot();
        if (root == null)
        {
            Debug.LogError("Pickups: couldn't find chest_closed_00.png anywhere in the project. " +
                           "Check that the Pickups folder was copied in with its Sprites subfolders.");
            return;
        }

        EnsureFolder(root + "/Prefabs");
        string prefabPath = root + "/Prefabs/Chest.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
        {
            Debug.Log("Pickups: " + prefabPath + " already exists. Delete it first if you want to rebuild it.");
            return;
        }

        var go = new GameObject("Chest");
        var sr = go.AddComponent<SpriteRenderer>();

        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;                       // walking into it opens it; it never blocks a corridor
        box.size = new Vector2(0.9f, 0.8f);
        box.offset = new Vector2(0f, 0.4f);         // the chest's pivot is at its bottom

        var chest = go.AddComponent<Chest>();
        chest.closedFrames = Load(root + "/Sprites/Chest", "chest_closed_");
        chest.openFrames = Load(root + "/Sprites/Chest", "chest_open_");
        chest.healIconFrames = Load(root + "/Sprites/Powerups", "powerup_heal_");
        chest.shieldIconFrames = Load(root + "/Sprites/Powerups", "powerup_shield_");
        chest.healBurstFrames = Load(root + "/Sprites/Effects", "heal_burst_");
        chest.shieldBubbleFrames = Load(root + "/Sprites/Effects", "shield_bubble_");
        chest.speedIconFrames = Load(root + "/Sprites/Powerups", "powerup_speed_");
        chest.speedAuraFrames = Load(root + "/Sprites/Effects", "speed_aura_");
        chest.speedSound = FindClip("speed_up");

        if (chest.closedFrames.Length > 0) sr.sprite = chest.closedFrames[0];

        PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        UnityEngine.Object.DestroyImmediate(go);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Pickups: built " + prefabPath);
    }

    /// <summary>
    /// Menu: Tools > Pickups > Add Speed Boost To Chest Prefab
    /// Upgrades the Chest.prefab you already have, in place: fills in the speed frames, adds Speed to the list of
    /// powerups, and assigns speed_up.wav if it is in the project. Everything else on the prefab (your sounds,
    /// settings, and the ChestSpawner's reference to it) is left exactly as it is.
    /// </summary>
    [MenuItem("Tools/Pickups/Add Speed Boost To Chest Prefab")]
    public static void AddSpeedToChestPrefab()
    {
        PickupSpriteSetup.FixImportSettings();   // the new speed PNGs need the sprite import settings too

        string root = FindRoot();
        if (root == null)
        {
            Debug.LogError("Pickups: couldn't find chest_closed_00.png anywhere in the project.");
            return;
        }

        string prefabPath = root + "/Prefabs/Chest.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
        {
            Debug.LogError("Pickups: no Chest.prefab at " + prefabPath + ". Run Tools > Pickups > Build Chest Prefab first.");
            return;
        }

        Sprite[] speedIcons = Load(root + "/Sprites/Powerups", "powerup_speed_");
        Sprite[] speedAura = Load(root + "/Sprites/Effects", "speed_aura_");
        if (speedIcons.Length == 0 || speedAura.Length == 0)
        {
            Debug.LogError("Pickups: couldn't find the powerup_speed_* and speed_aura_* PNGs. " +
                           "Copy them into Sprites/Powerups and Sprites/Effects first.");
            return;
        }

        GameObject contents = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            var chest = contents.GetComponent<Chest>();
            chest.speedIconFrames = speedIcons;
            chest.speedAuraFrames = speedAura;
            if (chest.speedSound == null) chest.speedSound = FindClip("speed_up");

            if (!chest.possiblePowerups.Contains(PowerupType.Speed))
                chest.possiblePowerups = chest.possiblePowerups.Concat(new[] { PowerupType.Speed }).ToArray();

            PrefabUtility.SaveAsPrefabAsset(contents, prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(contents);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Pickups: speed boost added to " + prefabPath);
    }

    static AudioClip FindClip(string name)
    {
        foreach (string guid in AssetDatabase.FindAssets(name + " t:AudioClip"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (Path.GetFileNameWithoutExtension(p) == name) return AssetDatabase.LoadAssetAtPath<AudioClip>(p);
        }
        return null;
    }

    // chest_closed_00.png lives in <root>/Sprites/Chest/, so walk up three levels from it.
    static string FindRoot()
    {
        foreach (string guid in AssetDatabase.FindAssets("chest_closed_00"))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            if (!p.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
            if (Path.GetFileNameWithoutExtension(p) != "chest_closed_00") continue;

            string chestDir = Path.GetDirectoryName(p).Replace('\\', '/');
            string spritesDir = Path.GetDirectoryName(chestDir).Replace('\\', '/');
            return Path.GetDirectoryName(spritesDir).Replace('\\', '/');
        }
        return null;
    }

    static Sprite[] Load(string folder, string prefix)
    {
        if (!AssetDatabase.IsValidFolder(folder)) return new Sprite[0];

        return AssetDatabase.FindAssets("t:Texture2D", new[] { folder })
            .Select(g => AssetDatabase.GUIDToAssetPath(g))
            .Where(p => p.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                        && Path.GetFileName(p).StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .Distinct()
            .OrderBy(p => p, StringComparer.Ordinal)          // zero-padded names: _00, _01, ...
            .Select(p => AssetDatabase.LoadAssetAtPath<Sprite>(p))
            .Where(s => s != null)
            .ToArray();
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