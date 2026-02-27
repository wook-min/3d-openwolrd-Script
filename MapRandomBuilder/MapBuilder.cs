using UnityEngine;
using System.Collections.Generic;
using static MapBuilder;

public class MapBuilder : MonoBehaviour
{
    public Vector3Int gridSize = new Vector3Int(15, 1, 15);
    public Vector3 mapSize = new Vector3(20, 5, 20);

    public GameObject groundPlanePrefab;
    public List<GameObject> bushPrefabs;
    public List<GameObject> rockPrefabs;
    public List<GameObject> treePrefabs;

    public GameObject hiddenEntrancePrefab;
    public GameObject puzzleMarkerPrefab;
    public GameObject dungeonPrefab;

    public int bushCount = 3;
    public int rockCount = 2;
    public int TreeCount = 3;

    public PuzzleType mainPuzzleType = PuzzleType.Bomb;

    public enum PuzzleType { Bow, Bomb, Hook, Water }

    public List<PuzzlePoint> puzzlePoints = new();
    public List<Vector3Int> hiddenEntrances = new();

    [ContextMenu("Build Region")]
    public void Build()
    {
        puzzlePoints.Clear();
        hiddenEntrances.Clear();

        List<Vector3Int> allCells = new();
        for (int x = 0; x < gridSize.x; x++)
            for (int z = 0; z < gridSize.z; z++)
            {
                Vector3Int mapPos = new(x, 0, z);
                Vector3 worldPos = new Vector3(x * mapSize.x, 0, z * mapSize.z);

                var mapRoot = new GameObject($"Map_{x}_{z}");
                mapRoot.transform.position = worldPos;

                Instantiate(groundPlanePrefab, worldPos, Quaternion.identity, mapRoot.transform);

                if (x == gridSize.x / 2 && z == gridSize.z / 2)
                {
                    Instantiate(dungeonPrefab, worldPos + Vector3.up * 0.5f, Quaternion.identity, mapRoot.transform);
                }

                PlaceRandomProps(bushPrefabs, bushCount, mapRoot.transform, worldPos);
                PlaceRandomProps(rockPrefabs, rockCount, mapRoot.transform, worldPos);
                PlaceRandomProps(treePrefabs, TreeCount, mapRoot.transform, worldPos);

                allCells.Add(mapPos);
            }

        HashSet<Vector3Int> used = new();

        AddRandomPuzzle(mainPuzzleType, 10, allCells, used);

        foreach (PuzzleType type in System.Enum.GetValues(typeof(PuzzleType)))
        {
            if (type == mainPuzzleType) continue;
            AddRandomPuzzle(type, 3, allCells, used);
        }

        int hiddenCount = Random.Range(2, 5);
        for (int i = 0; i < hiddenCount; i++)
        {
            Vector3Int pos;
            do
            {
                pos = allCells[Random.Range(0, allCells.Count)];
            } while (used.Contains(pos));
            used.Add(pos);
            hiddenEntrances.Add(pos);
        }
    }

    void PlaceRandomProps(List<GameObject> prefabs, int count, Transform parent, Vector3 worldOrigin)
    {
        for (int i = 0; i < count; i++)
        {
            var prefab = prefabs[Random.Range(0, prefabs.Count)];
            Vector3 localPos = new Vector3(Random.Range(1f, mapSize.x - 1f), 0f, Random.Range(1f, mapSize.z - 1f));
            Instantiate(prefab, worldOrigin + localPos, Quaternion.identity, parent);
        }
    }

    void AddRandomPuzzle(PuzzleType type, int count, List<Vector3Int> pool, HashSet<Vector3Int> used)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3Int candidate;
            do
            {
                candidate = pool[Random.Range(0, pool.Count)];
            } while (used.Contains(candidate));
            used.Add(candidate);
            puzzlePoints.Add(new PuzzlePoint { type = type, mapPos = candidate });
        }
    }

    void OnDrawGizmos()
    {
        if (puzzlePoints != null)
        {
            foreach (var point in puzzlePoints)
            {
                Gizmos.color = GetPuzzleColor(point.type);
                Gizmos.DrawSphere(GetWorldCenter(point.mapPos), 1f);
            }
        }

        if (hiddenEntrances != null)
        {
            foreach (var hidden in hiddenEntrances)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawCube(GetWorldCenter(hidden), Vector3.one * 2f);
            }
        }
    }

    Vector3 GetWorldCenter(Vector3Int cell)
    {
        return new Vector3(
            (cell.x + 0.5f) * mapSize.x,
            1f,
            (cell.z + 0.5f) * mapSize.z
        );
    }

    Color GetPuzzleColor(PuzzleType type)
    {
        return type switch
        {
            PuzzleType.Bow => Color.red,
            PuzzleType.Bomb => Color.yellow,
            PuzzleType.Hook => Color.cyan,
            PuzzleType.Water => Color.blue,
            _ => Color.white
        };
    }
}

[System.Serializable]
public class PuzzlePoint
{
    public PuzzleType type;
    public Vector3Int mapPos;
}