using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class SpawnManager : NetworkBehaviour
{
    [SerializeField] private Transform spawnZone;

    private readonly HashSet<Transform> occupiedPoints = new HashSet<Transform>();

    public Vector3 GetSpawnPosition()
    {
        if (!IsServer || spawnZone == null)
            return Vector3.zero;

        List<Transform> availablePoints = new List<Transform>();

        foreach (Transform point in spawnZone)
        {
            if (!occupiedPoints.Contains(point))
                availablePoints.Add(point);
        }

        if (availablePoints.Count == 0)
        {
            Debug.LogWarning("No hay puntos de spawn libres.");
            return spawnZone.position;
        }

        Transform selectedPoint = availablePoints[Random.Range(0, availablePoints.Count)];

        occupiedPoints.Add(selectedPoint);

        return selectedPoint.position;
    }
}
