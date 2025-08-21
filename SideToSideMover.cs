using UnityEngine;

/// <summary>
/// Enum to define the initial movement direction.
/// </summary>
public enum StartingDirection { Left, Right }

/// <summary>
/// Moves an object back and forth horizontally between a specified range.
/// The movement is calculated relative to the object's starting position.
/// </summary>
public class SideToSideMover : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("The speed at which the object moves.")]
    public float speed = 2.0f;

    [Tooltip("The total distance the object will travel from one end to the other.")]
    public float distance = 5.0f;

    [Tooltip("The direction the object will start moving from its initial position.")]
    public StartingDirection startDirection = StartingDirection.Right;

    // The initial position where the object started.
    private Vector3 startPosition;

    void Start()
    {
        // Store the initial position of the object when the scene starts.
        startPosition = transform.position;
    }

    void Update()
    {
        // Mathf.PingPong creates a value that oscillates between 0 and the 'distance' value.
        // We multiply Time.time by 'speed' to control how fast the oscillation happens.
        float offset = Mathf.PingPong(Time.time * speed, distance);

        // If the starting direction is Left, we reverse the offset calculation.
        // This makes the object start at the rightmost point and move left.
        if (startDirection == StartingDirection.Left)
        {
            offset = distance - offset;
        }

        // Create the new position by adding the calculated offset to the starting X position.
        // The 'distance / 2' calculation centers the movement around the start position.
        Vector3 newPosition = new Vector3(startPosition.x + offset - (distance / 2), startPosition.y, startPosition.z);
        
        // Apply the new position to the object's transform.
        transform.position = newPosition;
    }
}
