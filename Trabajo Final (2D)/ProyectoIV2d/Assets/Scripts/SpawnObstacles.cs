using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnObstacles : MonoBehaviour
{
    public GameObject obstacle;
    public GameObject wila;

    public float maxX;
    public float minX;
    public float maxY;
    public float minY;
    public float timeBetweenSpawn;
    public float wilaDelay = 1f;

    private float spawnTime;
    private static int wilaCount = 0;

    void Update()
    {
        if (Time.time > spawnTime)
        {
            StartCoroutine(SpawnCoroutine());
            spawnTime = Time.time + timeBetweenSpawn;
        }
    }

    IEnumerator SpawnCoroutine()
    {
        // Genera un obstáculo
        float randomXObstacle = Random.Range(minX, maxX);
        float randomYObstacle = Random.Range(minY, maxY);
        Instantiate(obstacle, transform.position + new Vector3(randomXObstacle, randomYObstacle, 0), transform.rotation);

        yield return new WaitForSeconds(wilaDelay);

        // Genera una wila solo si no supera el límite
        //if (wilaCount < 20)
        //{
            float randomXWila = Random.Range(minX, maxX);
            float randomYWila = Random.Range(minY, maxY);
            Instantiate(wila, transform.position + new Vector3(randomXWila, randomYWila, 0), transform.rotation);
            wilaCount++;
        //}
    }

    // ?? Método para reiniciar el contador de wilas spawneadas
    public void ResetWilaSpawnCount()
    {
        wilaCount = 0;
    }
}
