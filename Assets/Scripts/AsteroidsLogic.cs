using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AsteroidsLogic : MonoBehaviour
{
    public enum AsteroidSize { Big, Medium, Small }
    public AsteroidSize size = AsteroidSize.Big;

    public float minSpeed = 1f;
    public float maxSpeed = 3f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        SetRandomVelocity();
    }

    void SetRandomVelocity()
    {
        if (rb != null)
        {
            Vector2 direction = Random.insideUnitCircle.normalized;
            float speed = Random.Range(minSpeed, maxSpeed);
            rb.velocity = direction * speed;
        }
    }

    void Update()
    {
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollision(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleCollision(other.gameObject);
    }

    private void HandleCollision(GameObject other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.LoseLife();
            }
            SplitAndDestroy();
        }
        else if (other.CompareTag("Bullet"))
        {
            Destroy(other);
            
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(20);
            }

            SplitAndDestroy();
        }
    }

    void SplitAndDestroy()
    {
        if (size == AsteroidSize.Small)
        {
            Destroy(gameObject);
            return;
        }
        GameObject[] nextStagePrefabs = null;
        if (size == AsteroidSize.Big)
        {
            nextStagePrefabs = AsteroidSpawner.Instance.mediumAsteroids;
        }
        else if (size == AsteroidSize.Medium)
        {
            nextStagePrefabs = AsteroidSpawner.Instance.smallAsteroids;
        }

        if (nextStagePrefabs != null && AsteroidSpawner.Instance != null)
        {
            for (int i = 0; i < 2; i++)
            {
                GameObject prefab = AsteroidSpawner.Instance.GetRandomPrefab(nextStagePrefabs);
                if (prefab != null)
                {
                    Instantiate(prefab, transform.position, Quaternion.identity);
                }
            }
        }

        Destroy(gameObject);
    }
}
