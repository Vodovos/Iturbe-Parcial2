using System;
using System.Collections.Generic;
using UnityEngine;

public class GameRoundManager : MonoBehaviour
{
    [Header("--- Configuración de Oleadas (ScriptableObjects) ---")]
    [SerializeField] private List<WaveConfigSO> waves = new List<WaveConfigSO>();

    [Header("--- Referencias del Juego ---")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private PlayerController player;
    [SerializeField] private UpgradeSelectionUI upgradeUI;

    [Header("--- Pool de Mejoras (ScriptableObjects) ---")]
    [SerializeField] private List<UpgradeData> allAvailableUpgrades = new List<UpgradeData>();

    public int CurrentRoundIndex { get; private set; } = 0;
    public int TotalWaves => waves.Count;
    public float TimeRemaining { get; private set; }
    public bool IsRoundActive { get; private set; } = false;

    public static event Action<int, float> OnRoundStarted;
    public static event Action OnGameWon;

    void Start()
    {
        if (enemySpawner == null) enemySpawner = FindFirstObjectByType<EnemySpawner>();
        if (player == null) player = FindFirstObjectByType<PlayerController>();
        if (upgradeUI == null) upgradeUI = FindFirstObjectByType<UpgradeSelectionUI>();

        if (waves.Count > 0)
        {
            StartRound(0);
        }
    }

    void Update()
    {
        if (!IsRoundActive) return;

        TimeRemaining -= Time.deltaTime;
        if (TimeRemaining <= 0f)
        {
            EndCurrentRound();
        }
    }

    private void StartRound(int roundIndex)
    {
        CurrentRoundIndex = roundIndex;
        WaveConfigSO wave = waves[CurrentRoundIndex];
        TimeRemaining = wave.duration;
        IsRoundActive = true;

        Time.timeScale = 1f;

        if (enemySpawner != null)
        {
            enemySpawner.SetWaveConfig(wave);
            enemySpawner.StartSpawning();
        }

        OnRoundStarted?.Invoke(CurrentRoundIndex + 1, wave.duration);
    }

    private void EndCurrentRound()
    {
        IsRoundActive = false;
        TimeRemaining = 0f;

        if (enemySpawner != null) enemySpawner.StopSpawning();
        ClearAllEnemies();
        ClearAllProjectiles(); // <-- Agregá esta línea

        if (CurrentRoundIndex >= waves.Count - 1)
        {
            OnGameWon?.Invoke();
            return;
        }

        Time.timeScale = 0f;

        if (upgradeUI != null)
        {
            List<UpgradeData> rolledUpgrades = GetRandomUpgrades(3);
            upgradeUI.Open(rolledUpgrades);
        }
    }

    private List<UpgradeData> GetRandomUpgrades(int count)
    {
        List<UpgradeData> poolCopy = new List<UpgradeData>(allAvailableUpgrades);
        List<UpgradeData> selected = new List<UpgradeData>();
        int picks = Mathf.Min(count, poolCopy.Count);

        for (int i = 0; i < picks; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, poolCopy.Count);
            selected.Add(poolCopy[randomIndex]);
            poolCopy.RemoveAt(randomIndex);
        }

        return selected;
    }

    private void ClearAllEnemies()
    {
        SimpleEnemyController[] enemies = FindObjectsByType<SimpleEnemyController>(FindObjectsSortMode.None);
        for (int i = 0; i < enemies.Length; i++)
        {
            Destroy(enemies[i].gameObject);
        }
    }
    private void ClearAllProjectiles()
    {
        Projectile[] projectiles = FindObjectsByType<Projectile>(FindObjectsSortMode.None);
        for (int i = 0; i < projectiles.Length; i++)
        {
            Destroy(projectiles[i].gameObject);
        }
    }

    public void ApplySelectedUpgrade(UpgradeData chosenUpgrade)
    {
        if (chosenUpgrade != null && player != null)
        {
            chosenUpgrade.ApplyUpgrade(player);
        }
        StartRound(CurrentRoundIndex + 1);
    }

    void OnEnable() => PlayerController.OnPlayerDied += HandlePlayerDied;
    void OnDisable() => PlayerController.OnPlayerDied -= HandlePlayerDied;

    private void HandlePlayerDied()
    {
        IsRoundActive = false;
        if (enemySpawner != null) enemySpawner.StopSpawning();
    }
}