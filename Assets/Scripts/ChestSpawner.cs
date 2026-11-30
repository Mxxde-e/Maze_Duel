using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Spawns one chest after a short delay, then replenishes slowly during the match.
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
    [Header("Spawn pacing (seconds of active gameplay)")]
    [SerializeField, Min(0f)] private float firstChestDelay = 5f;
    [SerializeField, Min(1f)] private float minSpawnInterval = 15f;
    [SerializeField, Min(1f)] private float maxSpawnInterval = 20f;
    [SerializeField, Range(1, 3)] private int maxUnopenedChests = 3;
    [SerializeField, Min(1f)] private float uncollectedLifetime = 25f;
    [SerializeField, Min(.5f)] private float openedLifetime = 2f;
    private const float DespawnFadeSeconds = .6f;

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
    private sealed class SpawnedChest
    {
        public Chest chest;
        public Vector2 spot;
        public float age, openedAge, fadeAge;
        public bool fading;
    }
    private readonly List<SpawnedChest> spawned = new List<SpawnedChest>();
    private MazeRoundManager round;
    private bool started;
    private float untilNextSpawn;
    private Vector2 arenaCenter;

    private void Start()
    {
        players = FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None);
        round = FindAnyObjectByType<MazeRoundManager>();
    }

    private void Update()
    {
        // Neither menu time, pause time nor the winner screen advances any chest timer.
        if (round == null || !round.IsMatchRunning || players == null || players.Length == 0) return;
        TickRound(Time.deltaTime);
    }

    private void TickRound(float seconds)
    {
        if (!started)
        {
            started = true;
            untilNextSpawn = firstChestDelay;
            arenaCenter = players.Length >= 2
                ? ((Vector2)players[0].transform.position + (Vector2)players[1].transform.position) * .5f
                : Vector2.zero;
        }
        for (int i = spawned.Count - 1; i >= 0; i--)
        {
            SpawnedChest item = spawned[i];
            if (item.chest == null) { spawned.RemoveAt(i); continue; }
            item.age += seconds;
            if (item.chest.IsOpened) item.openedAge += seconds;
            if (!item.fading && (item.chest.IsOpened ? item.openedAge >= openedLifetime : item.age >= uncollectedLifetime))
                item.fading = true;
            if (!item.fading) continue;
            item.fadeAge += seconds;
            item.chest.SetDespawnProgress(item.fadeAge / DespawnFadeSeconds);
            if (item.fadeAge < DespawnFadeSeconds) continue;
            Destroy(item.chest.gameObject);
            spawned.RemoveAt(i);
        }
        untilNextSpawn -= seconds;
        if (untilNextSpawn > 0f) return;
        if (TrySpawnChest())
            untilNextSpawn = Random.Range(Mathf.Max(1f, minSpawnInterval), Mathf.Max(minSpawnInterval, maxSpawnInterval));
        else
            untilNextSpawn = 1f; // Capacity or blocked locations: retry gently, never burst-spawn.
    }

    public void SpawnChests()
    {
        // Compatibility with the old entry point: add at most one, never a batch.
        if (round != null && round.IsMatchRunning) TrySpawnChest();
    }

    private bool TrySpawnChest()
    {
        int unopened = 0;
        foreach (SpawnedChest item in spawned)
            if (item.chest != null && !item.chest.IsOpened) unopened++;
        if (unopened >= Mathf.Clamp(maxUnopenedChests, 1, 3)) return false;
        if (chestPrefab == null)
        {
            Debug.LogWarning("ChestSpawner: no Chest prefab assigned.", this);
            return false;
        }
        List<Vector2> candidates = CollectCandidates(out _);
        while (candidates.Count > 0)
        {
            int i = Random.Range(0, candidates.Count);
            Vector2 spot = candidates[i];
            candidates.RemoveAt(i);

            if (TooCloseToAnotherChest(spot)) continue;

            // the chest's pivot is at its bottom, so drop it a little to sit centred in the tile
            Chest chest = Instantiate(chestPrefab, spot + new Vector2(0f, -0.35f), Quaternion.identity, transform);
            spawned.Add(new SpawnedChest { chest = chest, spot = spot });
            return true;
        }
        return false;
    }

    public void ClearChests()
    {
        foreach (SpawnedChest item in spawned)
            if (item.chest != null) Destroy(item.chest.gameObject);
        spawned.Clear();
        started = false;
    }

    private List<Vector2> CollectCandidates(out int floorCellCount)
    {
        var result = new List<Vector2>();
        floorCellCount = 0;

        SpikeTrap[] traps = FindObjectsByType<SpikeTrap>(FindObjectsSortMode.None);
        List<Vector2> propPoints = CollectPropPoints();

        bool hasCenter = players != null && players.Length >= 2;
        Vector2 center = arenaCenter;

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
        foreach (SpawnedChest other in spawned)
            if (other.chest != null && Vector2.Distance(p, other.spot) < minSpacingBetweenChests) return true;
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
