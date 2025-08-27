using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Reinicia la cuenta de wilas recogidas
            CollectedManager manager = FindObjectOfType<CollectedManager>();
            if (manager != null)
            {
                manager.ResetWilasCount();
            }

            // 🔄 Reinicia el contador de wilas spawneadas
            SpawnObstacles spawner = FindObjectOfType<SpawnObstacles>();
            if (spawner != null)
            {
                spawner.ResetWilaSpawnCount();
            }

            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Obstacle") || collision.CompareTag("Wila"))
        {
            Destroy(collision.gameObject);
        }
    }
}
