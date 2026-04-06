using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private float spawnRate;
    [SerializeField] private uint maxEnemies;
    private uint _enemyCount;
    private float _timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _enemyCount = 0;
        _timer = spawnRate;
    }
    
    private void Spawn()
    {
        var randomX = Random.Range(-8, 8);
        var randomY = Random.Range(-5, 5);
        var position = new Vector3(randomX, randomY);
        Instantiate(enemyPrefab, position, Quaternion.identity);
        _enemyCount++;
    }

    // Update is called once per frame
    private void Update()
    {
        _timer -= Time.deltaTime;
        Debug.Log($"Time: {_timer}");
        if (_timer <= 0 && _enemyCount <  maxEnemies)
        {
            Spawn();
            _timer = spawnRate;
        }
    }
}
