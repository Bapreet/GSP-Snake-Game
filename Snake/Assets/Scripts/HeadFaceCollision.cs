using UnityEngine;

public class HeadFaceCollision : MonoBehaviour
{
    private SnakeGate2Growth snake;

    void Awake()
    {
        snake = GetComponentInParent<SnakeGate2Growth>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Only end game when FACE hits BODY
        if (other.CompareTag("Body"))
        {
            snake.FaceHitBody();
        }
    }
}