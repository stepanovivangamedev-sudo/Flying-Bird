using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The Pipe prefab to spawn.")]
    public GameObject pipe;

    [Header("Spawn Settings")]
    [Tooltip("How many seconds between each pipe spawn.")]
    public float spawnRate = 2f;

    [Tooltip("The maximum vertical distance (up and down) the pipes can shift.")]
    public float heightOffset = 10f;

    // Internal timer to track when to spawn
    private float timer = 0;

    void Start()
    {
        // Spawn the first pipe immediately so the player doesn't wait
        spawnPipe();
    }

    void Update()
    {
        // Check if the timer is less than the target rate
        if (timer < spawnRate)
        {
            // Count up by the time passed since last frame
            timer += Time.deltaTime;
        }
        else
        {
            // Time is up! Spawn a pipe and reset timer
            spawnPipe();
            timer = 0;
        }
    }

    void spawnPipe()
    {
        // 1. Calculate the lowest and highest possible Y points
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        // 2. Pick a random number between those points
        float randomY = Random.Range(lowestPoint, highestPoint);

        // 3. Create a new Vector3 position using the Spawner's X and the random Y
        Vector3 spawnPosition = new Vector3(transform.position.x, randomY, -1.01f);

        // 4. Instantiate the pipe at that position
        Instantiate(pipe, spawnPosition, transform.rotation);
    }
}