using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class CarOrbitCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2.2f, 0f);
    public float distance = 6.5f;
    public float mouseSensitivity = 0.2f;
    public float gamepadSensitivity = 140f;
    public float minPitch = 5f;
    public float maxPitch = 65f;
    public float autoAlignDelay = 2f;
    public float autoAlignSpeed = 3f;
    public LayerMask collisionMask = ~0;

    private float yaw;
    private float pitch = 18f;
    private float lastManualInputTime;

    void Start()
    {
        if (target != null) yaw = target.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (target == null || Time.timeScale == 0f) return;

        bool manualInput = false;

        // 1. Ratón
        if (Mouse.current != null)
        {
            Vector2 delta = Mouse.current.delta.ReadValue();
            if (delta.sqrMagnitude > 0.01f)
            {
                yaw += delta.x * mouseSensitivity;
                pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, minPitch, maxPitch);
                manualInput = true;
            }
        }

        // 2. Stick derecho en Gamepad estándar (XInput)
        if (Gamepad.current != null)
        {
            Vector2 rightStick = Gamepad.current.rightStick.ReadValue();
            if (rightStick.magnitude > 0.15f)
            {
                yaw += rightStick.x * gamepadSensitivity * Time.deltaTime;
                pitch = Mathf.Clamp(pitch - rightStick.y * gamepadSensitivity * Time.deltaTime, minPitch, maxPitch);
                manualInput = true;
            }
        }
        // 3. Stick derecho en Joystick genérico (D-Input: ejes z/rz o rx/ry)
        else if (Joystick.current != null)
        {
            Vector2 rightAxis = GetGenericRightStick(Joystick.current);
            if (rightAxis.magnitude > 0.15f)
            {
                yaw += rightAxis.x * gamepadSensitivity * Time.deltaTime;
                pitch = Mathf.Clamp(pitch - rightAxis.y * gamepadSensitivity * Time.deltaTime, minPitch, maxPitch);
                manualInput = true;
            }
        }

        if (manualInput)
        {
            lastManualInputTime = Time.time;
        }
        else if (Time.time - lastManualInputTime >= autoAlignDelay)
        {
            yaw = Mathf.LerpAngle(yaw, target.eulerAngles.y, autoAlignSpeed * Time.deltaTime);
            pitch = Mathf.Lerp(pitch, 18f, autoAlignSpeed * Time.deltaTime);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + offset;
        Vector3 desiredPos = focusPoint - (rotation * Vector3.forward * distance);

        if (Physics.Linecast(focusPoint, desiredPos, out RaycastHit hit, collisionMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform != target && !hit.transform.IsChildOf(target))
            {
                desiredPos = hit.point + hit.normal * 0.25f;
            }
        }

        transform.position = desiredPos;
        transform.LookAt(focusPoint);
    }

    private Vector2 GetGenericRightStick(Joystick joy)
    {
        float rx = 0f;
        float ry = 0f;

        if (joy.TryGetChildControl<AxisControl>("z") is AxisControl zCtrl) rx = zCtrl.ReadValue();
        else if (joy.TryGetChildControl<AxisControl>("rx") is AxisControl rxCtrl) rx = rxCtrl.ReadValue();

        if (joy.TryGetChildControl<AxisControl>("rz") is AxisControl rzCtrl) ry = rzCtrl.ReadValue();
        else if (joy.TryGetChildControl<AxisControl>("ry") is AxisControl ryCtrl) ry = ryCtrl.ReadValue();

        return new Vector2(rx, -ry);
    }
}