using UnityEngine;

public class RockFall : MonoBehaviour
{
    void Start()
    {
        // Spawn at a random X position at the top
        float randomX = Random.Range(-2.5f, 2.5f);
        transform.position = new Vector3(randomX, 10f, 0f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.PlayerHit();
        }
        // Destroy rock when it hits the ground
        if (other.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Destroy if it falls off screen (safety)
        if (transform.position.y < -7f)
            Destroy(gameObject);
    }
}
