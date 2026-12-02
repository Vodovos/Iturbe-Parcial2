using UnityEngine;
using UnityEngine.SceneManagement;

public class RaceManager : MonoBehaviour
{
    public static RaceManager Instance;

    [Header("Reglas de Carrera")]
    public float timeLimitSeconds = 120f;
    public int totalCheckpoints = 3;

    [Header("Estado Actual")]
    public float remainingTime;
    public int currentCheckpointIndex = 0;
    public bool isRaceFinished = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        remainingTime = timeLimitSeconds;
        currentCheckpointIndex = 0;
        isRaceFinished = false;
    }

    void Start()
    {
        AudioManager.Instance?.PlayRaceGo();
    }

    void Update()
    {
        if (isRaceFinished) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            RaceUIManager.Instance?.UpdateTimer(remainingTime);
            TriggerDefeat("¡Se acabó el tiempo!");
            return;
        }

        RaceUIManager.Instance?.UpdateTimer(remainingTime);
    }

    public void ReachCheckpoint(int checkpointOrder)
    {
        if (isRaceFinished) return;

        if (checkpointOrder == currentCheckpointIndex)
        {
            currentCheckpointIndex++;
            AudioManager.Instance?.PlayCountdownBeep();
            RaceUIManager.Instance?.UpdateCheckpoints(currentCheckpointIndex, totalCheckpoints);
        }
    }

    public void ReachFinishLine()
    {
        if (isRaceFinished) return;

        if (currentCheckpointIndex >= totalCheckpoints)
        {
            isRaceFinished = true;
            float elapsed = timeLimitSeconds - remainingTime;
            AudioManager.Instance?.StopEngineLoop();
            AudioManager.Instance?.PlayVictory();
            RaceUIManager.Instance?.ShowVictory(elapsed);
        }
        else
        {
            RaceUIManager.Instance?.ShowWarning($"Faltan checkpoints ({currentCheckpointIndex}/{totalCheckpoints})");
        }
    }

    public void TriggerDefeat(string reason)
    {
        if (isRaceFinished) return;
        isRaceFinished = true;
        AudioManager.Instance?.StopEngineLoop();
        AudioManager.Instance?.PlayPlayerDied();
        RaceUIManager.Instance?.ShowDefeat(reason);
    }

    public void RestartRace()
    {
        Time.timeScale = 1f;
        AudioManager.Instance?.StopEngineLoop();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}