using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Stats del Jugador")]
    public int maxHP = 100;
    public int currentHP;

    [Header("Control de Enemigos")]
    public int enemiesDefeatedCount = 0;
    public int activeEnemyID = 0;

    void Awake()
    {
        Instance = this;
        currentHP = maxHP;
        enemiesDefeatedCount = 0;
        activeEnemyID = 0;
    }

    public void RegisterEnemyDefeated()
    {
        enemiesDefeatedCount++;
        if (enemiesDefeatedCount >= 2)
        {
            UIManager.Instance.ShowVictoryScreen();
        }
    }

    public void TriggerGameOver()
    {
        UIManager.Instance.ShowDefeatScreen();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        currentHP = maxHP;
        enemiesDefeatedCount = 0;
        activeEnemyID = 0;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}