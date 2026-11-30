using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Puts a few chests on random floor spots of the ACTIVE arena when the match starts.
///
/// How it finds spots (so you don't have to mark any by hand):
///   - only the active map's "Floor" tilemap counts (inactive maps are SetActive(false), so they are skipped)
///   - a spot is rejected if a solid collider is there (walls, crates), or it is near a spike trap,
///     a prop / torch, a player's spawn, the duel crest in the middle, or another chest
///
/// It waits until gameplay is switched on (after the arena choice is final), so the map the players picked,
/// or the random one chosen for this round, is the one that gets chests.
/// Scene setup: an empty GameObject with this component and the Chest prefab assigned.
/// </summary>
public class ChestSpawner : MonoBehaviour
{
    [SerializeField] private Chest chestPrefab;
    [SerializeField] private int minChests = 2;
    [SerializeField] private int maxChests = 4;

    [Header("Where chests may appear")]
    [SerializeField] private string floorTilemapName = "Floor";
    [SerializeField] private float minDistanceFromPlayers = 4f;
    [SerializeField] private float centerClearRadius = 2.5f;     // keeps the duel crest in the middle clear
    [SerializeField] private float minSpacingBetweenChests = 5f;
    [SerializeField] private float trapClearance = 1.5f;
    [SerializeField] private float propClearance = 0.8f;
    [SerializeField] private float clearRadius = 0.45f;          // no solid collider within this radius of the chest
    [SerializeField] private string[] avoidChildrenOf = { "Props", "Torches" };

    private PlayerMovement[] players;
    private readonly List<Chest> spawned = new List<Chest>();
    private readonly List<Vector2> spots = new List<Vector2>();
    private bool done;
    private bool sawDisabled;

    private void Start()
    {
        players = FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None);
    }

    private void Update()
    {
        if (done || players == null || players.Length == 0) return;

        // MazeRoundManager keeps players disabled until the match begins (after the arena is final),
        // so the first switch to "enabled" is the moment to place chests.
        if (!players[0].MovementEnabled)
        {
            sawDisabled = true;
            return;
        }
        if (sawDisabled || Time.timeSinceLevelLoad > 2f)
        {
            done = true;
            SpawnChests();
        }
    }

    public void SpawnChests()
    {
        if (chestPrefab == null)
        {
            Debug.LogWarning("ChestSpawner: no Chest prefab assigned.", this);
            return;
        }

        ClearChests();

        List<Vector2> candidates = CollectCandidates(out int floorCells);
        int candidateCount = candidates.Count;

        int chestCount = Random.Range(minChests, maxChests + 1);
        int placed = 0;
        while (placed < chestCount && candidates.Count > 0)
        {
            int i = Random.Range(0, candidates.Count);
            Vector2 spot = candidates[i];
            candidates.RemoveAt(i);

            if (TooCloseToAnotherChest(spot)) continue;

            // the chest's pivot is at its bottom, so drop it a little to sit centred in the tile
            Chest chest = Instantiate(chestPrefab, spot + new Vector2(0f, -0.35f), Quaternion.identity, transform);
            spawned.Add(chest);
            spots.Add(spot);
            placed++;
        }

        Debug.Log($"ChestSpawner: placed {placed} of {chestCount} chests ({floorCells} floor cells, {candidateCount} valid spots).");
        if (placed == 0)
            Debug.LogWarning("ChestSpawner: no valid spot found. Check the floor tilemap name, or lower the clearance values.", this);
    }

    public void ClearChests()
    {
        foreach (Chest c in spawned)
            if (c != null) Destroy(c.gameObject);
        spawned.Clear();
        spots.Clear();
    }

    private List<Vector2> CollectCandidates(out int floorCellCount)
    {
        var result = new List<Vector2>();
        floorCellCount = 0;

        SpikeTrap[] traps = FindObjectsByType<SpikeTrap>(FindObjectsSortMode.None);
        List<Vector2> propPoints = CollectPropPoints();

        bool hasCenter = players != null && players.Length >= 2;
        Vector2 center = hasCenter ? ((Vector2)players[0].transform.position + (Vector2)players[1].transform.position) * 0.5f : Vector2.zero;

        // Active objects only, so only the map in play contributes a Floor tilemap.
        foreach (Tilemap map in FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
        {
            if (map.name != floorTilemapName) continue;

            foreach (Vector3Int cell in map.cellBounds.allPositionsWithin)
            {
                if (!map.HasTile(cell)) continue;
                floorCellCount++;

                Vector2 p = map.GetCellCenterWorld(cell);
                if (IsGoodSpot(p, traps, propPoints, hasCenter, center)) result.Add(p);
            }
        }
        return result;
    }

    private bool IsGoodSpot(Vector2 p, SpikeTrap[] traps, List<Vector2> propPoints, bool hasCenter, Vector2 center)
    {
        foreach (PlayerMovement player in players)
            if (Vector2.Distance(p, player.transform.position) < minDistanceFromPlayers) return false;

        if (hasCenter && Vector2.Distance(p, center) < centerClearRadius) return false;

        foreach (SpikeTrap trap in traps)
            if (Vector2.Distance(p, trap.transform.position) < trapClearance) return false;

        foreach (Vector2 prop in propPoints)
            if (Vector2.Distance(p, prop) < propClearance) return false;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(p, clearRadius))
        {
            if (!hit.isTrigger) return false;                           // wall, crate, player...
            if (hit.GetComponentInParent<SpikeTrap>() != null) return false;
        }
        return true;
    }

    private bool TooCloseToAnotherChest(Vector2 p)
    {
        foreach (Vector2 other in spots)
            if (Vector2.Distance(p, other) < minSpacingBetweenChests) return true;
        return false;
    }

    // Positions of everything under the active "Props" / "Torches" objects.
    private List<Vector2> CollectPropPoints()
    {
        var points = new List<Vector2>();
        if (avoidChildrenOf == null) return points;

        foreach (Transform t in FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            if (System.Array.IndexOf(avoidChildrenOf, t.name) < 0) continue;
            foreach (Transform child in t.GetComponentsInChildren<Transform>())
                if (child != t) points.Add(child.position);
        }
        return points;
    }
}