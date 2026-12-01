using System.Collections.Generic;
using UnityEngine;

public class BoardSpawner : MonoBehaviour
{
    [Header("Prefaby z folderu Assets")]
    [SerializeField] private GameObject applePrefab;
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private Transform player;

    [Header("Zasięg od środka planszy (BoardSpawner)")]
    [SerializeField] private float spawnRangeX = 17.3287f;
    [SerializeField] private float spawnRangeZ = 8.929008f;
    [SerializeField] private float edgeMargin = 1f;

    [Header("Liczby")]
    [SerializeField] private int appleCount = 30;
    [SerializeField] private int obstacleCount = 10;
    [SerializeField] private int attemptsPerObject = 500;

    [Header("Minimalne odstępy między środkami obiektów")]
    [SerializeField] private float appleToAppleDistance = 1.2f;
    [SerializeField] private float obstacleToObstacleDistance = 2.5f;
    [SerializeField] private float appleToObstacleDistance = 1.5f;
    [SerializeField] private float playerClearance = 1.5f;

    [Header("Wysokość względem BoardSpawner")]
    [SerializeField] private float appleYOffset = 0.03f;
    [SerializeField] private float obstacleYOffset = 0.3f;

    private readonly List<Vector2> applePositions = new List<Vector2>();
    private readonly List<Vector2> obstaclePositions = new List<Vector2>();

    private Transform spawnedObjects;
    private int collectedAppleCount;

    private void Start()
    {
        if (applePrefab == null || obstaclePrefab == null)
        {
            Debug.LogError(
                "BoardSpawner: przypisz Apple Prefab i Obstacle Prefab w Inspectorze."
            );
            return;
        }

        GameObject container = new GameObject("SpawnedObjects");
        spawnedObjects = container.transform;

        SpawnObstacles();
        SpawnApples();

        Debug.Log(
            $"Utworzono {obstaclePositions.Count} murków i {applePositions.Count} jabłek."
        );
    }

    private void SpawnObstacles()
    {
        for (int i = 0; i < obstacleCount; i++)
        {
            bool placed = false;

            for (int attempt = 0; attempt < attemptsPerObject; attempt++)
            {
                Vector2 point = GetRandomPoint();

                if (IsTooCloseToPlayer(point))
                    continue;

                if (IsTooClose(
                    point,
                    obstaclePositions,
                    obstacleToObstacleDistance
                ))
                    continue;

                Vector3 worldPosition = new Vector3(
                    point.x,
                    transform.position.y + obstacleYOffset,
                    point.y
                );

                Instantiate(
                    obstaclePrefab,
                    worldPosition,
                    obstaclePrefab.transform.rotation,
                    spawnedObjects
                );

                obstaclePositions.Add(point);
                placed = true;
                break;
            }

            if (!placed)
            {
                Debug.LogWarning(
                    $"Nie udało się umieścić murku nr {i + 1}. " +
                    "Zmniejsz odstępy albo zwiększ zasięg spawnowania."
                );
            }
        }
    }

    private void SpawnApples()
    {
        for (int i = 0; i < appleCount; i++)
        {
            bool placed = false;

            for (int attempt = 0; attempt < attemptsPerObject; attempt++)
            {
                Vector2 point = GetRandomPoint();

                if (IsTooCloseToPlayer(point))
                    continue;

                if (IsTooClose(point, applePositions, appleToAppleDistance))
                    continue;

                if (IsTooClose(
                    point,
                    obstaclePositions,
                    appleToObstacleDistance
                ))
                    continue;

                Vector3 worldPosition = new Vector3(
                    point.x,
                    transform.position.y + appleYOffset,
                    point.y
                );

                GameObject apple = Instantiate(
                    applePrefab,
                    worldPosition,
                    applePrefab.transform.rotation,
                    spawnedObjects
                );

                AppleCollectible collectible =
                    apple.GetComponent<AppleCollectible>();

                if (collectible != null)
                    collectible.boardSpawner = this;
                else
                    Debug.LogWarning(
                        "Prefab jabłka nie ma skryptu AppleCollectible."
                    );

                applePositions.Add(point);
                placed = true;
                break;
            }

            if (!placed)
            {
                Debug.LogWarning(
                    $"Nie udało się umieścić jabłka nr {i + 1}. " +
                    "Zmniejsz odstępy albo zwiększ zasięg spawnowania."
                );
            }
        }
    }

    private Vector2 GetRandomPoint()
    {
        // Losowanie w lokalnym prostokącie wokół BoardSpawner,
        // potem przeliczenie punktu na współrzędne świata.
        float localX = Random.Range(
            -spawnRangeX + edgeMargin,
            spawnRangeX - edgeMargin
        );

        float localZ = Random.Range(
            -spawnRangeZ + edgeMargin,
            spawnRangeZ - edgeMargin
        );

        Vector3 worldPoint = transform.TransformPoint(
            new Vector3(localX, 0f, localZ)
        );

        return new Vector2(worldPoint.x, worldPoint.z);
    }

    private bool IsTooCloseToPlayer(Vector2 point)
    {
        if (player == null)
            return false;

        Vector2 playerPoint = new Vector2(
            player.position.x,
            player.position.z
        );

        return Vector2.Distance(point, playerPoint) < playerClearance;
    }

    private bool IsTooClose(
        Vector2 point,
        List<Vector2> otherPositions,
        float minimumDistance
    )
    {
        foreach (Vector2 otherPoint in otherPositions)
        {
            if (Vector2.Distance(point, otherPoint) < minimumDistance)
                return true;
        }

        return false;
    }

    public void RegisterAppleCollected()
    {
        collectedAppleCount++;

        if (GameManager.Instance != null)
            GameManager.Instance.AppleCollected();

        Debug.Log(
            $"Zebrano jabłko: {collectedAppleCount}/{applePositions.Count}"
        );
    }
}
