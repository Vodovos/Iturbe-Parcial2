using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    private float damage;
    private bool isEnemyProjectile;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    public void Initialize(float damageAmount, float speed, float lifetime, bool fromEnemy = false)
    {
        damage = damageAmount;
        isEnemyProjectile = fromEnemy;
        rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isEnemyProjectile)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(damage);
                Destroy(gameObject);
            }
            else if (!other.isTrigger)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            SimpleEnemyController enemy = other.GetComponentInParent<SimpleEnemyController>();
            if (enemy != null)
            {
                Debug.Log($"[Bullet] Golpeó a {enemy.name} | Daño: {damage}");
                enemy.TakeDamage(damage);
                Destroy(gameObject);
            }
            else if (!other.CompareTag("Player") && !other.isTrigger)
            {
                Destroy(gameObject);
            }
        }
    }
}