using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [Header("--- Referencias ---")]
    [SerializeField] private Transform playerTransform;

    [Header("--- Área de Spawn ---")]
    [SerializeField] private float minDistanceToPlayer = 7f;
    [SerializeField] private float arenaExtentX = 22f;
    [SerializeField] private float arenaExtentZ = 22f;
    [SerializeField] private float spawnHeightY = 0.5f;

    private WaveConfigSO currentWave;
    private float nextSpawnTime;
    private bool isSpawningActive = false;

    void Awake()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }
    }

    void Update()
    {
        if (!isSpawningActive || currentWave == null || playerTransform == null) return;

        if (Time.time >= nextSpawnTime)
        {
            TrySpawnEnemy();
            nextSpawnTime = Time.time + currentWave.spawnInterval;
        }
    }

    public void SetWaveConfig(WaveConfigSO wave)
    {
        currentWave = wave;
    }

    private void TrySpawnEnemy()
    {
        if (currentWave == null)
        {
            Debug.LogWarning("[Spawner] currentWave es NULL.");
            return;
        }

        int currentEnemies = FindObjectsByType<SimpleEnemyController>(FindObjectsSortMode.None).Length;
        if (currentEnemies >= currentWave.maxEnemiesAlive) return;

        EnemyDataSO selectedEnemy = currentWave.GetRandomEnemy();
        if (selectedEnemy == null)
        {
            Debug.LogWarning("[Spawner] GetRandomEnemy devolvió NULL. Revisá el Enemy Pool del WaveConfigSO.");
            return;
        }

        if (selectedEnemy.enemyPrefab == null)
        {
            Debug.LogWarning($"[Spawner] El SO '{selectedEnemy.name}' tiene enemyPrefab en NULL.");
            return;
        }

        if (TryGetValidNavMeshPosition(out Vector3 spawnPos))
        {
            GameObject enemyObj = Instantiate(selectedEnemy.enemyPrefab, spawnPos, Quaternion.identity);
            Debug.Log($"[Spawner] Enemigo '{enemyObj.name}' spawneado en {spawnPos}");
            if (enemyObj.TryGetComponent<SimpleEnemyController>(out var controller))
            {
                controller.Initialize(selectedEnemy);
            }
        }
        else
        {
            Debug.LogWarning($"[Spawner] No se encontró posición válida en NavMesh (buscando en altura Y={spawnHeightY} dentro de +-({arenaExtentX}, {arenaExtentZ})).");
        }
    }

    private bool TryGetValidNavMeshPosition(out Vector3 validPos)
    {
        for (int i = 0; i < 15; i++)
        {
            float randomX = Random.Range(-arenaExtentX, arenaExtentX);
            float randomZ = Random.Range(-arenaExtentZ, arenaExtentZ);
            Vector3 candidate = new Vector3(randomX, spawnHeightY, randomZ);

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            {
                if (playerTransform == null || Vector3.Distance(hit.position, playerTransform.position) >= minDistanceToPlayer)
                {
                    validPos = hit.position;
                    return true;
                }
            }
        }

        validPos = Vector3.zero;
        return false;
    }

    public void StartSpawning()
    {
        isSpawningActive = true;
        nextSpawnTime = Time.time + 0.5f;
    }

    public void StopSpawning() => isSpawningActive = false;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(new Vector3(0f, spawnHeightY, 0f), new Vector3(arenaExtentX * 2, 0.2f, arenaExtentZ * 2));
    }
}