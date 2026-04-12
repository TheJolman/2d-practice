using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyBehavior enemyPrefab;
    [SerializeField] private uint secondsBetweenSpawns;
    [SerializeField] private uint maxEnemies;
    [SerializeField] private float spawnCheckRadius = 0.75f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private uint maxSpawnAttempts = 10;
    [SerializeField] private float minPlayerDistance = 2f;
    private Transform _playerTransform;
    private uint _enemyCount;
    
    private void Start()
    {
        StartCoroutine(SpawnerCoroutine());
        _enemyCount = 0;
        _playerTransform = GameObject.FindWithTag("Player").transform;
    }
    
    private IEnumerator SpawnerCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(secondsBetweenSpawns);
            if (_enemyCount < maxEnemies)
            {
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
            var playerPos = new Vector2(
                _playerTransform.position.x,
                _playerTransform.position.z
            );
            var distance = Vector2.Distance(playerPos, candidate);
            

            if (hit == null && distance > minPlayerDistance)
            {
                Debug.Log($"Spawning on attempt {i} with distance {distance} from player");
                Instantiate(enemyPrefab, candidate, Quaternion.identity);
                _enemyCount++;
                return;
            }
        }
    }
}
