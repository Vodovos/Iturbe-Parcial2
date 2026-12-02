using UnityEngine;

public class RaceCheckpoint : MonoBehaviour
{
    public bool isFinishLine = false;
    public int checkpointOrder = 0; // 0 para el 1ro, 1 para el 2do, 2 para el 3ro...

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (isFinishLine)
        {
            RaceManager.Instance?.ReachFinishLine();
        }
        else
        {
            RaceManager.Instance?.ReachCheckpoint(checkpointOrder);
        }
    }
}