using UnityEngine;

public class CloudMoveScript : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("The X position where the cloud is destroyed (Left side of screen).")]
    public float deadZone = -45f;

    [Header("Speed Settings")]
    [Tooltip("The minimum speed this cloud can travel.")]
    public float minSpeed = 1f;

    [Tooltip("The maximum speed this cloud can travel.")]
    public float maxSpeed = 3f;

    // The actual speed for this specific cloud instance
    private float moveSpeed;

    void Start()
    {
        // Assign a random speed between the min and max values
        moveSpeed = Random.Range(minSpeed, maxSpeed);
    }

    void Update()
    {
        // Move the cloud to the left over time
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        // Check if the cloud has gone past the deadZone
        if (transform.position.x <= deadZone)
        {
            // Destroy the object to save memory
            Destroy(gameObject);
        }
    }
}