using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyBehavior enemyPrefab;
    [SerializeField] private uint secondsBetweenSpawns;
    [SerializeField] private uint maxEnemies;
    [SerializeField] private float spawnCheckRadius = 0.75f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private uint maxSpawnAttempts = 10;
    private uint _enemyCount;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private void Start()
    {
        StartCoroutine(SpawnerCoroutine());
        _enemyCount = 0;
    }
    
    private IEnumerator SpawnerCoroutine()
    {
        while (true)
        {
            Debug.Log($"Waiting for {secondsBetweenSpawns} seconds...");
            yield return new WaitForSeconds(secondsBetweenSpawns);
            if (_enemyCount < maxEnemies)
            {
                Debug.Log("Spawning enemy...");
                Spawn();
            }
        }
    }
    
    private void Spawn()
    {
        for (var i = 0; i < maxSpawnAttempts; i++)
        {
            var candidate = new Vector2(
                Random.Range(-8f, 8f),
                Random.Range(-5f, 5f)
            );
            var hit = Physics2D.OverlapCircle(candidate, spawnCheckRadius, enemyLayer);

            if (hit == null)
            {
                Instantiate(enemyPrefab, candidate, Quaternion.identity);
                _enemyCount++;
                return;
            }
            
        }
    }
}
