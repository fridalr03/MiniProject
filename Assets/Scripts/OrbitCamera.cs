using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target; // Drag Horse_Root here
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Follow & Zoom Distance")]
    [SerializeField] private float distance = 5f;
    [SerializeField] private float minDistance = 2f;
    [SerializeField] private float maxDistance = 12f;
    [SerializeField] private float zoomSpeed = 0.01f;
    [SerializeField] private float followPitchAngle = 15f;

    [Header("Return & Orbit Settings")]
    [SerializeField] private float returnSmoothSpeed = 2.5f; // Lower = slower snap back after orbiting
    [SerializeField] private float sensitivity = 0.25f;
    [SerializeField] private float minVerticalAngle = -15f;
    [SerializeField] private float maxVerticalAngle = 60f;

    [Header("Wall Collision")]
    [SerializeField] private LayerMask collisionLayers = ~0; // Collides with everything by default
    [SerializeField] private float collisionPadding = 0.3f;

    private float currentYaw = 0f;
    private float currentPitch = 15f;
    private bool wasOrbiting = false;
    private bool isReturning = false;

    void Start()
    {
        if (target != null)
        {
            currentYaw = target.eulerAngles.y;
            currentPitch = followPitchAngle;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 focusPoint = target.position + targetOffset;
        float targetYaw = target.eulerAngles.y;

        if (Mouse.current != null)
        {
            // 1. Scroll wheel zoom (works anytime)
            float scrollDelta = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scrollDelta) > 0.01f)
            {
                distance -= scrollDelta * zoomSpeed;
                distance = Mathf.Clamp(distance, minDistance, maxDistance);
            }

            // 2. Middle mouse held -> Free Orbit
            if (Mouse.current.middleButton.isPressed)
            {
                if (!wasOrbiting)
                {
                    currentYaw = transform.eulerAngles.y;
                    currentPitch = transform.eulerAngles.x;
                    if (currentPitch > 180f) currentPitch -= 360f;
                    wasOrbiting = true;
                    isReturning = false;
                }

                Vector2 mouseDelta = Mouse.current.delta.ReadValue();
                currentYaw += mouseDelta.x * sensitivity;
                currentPitch -= mouseDelta.y * sensitivity;
                currentPitch = Mathf.Clamp(currentPitch, minVerticalAngle, maxVerticalAngle);
            }
            else
            {
                // Just released the middle mouse button -> start slow return
                if (wasOrbiting)
                {
                    wasOrbiting = false;
                    isReturning = true;
                }

                if (isReturning)
                {
                    // Slowly arc back behind the horse
                    currentYaw = Mathf.LerpAngle(currentYaw, targetYaw, Time.deltaTime * returnSmoothSpeed);
                    currentPitch = Mathf.Lerp(currentPitch, followPitchAngle, Time.deltaTime * returnSmoothSpeed);

                    // Once aligned behind the horse, switch back to exact 1:1 follow
                    if (Mathf.Abs(Mathf.DeltaAngle(currentYaw, targetYaw)) < 0.5f &&
                        Mathf.Abs(currentPitch - followPitchAngle) < 0.5f)
                    {
                        isReturning = false;
                    }
                }
                else
                {
                    // Exact follow: matches horse's position and turns 1:1 with zero lag
                    currentYaw = targetYaw;
                    currentPitch = followPitchAngle;
                }
            }
        }

        // Calculate desired rotation and position
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        Vector3 direction = -(rotation * Vector3.forward);
        float finalDistance = distance;

        // 3. Wall/Ground collision check (prevents clipping into terrain or walls)
        if (Physics.SphereCast(focusPoint, collisionPadding, direction, out RaycastHit hit, distance, collisionLayers, QueryTriggerInteraction.Ignore))
        {
            finalDistance = Mathf.Max(hit.distance, 0.5f);
        }

        transform.rotation = rotation;
        transform.position = focusPoint + (direction * finalDistance);
    }
}
