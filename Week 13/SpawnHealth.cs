using UnityEngine;
using System.Collections;
public class SpawnHealth : MonoBehaviour
{
    public GameObject healthPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnHealthNow());
    }
    // Update is called once per frame
    void Update()
    {

    }
    IEnumerator SpawnHealthNow()
    {
        while (isSpawning == true)
        {
            Spawn();
            yield return new WaitForSeconds(10f);
        }
    }
    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY,
        0f);

        Instantiate(healthPrefab, spawnPosition, Quaternion.identity);
    }
}
