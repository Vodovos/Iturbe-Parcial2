using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemySpawnEntry
{
    public EnemyDataSO enemyData;
    [Range(1, 100)]
    public int spawnWeight = 50; // Probabilidad relativa de aparición
}

[CreateAssetMenu(fileName = "Wave_01", menuName = "Roguelike/Wave Config")]
public class WaveConfigSO : ScriptableObject
{
    [Header("Tiempo y Límites de Oleada")]
    public int waveNumber = 1;
    public float duration = 20f;
    public float spawnInterval = 1.5f;
    public int maxEnemiesAlive = 20;

    [Header("Enemigos Habilitados en esta Oleada")]
    public List<EnemySpawnEntry> enemyPool = new List<EnemySpawnEntry>();

    public EnemyDataSO GetRandomEnemy()
    {
        if (enemyPool == null || enemyPool.Count == 0) return null;

        int totalWeight = 0;
        foreach (var entry in enemyPool)
        {
            if (entry.enemyData != null)
                totalWeight += entry.spawnWeight;
        }

        if (totalWeight <= 0) return null;

        int randomValue = UnityEngine.Random.Range(0, totalWeight);
        int currentSum = 0;

        foreach (var entry in enemyPool)
        {
            if (entry.enemyData == null) continue;
            currentSum += entry.spawnWeight;
            if (randomValue < currentSum)
            {
                return entry.enemyData;
            }
        }

        return enemyPool[0].enemyData;
    }
}