
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject[] enemyPrefabs;

    [Header("Spawn Settings")]
    public int maxEnemies = 3;
    public float spawnInterval = 2f;
    public bool spawnOnStart = true;

    [Header("Spawn Position")]
    public float navMeshSearchRadius = 3f;

    [Header("Spawn Effect")]
    public GameObject spawnEffectPrefab;
    public float effectYOffset = 0f;
    public float effectLifetime = 3f;

    private readonly List<GameObject> spawnedEnemies =
        new List<GameObject>();

    private void Start()
    {
        if (spawnOnStart)
        {
            StartCoroutine(SpawnLoop());
        }
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            // ลบ Enemy ที่ถูกทำลายแล้ว
            spawnedEnemies.RemoveAll(enemy => enemy == null);

            // Spawn เมื่อจำนวนยังไม่ถึงค่าสูงสุด
            if (spawnedEnemies.Count < maxEnemies)
            {
                SpawnEnemy();
            }

            yield return new WaitForSeconds(
                Mathf.Max(0.1f, spawnInterval)
            );
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogWarning(
                "EnemySpawner: กรุณาเพิ่ม Enemy Prefabs",
                this
            );
            return;
        }

        GameObject selectedPrefab = GetRandomEnemyPrefab();

        if (selectedPrefab == null)
        {
            Debug.LogWarning(
                "EnemySpawner: ไม่มี Prefab ที่ใช้งานได้",
                this
            );
            return;
        }

        Vector3 spawnPosition = transform.position;

        // ค้นหาตำแหน่งบน NavMesh
        if (NavMesh.SamplePosition(
            spawnPosition,
            out NavMeshHit hit,
            navMeshSearchRadius,
            NavMesh.AllAreas))
        {
            spawnPosition = hit.position;
        }
        else
        {
            Debug.LogWarning(
                "EnemySpawner: ไม่พบ NavMesh ใกล้ SpawnPoint",
                this
            );
            return;
        }

        // เล่น Effect ก่อนสร้าง Enemy
        PlaySpawnEffect(spawnPosition);

        // สร้าง Enemy
        GameObject enemy = Instantiate(
            selectedPrefab,
            spawnPosition,
            transform.rotation
        );

        spawnedEnemies.Add(enemy);
    }

    private void PlaySpawnEffect(Vector3 position)
    {
        if (spawnEffectPrefab == null)
            return;

        Vector3 effectPosition = position +
            Vector3.up * effectYOffset;

        GameObject effect = Instantiate(
            spawnEffectPrefab,
            effectPosition,
            Quaternion.identity
        );

        // ลบ Effect หลังจากเวลาที่กำหนด
        Destroy(effect, Mathf.Max(0.1f, effectLifetime));
    }

    private GameObject GetRandomEnemyPrefab()
    {
        List<GameObject> validPrefabs =
            new List<GameObject>();

        foreach (GameObject prefab in enemyPrefabs)
        {
            if (prefab != null)
            {
                validPrefabs.Add(prefab);
            }
        }

        if (validPrefabs.Count == 0)
            return null;

        int randomIndex = Random.Range(
            0,
            validPrefabs.Count
        );

        return validPrefabs[randomIndex];
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
    }
}
