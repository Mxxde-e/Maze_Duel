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

        if (chest.closedFrames.Length > 0) sr.sprite = chest.closedFrames[0];

        PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        UnityEngine.Object.DestroyImmediate(go);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Pickups: built " + prefabPath);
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
