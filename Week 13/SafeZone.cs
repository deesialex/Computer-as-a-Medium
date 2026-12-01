using UnityEngine;

public class SafeZone : MonoBehaviour
{
    public SpawnHealth healthSpawner;
    public SpawnEnemy enemySpawner;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            healthSpawner.isSpawning = false;
            enemySpawner.isSpawning = false;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            healthSpawner.isSpawning = true;
            enemySpawner.isSpawning = true;
        }
    }
}
