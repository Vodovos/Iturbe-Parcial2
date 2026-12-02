using UnityEngine;
using UnityEngine.InputSystem;

public class CarOrbitCamera : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform target;
    public Vector3 targetOffset = new Vector3(0f, 1.4f, 0f);

    [Header("Órbita con Mouse")]
    public float mouseSensitivity = 0.18f;
    public float distance = 6.5f;
    public float minDistance = 3.5f;
    public float maxDistance = 10f;
    public float minPitch = 5f;
    public float maxPitch = 65f;

    [Header("Auto-alineado estilo GTA")]
    public bool autoAlignWhenDriving = true;
    public float idleTimeBeforeAlign = 2.2f;
    public float autoAlignSpeed = 2.5f;

    [Header("Colisión de Cámara")]
    public LayerMask collisionMask = ~0;
    public float cameraRadius = 0.25f;

    private float yaw;
    private float pitch = 18f;
    private float lastMouseMoveTime;

    void Start()
    {
        if (target != null)
        {
            yaw = target.eulerAngles.y;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;
        if (Time.timeScale == 0f) return; // No mover cámara si está pausado

        HandleMouseInput();
        HandleAutoAlign();
        UpdateCameraTransform();
    }

    void HandleMouseInput()
    {
        if (Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue();
        if (delta.sqrMagnitude > 0.01f)
        {
            yaw += delta.x * mouseSensitivity;
            pitch -= delta.y * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            lastMouseMoveTime = Time.time;
        }

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            distance = Mathf.Clamp(distance - scroll * 0.01f, minDistance, maxDistance);
        }
    }

    void HandleAutoAlign()
    {
        if (!autoAlignWhenDriving) return;
        if (Time.time - lastMouseMoveTime < idleTimeBeforeAlign) return;

        float targetYaw = target.eulerAngles.y;
        yaw = Mathf.LerpAngle(yaw, targetYaw, autoAlignSpeed * Time.deltaTime);
    }

    void UpdateCameraTransform()
    {
        Vector3 pivot = target.position + targetOffset;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredDir = rotation * Vector3.back;

        float finalDistance = distance;
        if (Physics.SphereCast(pivot, cameraRadius, desiredDir, out RaycastHit hit, distance, collisionMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform != target && !hit.transform.IsChildOf(target))
            {
                finalDistance = Mathf.Max(1.2f, hit.distance - 0.1f);
            }
        }

        transform.position = pivot + desiredDir * finalDistance;
        transform.LookAt(pivot);
    }
}