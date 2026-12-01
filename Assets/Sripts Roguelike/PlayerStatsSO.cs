using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Roguelike/Player Stats")]
public class PlayerStatsSO : ScriptableObject
{
    [Header("Estadísticas Base")]
    public float baseMoveSpeed = 8f;
    public float baseDamage = 10f;
    public float baseMaxHealth = 100f;
    public float baseFireRate = 0.2f;
    public float invulnerabilityDuration = 0.5f;

    [Header("Proyectil del Jugador")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 18f;
    public float projectileLifetime = 5f;
}