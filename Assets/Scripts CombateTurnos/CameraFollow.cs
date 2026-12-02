using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;        // El objeto a seguir (nuestro Player)
    public Vector3 offset = new Vector3(0f, 6f, -6f); // Tu distancia original
    public Vector3 fixedEulerAngles = new Vector3(42f, 0f, 0f); // Ángulo fijo sin balanceo
    public bool isInCombat = false; // Lo controla CombatManager automáticamente

    void Start()
    {
        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) target = playerObj.transform;
        }

        if (target != null && !isInCombat)
        {
            transform.position = target.position + offset;
            transform.rotation = Quaternion.Euler(fixedEulerAngles);
        }
    }

    void LateUpdate()
    {
        if (isInCombat || target == null) return;

        // Seguimiento directo y ángulo fijo: cero balanceo y cero inercia
        transform.position = target.position + offset;
        transform.rotation = Quaternion.Euler(fixedEulerAngles);
    }
}