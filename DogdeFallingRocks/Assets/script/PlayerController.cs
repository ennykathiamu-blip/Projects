using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private float screenHalfWidth;

    void Start()
    {
        screenHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;
    }

    void Update()
    {
        float direction = 0f;

        // Keyboard input (works in Unity Editor)
        direction = Input.GetAxisRaw("Horizontal");

        // Touch input (works on mobile)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.position.x < Screen.width / 2f)
                direction = -1f;
            else
                direction = 1f;
        }

        // Apply movement
        if (direction != 0f)
        {
            Vector3 pos = transform.position;
            pos.x += direction * moveSpeed * Time.deltaTime;
            pos.x = Mathf.Clamp(pos.x, -screenHalfWidth + 0.5f, screenHalfWidth - 0.5f);
            transform.position = pos;
        }
    }
}