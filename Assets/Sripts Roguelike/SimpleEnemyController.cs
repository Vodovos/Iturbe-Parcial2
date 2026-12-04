using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SimpleEnemyController : MonoBehaviour
{
    [Header("Configuración (Inyectada por Spawner o Asignada)")]
    [SerializeField] private EnemyDataSO enemyData;
    [SerializeField] private Transform firePoint;

    public float ContactDamage => enemyData != null ? enemyData.contactDamage : 10f;

    private float currentHealth;
    private float nextFireTime;
    private Transform playerTransform;
    private NavMeshAgent agent;
    private DamageFlash damageFlash;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false; // Rotamos manualmente para mirar al jugador al disparar

        damageFlash = GetComponent<DamageFlash>();
        if (damageFlash == null) damageFlash = gameObject.AddComponent<DamageFlash>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    public void Initialize(EnemyDataSO data)
    {
        enemyData = data;
        currentHealth = data.maxHealth;
        agent.speed = data.moveSpeed;
        transform.localScale = Vector3.Scale(transform.localScale, data.scaleMultiplier);

        if (data.overrideMaterial != null && TryGetComponent<MeshRenderer>(out var mesh))
        {
            mesh.material = data.overrideMaterial;
        }

        if (damageFlash != null)
        {
            damageFlash.CacheMaterials();
        }
    }

    void Start()
    {
        // Fallback por si se coloca un enemigo manualmente en la escena sin pasar por el Spawner
        if (enemyData != null && currentHealth <= 0f)
        {
            Initialize(enemyData);
        }
    }

    void Update()
    {
        if (playerTransform == null || enemyData == null) return;

        Vector3 flatTargetPos = new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z);
        Vector3 directionToPlayer = (flatTargetPos - transform.position);
        float distanceToPlayer = directionToPlayer.magnitude;

        // Rotar siempre hacia el jugador
        if (directionToPlayer.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(directionToPlayer.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
        }

        if (enemyData.isRanged)
        {
            // Enemigo a distancia: avanza hasta su rango preferido y se frena para disparar
            if (distanceToPlayer > enemyData.preferredRange)
            {
                agent.isStopped = false;
                agent.SetDestination(playerTransform.position);
            }
            else
            {
                agent.isStopped = true;
                HandleRangedAttack(directionToPlayer.normalized);
            }
        }
        else
        {
            // Enemigo cuerpo a cuerpo: persigue constantemente
            agent.isStopped = false;
            agent.SetDestination(playerTransform.position);
        }
    }

    private void HandleRangedAttack(Vector3 shootDir)
    {
        if (Time.time < nextFireTime || enemyData.enemyProjectilePrefab == null) return;

        nextFireTime = Time.time + enemyData.fireRate;
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up * 0.5f + transform.forward * 0.6f;
        Quaternion rot = shootDir.sqrMagnitude > 0.001f ? Quaternion.LookRotation(shootDir) : transform.rotation;

        GameObject projObj = Instantiate(enemyData.enemyProjectilePrefab, spawnPos, rot);
        if (projObj.TryGetComponent<Projectile>(out var projectile))
        {
            projectile.Initialize(enemyData.projectileDamage, enemyData.projectileSpeed, 6f, fromEnemy: true);
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth > 0f && damageFlash != null)
        {
            damageFlash.TriggerFlash(2, 0.05f);
        }

        if (currentHealth <= 0f)
        {
            Destroy(gameObject);
        }
    }
}