using System.Collections.Generic;
using UnityEngine;

public class RandomSpikeTraps : MonoBehaviour
{
    [SerializeField] private SpikeTrap trapPrefab;
    [SerializeField] private Vector3[] candidatePositions;
    [SerializeField] private int trapCount = 4;
    [SerializeField] private float minimumSpacing = 3f;
    private void Start()
    {
        var available = new List<Vector3>(candidatePositions);
        var fixedTraps = UnityEngine.Object.FindObjectsByType<SpikeTrap>(FindObjectsSortMode.None);
        available.RemoveAll(p => System.Array.Exists(fixedTraps,
            trap => Vector3.Distance(p, trap.transform.position) < minimumSpacing));
        for (int i = 0; i < trapCount && available.Count > 0; i++)
        {
            int index = Random.Range(0, available.Count);
            Vector3 position = available[index];
            Instantiate(trapPrefab, position, Quaternion.identity, transform);
            available.RemoveAll(p => Vector3.Distance(p, position) < minimumSpacing);
        }
    }
}
