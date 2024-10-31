using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float shotSpeed;
    [SerializeField] private float maxExplosionTimer;
    [SerializeField] private ParticleSystem explosionEffect;
    [SerializeField] private PoolObjectType objectType;

    private float explosionTimer;
    private Transform target;

    public Transform Target { get => target; set => target = value; }

    private void OnEnable()
    {
        explosionTimer = maxExplosionTimer;
    }

    private void Update()
    {
        explosionTimer -= Time.deltaTime;

        if (explosionTimer <= 0)
        {
            Explode();
        }
        else if (target != null)
        {
            // Calcular la dirección hacia el objetivo
            Vector3 direction = (target.position - transform.position).normalized;

            // Mover el proyectil hacia el objetivo
            transform.position += direction * (shotSpeed * Time.deltaTime);

            // Rotar el proyectil hacia el objetivo
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
        }
    }

    private void Explode()
    {
        Instantiate(explosionEffect, transform.position, transform.rotation);
        ObjectPool.Instance.CoolObject(gameObject, objectType);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Explode();
        }
    }
}
