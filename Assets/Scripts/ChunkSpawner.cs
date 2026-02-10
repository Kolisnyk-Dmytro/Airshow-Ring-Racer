using UnityEngine;
using System.Collections.Generic;

public class ChunkSpawner : MonoBehaviour
{
    public static ChunkSpawner Instance;

    public GameObject chunkAPrefab;     // основной (70%)
    public GameObject chunkBPrefab;     // редкий (30%)

    public float chunkSizeZ = 100f;     // ← ТОЧНЫЙ размер чанка по Z
    public float chunkHeight = -0.5f;   // высота

    private float nextSpawnZ = 0f;      // позиция начала следующего чанка

    public List<GameObject> chunks = new List<GameObject>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        nextSpawnZ = 0f;  // первый чанк начинается ровно с Z=0 (край)

        SpawnInitialChunks(12);  // 12 чанков вперёд
    }

    void Update()
    {
        // Рециклим чанки, которые ушли далеко назад
        while (chunks.Count > 0 && chunks[0].transform.position.z + chunkSizeZ < Camera.main.transform.position.z - 200f)
        {
            RecycleChunk(chunks[0]);
        }
    }

    void SpawnInitialChunks(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnChunk();
        }
    }

    void SpawnChunk()
    {
        Vector3 position = new Vector3(0f, chunkHeight, nextSpawnZ);

        GameObject prefab = Random.value < 0.7f ? chunkAPrefab : chunkBPrefab;
        GameObject chunkObj = Instantiate(prefab, position, Quaternion.identity);

        chunks.Add(chunkObj);

        // Следующий чанк ровно через 100 единиц (край к краю)
        nextSpawnZ += chunkSizeZ;
    }

    void RecycleChunk(GameObject chunkObj)
    {
        chunks.RemoveAt(0);

        // Перемещаем в конец цепочки
        Vector3 newPos = new Vector3(0f, chunkHeight, nextSpawnZ);

        chunkObj.transform.position = newPos;

        // Рандомный тип при рецикле
        GameObject newPrefab = Random.value < 0.7f ? chunkAPrefab : chunkBPrefab;

        chunks.Add(chunkObj);

        // Следующий за ним
        nextSpawnZ += chunkSizeZ;
    }
}