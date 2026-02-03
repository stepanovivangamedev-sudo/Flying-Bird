using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Reference to the game's Logic Manager.")]
    public LogicScript logic;

    void Start()
    {
        // Automatically find the LogicScript in the scene using the "Logic" tag.
        // This allows us to spawn pipes without manually linking the script every time.
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object colliding is the Bird
        if (collision.gameObject.layer == 3)
        {
            // Add 1 point to the score
            logic.addScore(1);
        }
    }
}