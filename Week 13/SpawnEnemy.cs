using UnityEngine;
using System.Collections;
public class SpawnEnemy : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;
    public BoxCollider2D noSpawnZone;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnEnemyNow());
    }
    // Update is called once per frame
    void Update()
    {

    }
    IEnumerator SpawnEnemyNow()
    {
        while (true)
        {
            yield return new WaitForSeconds(3f);
            if (isSpawning)
            {
                Spawn();
            }
            
        }
    }
    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY,
        0f);
        if (noSpawnZone != null && noSpawnZone.OverlapPoint(spawnPosition))
        {
            return;
        }

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}