using UnityEngine;

public class SpeedometerController : MonoBehaviour
{
    [Header("References")]
    public PrometeoCarController carController; // drag your car here in Inspector
    public Transform needle;                    // drag the needle's rotating part

    [Header("Speedometer Settings")]
    public float minAngle = 0f;    // rotation angle when speed = 0
    public float maxAngle = -270f; // rotation angle when at max speed (adjust for your gauge)
    public float maxSpeed = 200f;  // top speed shown on gauge (adjust to match your car)

    private float currentAngle = 0f;

    void Update()
    {
        if (carController == null || needle == null) return;

        // 1. Get the car's current speed from Prometeo controller
        float speed = carController.carSpeed; // or .currentSpeed depending on version

        // 2. Clamp to maxSpeed
        speed = Mathf.Clamp(speed, 0f, maxSpeed);

        // 3. Map speed to rotation
        float t = speed / maxSpeed;
        float targetAngle = Mathf.Lerp(minAngle, maxAngle, t);

        // 4. Smooth rotation
        currentAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * 8f);

        // 5. Apply to needle (rotate around local X)
        needle.localRotation = Quaternion.Euler(0f, -currentAngle, 0f);
    }
}
