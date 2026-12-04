using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Configuración ScriptableObject")]
    public CarConfigSO carConfig;

    [Header("Motor y Velocidad")]
    public float accelerationForce = 28f;
    public float reverseForce = 16f;
    public float maxSpeed = 32f;
    public float brakeForce = 35f;
    public float naturalDrag = 0.985f;

    [Header("Dirección e Inercia")]
    public float turnSpeed = 110f;
    [Range(0.85f, 0.99f)]
    public float lateralGrip = 0.93f;

    [Header("Vida y Daño por Colisión")]
    public int maxHealth = 100;
    public int currentHealth;
    public float minImpactSpeed = 5f;
    public float damageMultiplier = 2.2f;
    public float hitCooldown = 0.6f;
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;

    private Rigidbody rb;
    private float moveInput;
    private float steerInput;
    private bool isBraking;
    private float lastHitTime = -10f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, -0.45f, 0f);

        if (carConfig != null)
        {
            ApplyConfig(carConfig);
        }
        else
        {
            currentHealth = maxHealth;
        }
    }

    public void ApplyConfig(CarConfigSO config)
    {
        if (config == null) return;

        carConfig = config;
        accelerationForce = config.accelerationForce;
        reverseForce = config.reverseForce;
        maxSpeed = config.maxSpeed;
        brakeForce = config.brakeForce;
        naturalDrag = config.naturalDrag;

        turnSpeed = config.turnSpeed;
        lateralGrip = config.lateralGrip;

        maxHealth = Mathf.RoundToInt(config.maxHealth);
        currentHealth = maxHealth;
        minImpactSpeed = config.minImpactSpeed;
        damageMultiplier = config.damageMultiplier;
        hitCooldown = config.hitCooldown;

        RaceUIManager.Instance?.UpdateHealth(currentHealth, maxHealth);
    }

    void Start()
    {
        AudioManager.Instance?.StartEngineLoop();
    }

    void OnDestroy()
    {
        AudioManager.Instance?.StopEngineLoop();
    }

    void Update()
    {
        if (RaceManager.Instance != null && RaceManager.Instance.isRaceFinished)
        {
            moveInput = 0f;
            steerInput = 0f;
            isBraking = true;
            return;
        }

        ReadInputs();

        float normalizedSpeed = Mathf.Abs(Vector3.Dot(rb.linearVelocity, transform.forward)) / maxSpeed;
        AudioManager.Instance?.UpdateEnginePitch(normalizedSpeed);
    }

    void ReadInputs()
    {
        moveInput = 0f;
        steerInput = 0f;
        isBraking = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveInput += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveInput -= 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) steerInput -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) steerInput += 1f;
            if (Keyboard.current.spaceKey.isPressed) isBraking = true;
        }
    }

    void FixedUpdate()
    {
        ApplyEngine();
        ApplySteering();
        ApplyLateralInertia();
    }

    void ApplyEngine()
    {
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);

        if (isBraking)
        {
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, brakeForce * 0.1f * Time.fixedDeltaTime);
            return;
        }

        if (moveInput > 0f && forwardSpeed < maxSpeed)
        {
            rb.AddForce(transform.forward * (moveInput * accelerationForce), ForceMode.Acceleration);
        }
        else if (moveInput < 0f && forwardSpeed > -maxSpeed * 0.5f)
        {
            rb.AddForce(transform.forward * (moveInput * reverseForce), ForceMode.Acceleration);
        }
        else
        {
            Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z) * naturalDrag;
            rb.linearVelocity = new Vector3(horizontalVel.x, rb.linearVelocity.y, horizontalVel.z);
        }
    }

    void ApplySteering()
    {
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        if (Mathf.Abs(forwardSpeed) < 0.5f) return;

        float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 8f);
        float reverseSign = forwardSpeed >= 0f ? 1f : -1f;
        float turnAmount = steerInput * turnSpeed * speedFactor * reverseSign * Time.fixedDeltaTime;

        Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }

    void ApplyLateralInertia()
    {
        Vector3 forwardVel = transform.forward * Vector3.Dot(rb.linearVelocity, transform.forward);
        Vector3 rightVel = transform.right * Vector3.Dot(rb.linearVelocity, transform.right);

        Vector3 adjustedVel = forwardVel + rightVel * lateralGrip;
        rb.linearVelocity = new Vector3(adjustedVel.x, rb.linearVelocity.y, adjustedVel.z);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (RaceManager.Instance != null && RaceManager.Instance.isRaceFinished) return;
        if (Time.time - lastHitTime < hitCooldown) return;

        if (collision.gameObject.CompareTag("Ground")) return;

        float impactForce = collision.relativeVelocity.magnitude;
        if (impactForce >= minImpactSpeed)
        {
            lastHitTime = Time.time;
            int damage = Mathf.RoundToInt((impactForce - minImpactSpeed + 3f) * damageMultiplier);
            damage = Mathf.Clamp(damage, 5, 45);
            TakeDamage(damage);
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth = Mathf.Max(0, currentHealth - amount);
        AudioManager.Instance?.PlayCrash();
        RaceUIManager.Instance?.UpdateHealth(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            RaceManager.Instance?.TriggerDefeat("¡Vehículo destruido!");
        }
    }

    public float GetCurrentSpeedKmh()
    {
        return new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude * 3.6f;
    }
}