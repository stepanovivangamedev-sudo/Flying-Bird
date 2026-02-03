using UnityEngine;

public class CloudSpawnerScript : MonoBehaviour
{
    [Header("Spawn Settings")]
    [Tooltip("The prefab to spawn.")]
    public GameObject cloudPrefab;

    [Tooltip("Time in seconds between spawns.")]
    public float spawnRate = 2f;

    [Tooltip("Vertical range (Y-axis) relative to the spawner's position.")]
    public float heightOffset = 2f;

    [Header("Pre-warm Settings")]
    [Tooltip("How many clouds to generate instantly when the game starts.")]
    public int initialCloudsToSpawn = 6;

    [Header("Scale Settings")]
    [Tooltip("Minimum size of the cloud.")]
    public float minScale = 0.8f;

    [Tooltip("Maximum size of the cloud.")]
    public float maxScale = 1.5f;

    // Internal timer to track spawn intervals
    private float timer = 0;

    void Start()
    {
        // 1. Fill the screen with clouds so it's not empty at the start
        PrewarmClouds();

        // 2. Spawn the very first 'active' cloud immediately
        SpawnCloud();
    }

    void Update()
    {
        // Simple timer logic
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            SpawnCloud();
            timer = 0; // Reset timer
        }
    }

    void SpawnCloud()
    {
        // Calculate random Y position
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        // Create the spawn vector
        Vector3 spawnPos = new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0);

        // Instantiate and apply settings
        CreateAndConfigureCloud(spawnPos);
    }

    void PrewarmClouds()
    {
        Camera cam = Camera.main;

        // Convert Viewport coordinates (0 to 1) to World coordinates
        Vector3 leftEdge = cam.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 rightEdge = cam.ViewportToWorldPoint(new Vector3(1, 0, 0));

        // Calculate the total width of the visible screen
        float totalScreenWidth = rightEdge.x - leftEdge.x;

        // Determine how wide each "slice" is for even distribution
        float stepSize = totalScreenWidth / initialCloudsToSpawn;

        for (int i = 0; i < initialCloudsToSpawn; i++)
        {
            // Calculate X: Start at Left edge + (Step Size * current index)
            float currentX = leftEdge.x + (stepSize * i);

            // Add slight randomness so they aren't perfectly robotic
            currentX += Random.Range(-stepSize / 4, stepSize / 4);

            // Calculate Y
            float lowestPoint = transform.position.y - heightOffset;
            float highestPoint = transform.position.y + heightOffset;
            float randomY = Random.Range(lowestPoint, highestPoint);

            // Create the cloud at this calculated position
            CreateAndConfigureCloud(new Vector3(currentX, randomY, 0));
        }
    }

    // Helper method to Instantiate a cloud and apply random scaling
    void CreateAndConfigureCloud(Vector3 position)
    {
        GameObject newCloud = Instantiate(cloudPrefab, position, transform.rotation);

        // Apply random scale logic
        float randomScale = Random.Range(minScale, maxScale);
        newCloud.transform.localScale = Vector3.one * randomScale;
    }
}