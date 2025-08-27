using UnityEngine;

public class WilasCollector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CollectedManager manager = FindObjectOfType<CollectedManager>();
            if (manager != null)
            {
                manager.AddWila();
            }
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Border"))
        {
            Destroy(gameObject);
        }
    }
}
