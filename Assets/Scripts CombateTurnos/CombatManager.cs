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

    [Header("Escenario de Combate (Estilo Final Fantasy)")]
    public Transform playerCombatSpot;
    public Transform enemyCombatSpot;
    public Transform combatCameraSpot;
    public float attackDashDuration = 0.2f;
    public float attackStopDistance = 1.3f;

    private Transform mainCamTransform;
    private CameraFollow cameraFollowScript;
    private MonoBehaviour playerMovementScript;
    private Transform playerTransform;
    private Vector3 playerOriginalPos;
    private Quaternion playerOriginalRot;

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
            playerTransform = playerObj.transform;
            playerMovementScript = playerObj.GetComponent<PlayerMovement>();
            if (playerMovementScript != null) playerMovementScript.enabled = false;

            SetupCombatArena(playerTransform, enemy.transform);
        }

        UIManager.Instance.ShowBattleUI(true);
        UpdateUIValues();
        SetPlayerTurn();
    }

    void SetupCombatArena(Transform player, Transform enemy)
    {
        playerOriginalPos = player.position;
        playerOriginalRot = player.rotation;

        if (playerCombatSpot != null && enemyCombatSpot != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            player.position = playerCombatSpot.position;
            enemy.position = enemyCombatSpot.position;

            Vector3 lookAtEnemy = new Vector3(enemyCombatSpot.position.x, playerCombatSpot.position.y, enemyCombatSpot.position.z);
            Vector3 lookAtPlayer = new Vector3(playerCombatSpot.position.x, enemyCombatSpot.position.y, playerCombatSpot.position.z);
            player.LookAt(lookAtEnemy);
            enemy.LookAt(lookAtPlayer);

            if (cc != null) cc.enabled = true;
        }

        if (mainCamTransform != null)
        {
            if (combatCameraSpot != null)
            {
                mainCamTransform.position = combatCameraSpot.position;
                mainCamTransform.rotation = combatCameraSpot.rotation;
            }
            else
            {
                Vector3 midpoint = (player.position + enemy.position) / 2f;
                mainCamTransform.position = midpoint + new Vector3(0f, 3f, -5.5f);
                mainCamTransform.LookAt(midpoint + Vector3.up * 1f);
            }
        }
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
        yield return new WaitForSeconds(0.2f);

        bool hitWeakness = false;

        if (action.isDefense)
        {
            isDefending = true;
            AudioManager.Instance?.PlayShield();
            UIManager.Instance.SetTurnIndicator("¡Posición defensiva!");
            yield return new WaitForSeconds(0.5f);
        }
        else
        {
            Transform enemyTrans = currentEnemyRef != null ? currentEnemyRef.transform : null;

            yield return StartCoroutine(PerformAttackLunge(playerTransform, enemyTrans, () =>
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
            }));

            if (enemyCurrentHP <= 0)
            {
                yield return new WaitForSeconds(0.35f);
                EndCombat(true);
                yield break;
            }
        }

        yield return new WaitForSeconds(0.45f);

        if (hitWeakness && !hasExtraTurn)
        {
            hasExtraTurn = true;
            UIManager.Instance.SetTurnIndicator("¡Debilitado! ¡Turno Extra!");
            yield return new WaitForSeconds(0.9f);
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
        yield return new WaitForSeconds(0.7f);

        Transform enemyTrans = currentEnemyRef != null ? currentEnemyRef.transform : null;

        yield return StartCoroutine(PerformAttackLunge(enemyTrans, playerTransform, () =>
        {
            int finalEnemyDamage = enemyDamage;
            if (isDefending)
            {
                finalEnemyDamage /= 2;
                isDefending = false;
            }

            AudioManager.Instance?.PlayPlayerDamaged();
            if (playerTransform != null)
            {
                StartCoroutine(FlashRedRoutine(playerTransform.gameObject));
            }

            GameManager.Instance.currentHP -= finalEnemyDamage;
            UpdateUIValues();
        }));

        yield return new WaitForSeconds(0.5f);

        if (GameManager.Instance.currentHP <= 0)
        {
            UIManager.Instance.ShowBattleUI(false);
            GameManager.Instance.TriggerGameOver();
            yield break;
        }

        SetPlayerTurn();
    }

    IEnumerator PerformAttackLunge(Transform attacker, Transform defender, System.Action onImpact)
    {
        if (attacker == null || defender == null)
        {
            onImpact?.Invoke();
            yield break;
        }

        CharacterController cc = attacker.GetComponent<CharacterController>();
        bool hadCC = cc != null && cc.enabled;
        if (hadCC) cc.enabled = false;

        Vector3 startPos = attacker.position;
        Vector3 dir = defender.position - startPos;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) dir.Normalize();

        Vector3 targetPos = defender.position - dir * attackStopDistance;
        targetPos.y = startPos.y;

        float elapsed = 0f;
        while (elapsed < attackDashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / attackDashDuration);
            attacker.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        onImpact?.Invoke();
        yield return new WaitForSeconds(0.14f);

        elapsed = 0f;
        while (elapsed < attackDashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / attackDashDuration);
            attacker.position = Vector3.Lerp(targetPos, startPos, t);
            yield return null;
        }

        attacker.position = startPos;
        if (hadCC) cc.enabled = true;
    }

    void EndCombat(bool playerWon)
    {
        currentState = CombatState.Exploration;
        UIManager.Instance.ShowBattleUI(false);

        if (playerTransform != null && playerCombatSpot != null)
        {
            CharacterController cc = playerTransform.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            playerTransform.position = playerOriginalPos;
            playerTransform.rotation = playerOriginalRot;

            if (cc != null) cc.enabled = true;
        }

        if (cameraFollowScript != null)
        {
            cameraFollowScript.isInCombat = false;
        }

        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = true;
        }

        if (playerWon && currentEnemyRef != null)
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