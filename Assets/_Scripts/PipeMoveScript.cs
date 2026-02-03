using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("The speed at which the pipe moves to the left (Units per second).")]
    public float moveSpeed = 5.0f;

    [Header("Cleanup Settings")]
    [Tooltip("The X coordinate where the pipe is destroyed (Left side of screen).")]
    public float deadZone = -45f;

    void Update()
    {
        // Move the pipe to the left
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // Check if the pipe has gone past the Dead Zone
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}