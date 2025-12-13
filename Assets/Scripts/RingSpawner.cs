using UnityEngine;
using System.Collections.Generic;

public class RingSpawner : MonoBehaviour
{
    public static RingSpawner Instance;

    public GameObject ringPrefab;
    public float startDistance = 150f;
    public float distanceBetweenRings = 80f;
    public float maxDistanceBetweenRings = 120f;
    public float movingRingChance = 0.3f;

    [Header("Rings movement")]
    public float movingRingSpeed = 0.5f;
    public float maxMovingRingSpeed = 2.0f;
    public float movingAmplitude = 20f;

    public List<GameObject> rings = new List<GameObject>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        SpawnInitialRings(10);
    }

    void Update()
    {
        while (rings.Count > 0 && rings[0].transform.position.z < Camera.main.transform.position.z - 100f)
        {
            RecycleRing(rings[0]);
        }
    }

    public void IncreaseDistance(float amount)
    {
        distanceBetweenRings = Mathf.Min(distanceBetweenRings + amount, maxDistanceBetweenRings);
    }

    public void IncreaseMovingSpeed(float amount)
    {
        movingRingSpeed = Mathf.Min(movingRingSpeed + amount, maxMovingRingSpeed);
    }

    void SpawnInitialRings(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnRingAtDistance(startDistance + i * distanceBetweenRings);
        }
    }

    void SpawnRingAtDistance(float z)
    {
        float x = Random.Range(-25f, 25f);
        float y = Random.Range(10f, 35f);

        GameObject ringObj = Instantiate(ringPrefab, new Vector3(x, y, z), Quaternion.identity);
        ringObj.transform.rotation = Quaternion.LookRotation(Vector3.back);

        Ring ringComp = ringObj.GetComponent<Ring>();
        if (ringComp != null)
        {
            ringComp.hasPassed = false;
        }

        if (Random.value < movingRingChance)
        {
            var mover = ringObj.AddComponent<MovingRing>();
            mover.amplitude = movingAmplitude;
            mover.speed = movingRingSpeed;
        }

        rings.Add(ringObj);
    }

    void RecycleRing(GameObject ringObj)
    {
        rings.RemoveAt(0);

        float newZ = (rings.Count > 0
            ? rings[rings.Count - 1].transform.position.z
            : startDistance) + distanceBetweenRings;

        float x = Random.Range(-25f, 25f);
        float y = Random.Range(10f, 35f);

        ringObj.transform.position = new Vector3(x, y, newZ);
        ringObj.transform.rotation = Quaternion.LookRotation(Vector3.back);

        Ring ringComp = ringObj.GetComponent<Ring>();
        if (ringComp != null)
        {
            ringComp.hasPassed = false;
        }

        var oldMover = ringObj.GetComponent<MovingRing>();
        if (oldMover) Destroy(oldMover);

        if (Random.value < movingRingChance)
        {
            var mover = ringObj.AddComponent<MovingRing>();
            mover.amplitude = movingAmplitude;
            mover.speed = movingRingSpeed;
        }

        rings.Add(ringObj);
    }
}