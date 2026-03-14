using UnityEngine;

public class SteeringWheelController : MonoBehaviour
{
    [Header("References")]
    public Transform steeringWheel;  // assign in Inspector

    [Header("Settings")]
    public float maxRotationAngle = 450f;  // how far it turns visually
    public float rotationSpeed = 5f;       // how smooth it reacts

    private float targetRotation = 0f;
    private Quaternion initialRotation;

    void Start()
    {
        if (steeringWheel != null)
            initialRotation = steeringWheel.localRotation;  // save starting rotation
    }

    void Update()
    {
        // Get player steering input (A/D or arrows)
        float input = Input.GetAxis("Horizontal");  // -1 (left) to +1 (right)

        // Target rotation value
        targetRotation = input * maxRotationAngle / 2f;

        // Rotate relative to initial rotation
        if (steeringWheel != null)
        {
            Quaternion target = Quaternion.Euler(-targetRotation, 0f, 0f); // X-axis version
            steeringWheel.localRotation = Quaternion.Lerp(
                steeringWheel.localRotation,
                initialRotation * target,
                Time.deltaTime * rotationSpeed
            );
        }
    }
}
