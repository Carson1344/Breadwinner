using UnityEngine;

public class Duckwaddle : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag the parent Player's CharacterController here")]
    public CharacterController controller;

    [Header("Waddle Settings")]
    public float waddleSpeed = 12f;      // How fast the duck waddles
    public float tiltAngle = 15f;        // How far left/right it leans (in degrees)
    public float bounceHeight = 0.15f;   // How high it hops per step
    public float smoothSpeed = 10f;      // How quickly it returns to normal when stopped

    private Vector3 startLocalPos;
    private Quaternion startLocalRot;
    private float timer = 0f;

    void Start()
    {
        // Save the duck's starting position and rotation
        startLocalPos = transform.localPosition;
        startLocalRot = transform.localRotation;
    }

    void Update()
    {
        if (controller == null) return;

        // Check horizontal speed (ignoring falling/jumping)
        Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
        float speed = horizontalVelocity.magnitude;

        if (speed > 0.1f)
        {
            // Advance the waddle timer while moving
            timer += Time.deltaTime * waddleSpeed;

            // Tilt side-to-side (Z-axis) and bounce up-and-down (Y-axis)
            float tilt = Mathf.Sin(timer) * tiltAngle;
            float bounce = Mathf.Abs(Mathf.Sin(timer)) * bounceHeight;

            // Apply tilt relative to the duck's starting rotation
            Quaternion targetRotation = startLocalRot * Quaternion.Euler(0f, 0f, tilt);
            Vector3 targetPosition = startLocalPos + new Vector3(0f, bounce, 0f);

            transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * smoothSpeed);
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * smoothSpeed);
        }
        else
        {
            // Reset timer and smoothly return to starting idle pose
            timer = 0f;
            transform.localRotation = Quaternion.Lerp(transform.localRotation, startLocalRot, Time.deltaTime * smoothSpeed);
            transform.localPosition = Vector3.Lerp(transform.localPosition, startLocalPos, Time.deltaTime * smoothSpeed);
        }
    }
}