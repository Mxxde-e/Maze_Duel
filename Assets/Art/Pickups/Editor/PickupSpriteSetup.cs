#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Menu: Tools > Pickups > Fix Sprite Import Settings
/// Sets every chest / powerup / effect PNG to a Sprite with crisp pixels (Point filter, no compression),
/// 32 pixels per unit, and the right pivot:
///   Chest    - bottom centre (the chest sits on the floor point you place it at)
///   Powerups - centre
///   Effects  - at the feet line, exactly like the fighter sprites, so a bubble or heal burst placed at a
///              player's position lines up with the player.
/// It finds the Pickups folder by itself, so it works wherever you put it.
/// </summary>
public static class PickupSpriteSetup
{
    const int PixelsPerUnit = 32;
    const float ChestPivotY = 0.125f;     // chest bottom is 4px above the bottom of its 32px frame
    const float FeetPivotY = 0.09375f;    // feet are 6px above the bottom of the 64px effect frames

    [MenuItem("Tools/Pickups/Fix Sprite Import Settings")]
    public static void FixImportSettings()
    {
        AssetDatabase.Refresh();
        string root = FindRoot();
        if (root == null)
        {
            Debug.LogError("Pickups: couldn't find chest_closed_00.png anywhere in the project. " +
                           "Check that the Pickups folder was copied in with its Sprites subfolders.");
            return;
        }

        int count = 0;
        count += Configure(root + "/Sprites/Chest", new Vector2(0.5f, ChestPivotY));
        count += Configure(root + "/Sprites/Powerups", new Vector2(0.5f, 0.5f));
        count += Configure(root + "/Sprites/Effects", new Vector2(0.5f, FeetPivotY));

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"Pickups: set import settings on {count} sprites in {root}");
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

    static int Configure(string folder, Vector2 pivot)
    {
        if (!AssetDatabase.IsValidFolder(folder)) return 0;

        int count = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;

            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            importer.SetTextureSettings(settings);

            importer.SaveAndReimport();
            count++;
        }
        return count;
    }
}
#endif
