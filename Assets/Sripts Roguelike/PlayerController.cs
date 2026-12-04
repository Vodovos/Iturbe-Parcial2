using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("--- ScriptableObject de Estadísticas ---")]
    [SerializeField] private PlayerStatsSO stats;

    [Header("--- Referencias ---")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private Camera mainCamera;

    // Multiplicadores acumulativos modificados por UpgradeData
    public float SpeedMultiplier { get; private set; } = 1f;
    public float DamageMultiplier { get; private set; } = 1f;
    public float HealthMultiplier { get; private set; } = 1f;
    public float AttackSpeedMultiplier { get; private set; } = 1f;

    // Propiedades calculadas desde el SO
    public float CurrentMaxHealth => (stats != null ? stats.baseMaxHealth : 100f) * HealthMultiplier;
    public float CurrentDamage => (stats != null ? stats.baseDamage : 10f) * DamageMultiplier;
    public float CurrentMoveSpeed => (stats != null ? stats.baseMoveSpeed : 8f) * SpeedMultiplier;
    public float CurrentFireRate => (stats != null ? stats.baseFireRate : 0.2f) / AttackSpeedMultiplier;
    public float CurrentHealth { get; private set; }

    // Eventos para UI y Audio
    public static event Action<float, float> OnHealthChanged;
    public static event Action OnPlayerDied;
    public static event Action OnPlayerShot;
    public static event Action OnPlayerDamaged;

    private Rigidbody rb;
    private DamageFlash damageFlash;
    private Vector3 moveInput;
    private Vector3 aimDirection;
    private float nextFireTime;
    private float lastDamageTime;
    private bool isDead;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (mainCamera == null) mainCamera = Camera.main;

        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.useGravity = true;
        damageFlash = GetComponent<DamageFlash>();
        if (damageFlash == null) damageFlash = gameObject.AddComponent<DamageFlash>();
    }

    void Start()
    {
        CurrentHealth = CurrentMaxHealth;
        aimDirection = transform.forward;
        OnHealthChanged?.Invoke(CurrentHealth, CurrentMaxHealth);
    }

    void Update()
    {
        if (isDead || Time.timeScale == 0f) return;

        HandleInput();
        HandleAiming();
        HandleAutoShooting();
    }

    void FixedUpdate()
    {
        if (isDead)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        rb.linearVelocity = new Vector3(
            moveInput.x * CurrentMoveSpeed,
            rb.linearVelocity.y,
            moveInput.z * CurrentMoveSpeed
        );
    }

    private void HandleInput()
    {
        Vector2 input2D = Vector2.zero;

        // 1. Lectura de Gamepad (Stick Izquierdo o D-Pad)
        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.leftStick.ReadValue();
            Vector2 dpad = Gamepad.current.dpad.ReadValue();
            input2D = stick.sqrMagnitude > 0.05f ? stick : dpad;
        }

        // 2. Lectura de Teclado (WASD / Flechas) si no se usa el stick
        if (input2D.sqrMagnitude < 0.05f && Keyboard.current != null)
        {
            float x = 0f;
            float z = 0f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) z -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) z += 1f;
            input2D = new Vector2(x, z);
        }

        moveInput = new Vector3(input2D.x, 0f, input2D.y).normalized;
    }

    private void HandleAiming()
    {
        bool aimedWithStick = false;

        // 1. Apuntado con Stick Derecho del Joystick (Twin-Stick)
        if (Gamepad.current != null)
        {
            Vector2 rightStick = Gamepad.current.rightStick.ReadValue();
            if (rightStick.sqrMagnitude > 0.15f)
            {
                aimDirection = new Vector3(rightStick.x, 0f, rightStick.y).normalized;
                transform.rotation = Quaternion.LookRotation(aimDirection);
                aimedWithStick = true;
            }
        }

        // 2. Apuntado con Mouse (si no se está moviendo el stick derecho)
        if (!aimedWithStick && Mouse.current != null && mainCamera != null)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay(mousePos);
            Plane groundPlane = new Plane(Vector3.up, transform.position);

            if (groundPlane.Raycast(ray, out float rayDistance))
            {
                Vector3 hitPoint = ray.GetPoint(rayDistance);
                Vector3 lookDir = new Vector3(hitPoint.x, transform.position.y, hitPoint.z) - transform.position;
                if (lookDir.sqrMagnitude > 0.001f)
                {
                    aimDirection = lookDir.normalized;
                    transform.rotation = Quaternion.LookRotation(aimDirection);
                }
            }
        }
    }

    private void HandleAutoShooting()
    {
        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + CurrentFireRate;
        }
    }

    private void Shoot()
    {
        if (stats == null || stats.projectilePrefab == null || firePoint == null) return;

        Quaternion bulletRotation = aimDirection.sqrMagnitude > 0.001f
            ? Quaternion.LookRotation(aimDirection)
            : transform.rotation;

        GameObject bulletObj = Instantiate(stats.projectilePrefab, firePoint.position, bulletRotation);

        if (bulletObj.TryGetComponent<Projectile>(out var projectile))
        {
            projectile.Initialize(CurrentDamage, stats.projectileSpeed, stats.projectileLifetime, fromEnemy: false);
        }

        OnPlayerShot?.Invoke();
    }

    public void TakeDamage(float amount)
    {
        float invuln = stats != null ? stats.invulnerabilityDuration : 0.5f;
        if (isDead || Time.time < lastDamageTime + invuln) return;

        lastDamageTime = Time.time;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, CurrentMaxHealth);
        OnPlayerDamaged?.Invoke();
        if (damageFlash != null) damageFlash.TriggerFlash(3, 0.06f);
        if (CurrentHealth <= 0f) 
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector3.zero;
        OnPlayerDied?.Invoke();

        if (TryGetComponent<Collider>(out var col)) col.enabled = false;
        if (TryGetComponent<MeshRenderer>(out var mesh)) mesh.enabled = false;
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<SimpleEnemyController>(out var enemy))
        {
            TakeDamage(enemy.ContactDamage);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent<SimpleEnemyController>(out var enemy))
        {
            TakeDamage(enemy.ContactDamage);
        }
    }

    public void AddSpeedMultiplier(float amount) => SpeedMultiplier += amount;
    public void AddDamageMultiplier(float amount) => DamageMultiplier += amount;
    public void AddAttackSpeedMultiplier(float amount) => AttackSpeedMultiplier += amount;

    public void AddHealthMultiplier(float amount)
    {
        float baseHP = stats != null ? stats.baseMaxHealth : 100f;
        HealthMultiplier += amount;
        CurrentHealth += baseHP * amount;
        OnHealthChanged?.Invoke(CurrentHealth, CurrentMaxHealth);
    }
}