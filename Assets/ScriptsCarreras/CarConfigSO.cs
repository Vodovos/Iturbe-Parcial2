using UnityEngine;

[CreateAssetMenu(fileName = "NewCarConfig", menuName = "Carreras/Car Config")]
public class CarConfigSO : ScriptableObject
{
    [Header("Identidad")]
    public string configName = "Equilibrado";
    [TextArea(2, 3)]
    public string description = "Balance ideal entre velocidad punta, giro y resistencia.";
    public Color bodyTint = Color.white;

    [Header("Motor y Velocidad")]
    public float accelerationForce = 28f;
    public float reverseForce = 16f;
    public float maxSpeed = 32f;
    public float brakeForce = 35f;
    public float naturalDrag = 0.985f;

    [Header("Dirección e Inercia")]
    public float turnSpeed = 110f;
    [Range(0f, 1f)]
    public float lateralGrip = 0.93f;

    [Header("Vida y Daño por Colisión")]
    public float maxHealth = 100f;
    public float minImpactSpeed = 5f;
    public float damageMultiplier = 2.2f;
    public float hitCooldown = 0.6f;
}