using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private uint secondsBetweenSpawns;
    [SerializeField] private uint maxEnemies;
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
        var randomX = Random.Range(-8, 8);
        var randomY = Random.Range(-5, 5);
        var position = new Vector3(randomX, randomY);
        Instantiate(enemyPrefab, position, Quaternion.identity);
        _enemyCount++;
    }
}
