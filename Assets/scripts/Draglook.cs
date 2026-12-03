using UnityEngine;
using UnityEngine.InputSystem;

public class DragLook : MonoBehaviour
{
    [Header("Settings")]
    public float sensitivity = 0.25f;
    public float minPitch = -30f; // Limit looking down
    public float maxPitch = 65f;  // Limit looking up

    private float yaw;
    private float pitch;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    void LateUpdate()
    {
        if (Mouse.current == null) return;

        // Change rightButton to leftButton if you want left-click drag
        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();

            yaw += delta.x * sensitivity;
            pitch -= delta.y * sensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            // Apply world rotation so the camera orbits cleanly around the player
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}