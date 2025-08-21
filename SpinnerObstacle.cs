using UnityEngine;

public class SpinnerObstacle : MonoBehaviour
{
    public float rotationSpeed = 100f; // Degrees per second
    public Vector3 rotationAxis = Vector3.up; // Default to spinning around the Y axis

    void Update()
    {
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }
}
