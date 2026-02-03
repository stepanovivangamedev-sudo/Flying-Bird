using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public enum BirdStates { Alive, Dead }

    [Header("References")]
    [Tooltip("The Rigidbody2D component attached to the bird.")]
    public Rigidbody2D myRigidBody;

    [Tooltip("The Collider2D component attached to the bird.")]
    public Collider2D myCollider;

    [Tooltip("Reference to the Logic Script (found automatically).")]
    public LogicScript logic;

    [Header("Settings")]
    [Tooltip("How high the bird jumps when space is pressed.")]
    public float flapStrength = 10f;

    [Tooltip("The angle the bird rotates to when moving up or down.")]
    public float rotationAngle = 30f;

    [Header("State")]
    [Tooltip("Current state of the bird.")]
    public BirdStates state;

    void Start()
    {
        // Initialize state
        state = BirdStates.Alive;
        myCollider.enabled = true;

        // Find the LogicScript automatically
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        // 1. Handle Input (Only if alive)
        if (Input.GetKeyDown(KeyCode.Space) && state == BirdStates.Alive)
        {
            myRigidBody.linearVelocity = Vector2.up * flapStrength;
        }

        // 2. Handle Rotation based on Velocity
        float verticalVelocity = myRigidBody.linearVelocity.y;

        if (verticalVelocity > 0.1f)
        {
            transform.eulerAngles = new Vector3(0, 0, rotationAngle);
        }
        else if (verticalVelocity < -0.1f)
        {
            transform.eulerAngles = new Vector3(0, 0, -rotationAngle);
        }
        else
        {
            transform.eulerAngles = Vector3.zero;
        }
    }

    // Called when the bird hits a pipe or the ground
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (state == BirdStates.Alive)
        {
            logic.gameOver();
            state = BirdStates.Dead;

            myCollider.enabled = false;
        }
    }
}