using UnityEngine;
using UnityEngine.InputSystem;

public class MiddleMouseOrbit : MonoBehaviour
{
    [Header("Orbit Settings")]
    public float sensitivity = 0.25f;
    public float minVerticalAngle = -20f;
    public float maxVerticalAngle = 60f;

    [Header("Return Settings")]
    public float returnSpeed = 8f;

    private float yaw = 0f;
    private float pitch = 0f;

    void LateUpdate()
    {
        if (Mouse.current == null) return;

        // Checks if the scroll wheel button is pressed down
        if (Mouse.current.middleButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            yaw += mouseDelta.x * sensitivity;
            pitch -= mouseDelta.y * sensitivity;
            pitch = Mathf.Clamp(pitch, minVerticalAngle, maxVerticalAngle);

            transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
        }
        else
        {
            // Smoothly return behind the horse when released
            yaw = Mathf.Lerp(yaw, 0f, Time.deltaTime * returnSpeed);
            pitch = Mathf.Lerp(pitch, 0f, Time.deltaTime * returnSpeed);

            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                Quaternion.identity,
                Time.deltaTime * returnSpeed
            );
        }
    }
}

