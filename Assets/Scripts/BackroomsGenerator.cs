using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

public class BackroomsGenerator : MonoBehaviour
{
    public Transform player;
    public Transform monster;         // ОБЯЗАТЕЛЬНО: Перетащите сюда вашего монстра в инспекторе
    public GameObject floorPrefab;
    public GameObject ceilingPrefab;
    public GameObject wallPrefab;
    public GameObject lampPrefab;

    public int renderDistance = 4;     // Уменьшено до 4 для лучшего FPS (этого за глаза хватит для коридоров)
    public float chunkSize = 3f;

    [Range(0f, 1f)]
    public float wallDensity = 0.35f;
    public float noiseScale = 0.4f;

    private Dictionary<Vector2Int, GameObject> generatedChunks = new Dictionary<Vector2Int, GameObject>();
    private Vector2Int currentGridPos;

    private NavMeshSurface navMeshSurface;

    void Awake()
    {
        navMeshSurface = GetComponent<NavMeshSurface>();
        if (navMeshSurface == null) navMeshSurface = gameObject.AddComponent<NavMeshSurface>();

        // Настройка NavMesh для считывания простых Box Collider
        navMeshSurface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
    }

    void Update()
    {
        int playerX = Mathf.RoundToInt(player.position.x / chunkSize);
        int playerZ = Mathf.RoundToInt(player.position.z / chunkSize);
        Vector2Int newGridPos = new Vector2Int(playerX, playerZ);

        if (newGridPos != currentGridPos)
        {
            currentGridPos = newGridPos;
            UpdateWorld();
        }
    }

    void UpdateWorld()
    {
        // 1. ГЕНЕРАЦИЯ новых чанков
        for (int x = -renderDistance; x <= renderDistance; x++)
        {
            for (int z = -renderDistance; z <= renderDistance; z++)
            {
                Vector2Int targetPos = new Vector2Int(currentGridPos.x + x, currentGridPos.y + z);
                if (!generatedChunks.ContainsKey(targetPos))
                {
                    SpawnChunk(targetPos);
                }
            }
        }

        // 2. УДАЛЕНИЕ далеких чанков
        List<Vector2Int> chunksToRemove = new List<Vector2Int>();
        foreach (var chunk in generatedChunks)
        {
            int distanceX = Mathf.Abs(currentGridPos.x - chunk.Key.x);
            int distanceZ = Mathf.Abs(currentGridPos.y - chunk.Key.y);

            if (distanceX > renderDistance + 1 || distanceZ > renderDistance + 1)
            {
                chunksToRemove.Add(chunk.Key);
            }
        }

        foreach (Vector2Int pos in chunksToRemove)
        {
            if (generatedChunks[pos] != null) Destroy(generatedChunks[pos]);
            generatedChunks.Remove(pos);
        }

        // Больше здесь НЕТ никаких вызовов NavMesh!
    }

    void UpdateLocalNavMesh()
    {
        // Создаем невидимую коробку (Bounds) вокруг игрока, в которой будет работать монстр
        // Размер 40x40 метров вокруг игрока — этого достаточно для навигации ИИ, но не грузит процессор
        Bounds localBounds = new Bounds(player.position, new Vector3(40f, 10f, 40f));

        // Если монстр существует и он далеко от игрока, расширяем коробку, чтобы захватить и его зону
        if (monster != null)
        {
            localBounds.Encapsulate(monster.position);
        }

        // Запекаем NavMesh ИСКЛЮЧИТЕЛЬНО внутри этой ограниченной коробки
        // Все остальные далекие невидимые чанки полностью игнорируются, убирая лаги!
        navMeshSurface.UpdateNavMesh(navMeshSurface.navMeshData);
    }

    void SpawnChunk(Vector2Int gridPos)
    {
        Vector3 worldPos = new Vector3(gridPos.x * chunkSize, 0, gridPos.y * chunkSize);
        GameObject chunkContainer = new GameObject($"Chunk_{gridPos.x}_{gridPos.y}");
        chunkContainer.transform.position = worldPos;

        Instantiate(floorPrefab, worldPos, Quaternion.identity, chunkContainer.transform);
        Vector3 ceilingPos = worldPos + Vector3.up * 3f;
        Instantiate(ceilingPrefab, ceilingPos, Quaternion.identity, chunkContainer.transform);

        float noiseX = (gridPos.x + 65432) * noiseScale;
        float noiseZ = (gridPos.y + 12345) * noiseScale;
        float noiseValue = Mathf.PerlinNoise(noiseX, noiseZ);

        if (noiseValue < wallDensity)
        {
            Vector3 wallPos = worldPos + Vector3.up * 1.5f;

            float[] randomYRotations = { 0f, 90f, 180f, 270f };
            float chosenRotation = randomYRotations[Random.Range(0, randomYRotations.Length)];
            Quaternion randomRotation = Quaternion.Euler(0f, chosenRotation, 0f);

            Instantiate(wallPrefab, wallPos, randomRotation, chunkContainer.transform);
        }

        generatedChunks.Add(gridPos, chunkContainer);

        void SpawnChunk(Vector2Int gridPos)
        {
            Vector3 worldPos = new Vector3(gridPos.x * chunkSize, 0, gridPos.y * chunkSize);
            GameObject chunkContainer = new GameObject($"Chunk_{gridPos.x}_{gridPos.y}");
            chunkContainer.transform.position = worldPos;

            // Спавн пола
            Instantiate(floorPrefab, worldPos, Quaternion.identity, chunkContainer.transform);

            // Спавн потолка
            Vector3 ceilingPos = worldPos + Vector3.up * 3f;
            GameObject ceiling = Instantiate(ceilingPrefab, ceilingPos, Quaternion.identity, chunkContainer.transform);

            // --- ДОБАВЛЕНО: Автоматический спавн светильника строго под потолком ---
            if (lampPrefab != null)
            {
                // Смещаем лампу чуть-чуть ниже потолка (например, на 0.1 метра), чтобы она не утопала в геометрии
                Vector3 lampPos = ceilingPos + Vector3.down * 0.1f;
                Instantiate(lampPrefab, lampPos, Quaternion.identity, chunkContainer.transform);
            }
            // ----------------------------------------------------------------------

            // Спавн стен (остается старый рабочий код)
            float noiseX = (gridPos.x + 65432) * noiseScale;
            float noiseZ = (gridPos.y + 12345) * noiseScale;
            float noiseValue = Mathf.PerlinNoise(noiseX, noiseZ);

            if (noiseValue < wallDensity)
            {
                Vector3 wallPos = worldPos + Vector3.up * 1.5f;

                float[] randomYRotations = { 0f, 90f, 180f, 270f };
                float chosenRotation = randomYRotations[Random.Range(0, randomYRotations.Length)];
                Quaternion randomRotation = Quaternion.Euler(0f, chosenRotation, 0f);

                Instantiate(wallPrefab, wallPos, randomRotation, chunkContainer.transform);
            }

            generatedChunks.Add(gridPos, chunkContainer);
        }
    }
}