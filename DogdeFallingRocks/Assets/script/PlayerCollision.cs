using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // This detects when something enters the PLAYER collider
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Player touched: " + other.gameObject.name);

        if (other.CompareTag("Rock"))
        {
            Debug.Log("Rock hit the player!");
            if (GameManager.instance != null)
                GameManager.instance.PlayerHit();
        }
    }
}
