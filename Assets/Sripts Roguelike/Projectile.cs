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
            // Bala disparada por un enemigo: daña al jugador e ignora otros enemigos
            if (other.TryGetComponent<PlayerController>(out var player))
            {
                player.TakeDamage(damage);
                Destroy(gameObject);
            }
            else if (!other.GetComponent<SimpleEnemyController>() && !other.GetComponent<Projectile>())
            {
                Destroy(gameObject);
            }
        }
        else
        {
            // Bala disparada por el jugador: daña enemigos e ignora al jugador
            if (other.TryGetComponent<SimpleEnemyController>(out var enemy))
            {
                enemy.TakeDamage(damage);
                Destroy(gameObject);
            }
            else if (!other.CompareTag("Player") && !other.GetComponent<Projectile>())
            {
                Destroy(gameObject);
            }
        }
    }
}