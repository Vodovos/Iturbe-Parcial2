using System.Collections;
using UnityEngine;

public enum DamageType { Corte, Contundente, Perforante }
public enum CombatState { Exploration, PlayerTurn, EnemyTurn, Resolution }

public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance;

    [Header("Datos de Combate")]
    public CombatState currentState;
    public DamageType enemyWeakness;
    public int enemyMaxHP = 40;
    public int enemyCurrentHP;
    public int enemyDamage = 15;
    private bool isDefending = false;
    private OverworldEnemy currentEnemyRef;
    private bool hasExtraTurn = false;

    private Transform mainCamTransform;
    private CameraFollow cameraFollowScript;
    private MonoBehaviour playerMovementScript;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (Camera.main != null)
        {
            mainCamTransform = Camera.main.transform;
            cameraFollowScript = Camera.main.GetComponent<CameraFollow>();
        }
        currentState = CombatState.Exploration;
    }

    void OnDestroy()
    {
        StopAllCoroutines();
    }

    public void StartCombat(OverworldEnemy enemy)
    {
        if (currentState != CombatState.Exploration) return;

        currentEnemyRef = enemy;
        enemyCurrentHP = enemyMaxHP;
        hasExtraTurn = false;
        isDefending = false;

        enemyWeakness = (DamageType)Random.Range(0, 3);
        Debug.Log($"¡Combate iniciado! El enemigo es débil a: {enemyWeakness}");

        if (cameraFollowScript != null) cameraFollowScript.isInCombat = true;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerMovementScript = playerObj.GetComponent<PlayerMovement>();
            if (playerMovementScript != null) playerMovementScript.enabled = false;

            if (mainCamTransform != null)
            {
                Vector3 midpoint = (playerObj.transform.position + enemy.transform.position) / 2f;
                mainCamTransform.position = midpoint + new Vector3(0f, 3f, -4f);
                mainCamTransform.LookAt(midpoint + Vector3.up * 1f);
            }
        }

        UIManager.Instance.ShowBattleUI(true);
        UpdateUIValues();
        SetPlayerTurn();
    }

    void SetPlayerTurn()
    {
        currentState = CombatState.PlayerTurn;
        UIManager.Instance.ShowBattleUI(true);
        UIManager.Instance.SetTurnIndicator("¡Tu Turno!");
    }

    void SetEnemyTurn()
    {
        currentState = CombatState.EnemyTurn;
        UIManager.Instance.SetTurnIndicator("Turno Enemigo...");
        StartCoroutine(EnemyTurnRoutine());
    }

    void UpdateUIValues()
    {
        UIManager.Instance.UpdateHealthBars(GameManager.Instance.currentHP, GameManager.Instance.maxHP, enemyCurrentHP, enemyMaxHP);
    }

    public void ExecuteAction(CombatAction action)
    {
        if (currentState != CombatState.PlayerTurn) return;

        currentState = CombatState.Resolution;
        AudioManager.Instance?.PlayUIClick();
        StartCoroutine(PlayerActionRoutine(action));
    }

    IEnumerator PlayerActionRoutine(CombatAction action)
    {
        yield return new WaitForSeconds(0.4f);

        bool hitWeakness = false;

        if (action.isDefense)
        {
            isDefending = true;
            AudioManager.Instance?.PlayShield();
        }
        else
        {
            switch (action.damageType)
            {
                case DamageType.Corte:
                    AudioManager.Instance?.PlaySlashAttack();
                    break;
                case DamageType.Contundente:
                    AudioManager.Instance?.PlayBluntAttack();
                    break;
                case DamageType.Perforante:
                    AudioManager.Instance?.PlayPierceAttack();
                    break;
            }

            int finalDamage = action.baseDamage;
            if (action.damageType == enemyWeakness)
            {
                finalDamage *= 2;
                hitWeakness = true;
            }

            AudioManager.Instance?.PlayEnemyDamaged();
            if (currentEnemyRef != null)
            {
                int flashes = hitWeakness ? 3 : 2;
                float duration = hitWeakness ? 0.06f : 0.08f;
                StartCoroutine(FlashRedRoutine(currentEnemyRef.gameObject, flashes, duration));
            }

            enemyCurrentHP -= finalDamage;
            UpdateUIValues();

            if (enemyCurrentHP <= 0)
            {
                yield return new WaitForSeconds(0.35f);
                EndCombat(true);
                yield break;
            }
        }

        yield return new WaitForSeconds(0.8f);

        if (hitWeakness && !hasExtraTurn)
        {
            hasExtraTurn = true;
            UIManager.Instance.SetTurnIndicator("¡Debilitado! ¡Turno Extra!");
            yield return new WaitForSeconds(1f);
            SetPlayerTurn();
        }
        else
        {
            hasExtraTurn = false;
            SetEnemyTurn();
        }
    }

    IEnumerator EnemyTurnRoutine()
    {
        yield return new WaitForSeconds(1.2f);

        int enemyDamage = 15;
        if (isDefending)
        {
            enemyDamage /= 2;
            isDefending = false;
        }

        AudioManager.Instance?.PlayPlayerDamaged();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            StartCoroutine(FlashRedRoutine(playerObj));
        }

        GameManager.Instance.currentHP -= enemyDamage;
        UpdateUIValues();

        yield return new WaitForSeconds(0.8f);

        if (GameManager.Instance.currentHP <= 0)
        {
            UIManager.Instance.ShowBattleUI(false);
            GameManager.Instance.TriggerGameOver();
            yield break;
        }

        SetPlayerTurn();
    }

    void EndCombat(bool playerWon)
    {
        currentState = CombatState.Exploration;
        UIManager.Instance.ShowBattleUI(false);

        if (cameraFollowScript != null)
        {
            cameraFollowScript.isInCombat = false;
        }

        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = true;
        }

        if (playerWon)
        {
            currentEnemyRef.Defeated();
            GameManager.Instance.RegisterEnemyDefeated();
        }
    }

    IEnumerator FlashRedRoutine(GameObject target, int flashes = 2, float flashDuration = 0.08f)
    {
        if (target == null) yield break;

        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
        Material[] mats = new Material[renderers.Length];
        Color[] originalColors = new Color[renderers.Length];
        bool[] usesBaseColor = new bool[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            mats[i] = renderers[i].material;
            if (mats[i].HasProperty("_BaseColor"))
            {
                usesBaseColor[i] = true;
                originalColors[i] = mats[i].GetColor("_BaseColor");
            }
            else if (mats[i].HasProperty("_Color"))
            {
                usesBaseColor[i] = false;
                originalColors[i] = mats[i].color;
            }
        }

        for (int f = 0; f < flashes; f++)
        {
            for (int i = 0; i < mats.Length; i++)
            {
                if (usesBaseColor[i]) mats[i].SetColor("_BaseColor", Color.red);
                else if (mats[i].HasProperty("_Color")) mats[i].color = Color.red;
            }

            yield return new WaitForSeconds(flashDuration);

            for (int i = 0; i < mats.Length; i++)
            {
                if (usesBaseColor[i]) mats[i].SetColor("_BaseColor", originalColors[i]);
                else if (mats[i].HasProperty("_Color")) mats[i].color = originalColors[i];
            }

            yield return new WaitForSeconds(flashDuration);
        }
    }
}