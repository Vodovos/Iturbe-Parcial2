using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Roguelike/Enemy Data")]
public class EnemyDataSO : ScriptableObject
{
    [Header("Identidad y Visual")]
    public string enemyName = "Enemigo Básico";
    public GameObject enemyPrefab;
    public Material overrideMaterial; // Opcional: para diferenciar variantes rápido
    public Vector3 scaleMultiplier = Vector3.one;

    [Header("Estadísticas Base")]
    public float maxHealth = 30f;
    public float moveSpeed = 4f;
    public float contactDamage = 10f;

    [Header("Ataque a Distancia (Opcional)")]
    public bool isRanged = false;
    public float preferredRange = 10f; // Distancia a la que se frena para disparar
    public float fireRate = 2f;
    public float projectileDamage = 12f;
    public float projectileSpeed = 10f;
    public GameObject enemyProjectilePrefab;
}