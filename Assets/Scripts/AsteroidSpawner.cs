using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    public static AsteroidSpawner Instance;

    public GameObject[] bigAsteroids;
    public GameObject[] mediumAsteroids;
    public GameObject[] smallAsteroids;


    public float spawnRate = 2.0f;
    public float spawnDistance = 10f;

    private float nextSpawnTime;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnRandomAsteroid();
            nextSpawnTime = Time.time + spawnRate;
        }
    }

    void SpawnRandomAsteroid()
    {
        int size = Random.Range(0, 3); 
        GameObject prefab = null;

        if (size == 0) prefab = GetRandomPrefab(bigAsteroids);
        else if (size == 1) prefab = GetRandomPrefab(mediumAsteroids);
        else prefab = GetRandomPrefab(smallAsteroids);

        if (prefab != null)
        {
            Vector2 spawnPos = Random.insideUnitCircle.normalized * spawnDistance;
            Instantiate(prefab, spawnPos, Quaternion.identity);
        }
    }

    public GameObject GetRandomPrefab(GameObject[] prefabs)
    {
        if (prefabs.Length == 0) return null;
        return prefabs[Random.Range(0, prefabs.Length)];
    }
}
