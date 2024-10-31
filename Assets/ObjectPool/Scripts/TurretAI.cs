using UnityEngine;

public class TurretAI : MonoBehaviour
{
    public enum TurretType
    {
        Single,
        Dual,
        Catapult
    }

    [Header("Turret stats")]
    [SerializeField] private TurretType turretType;
    [SerializeField] private PoolObjectType bulletType;
    [SerializeField] private float attackDistance;
    [SerializeField] private float shotCoolDown;
    [SerializeField] private float lockSpeed;
    [SerializeField] private Transform turretHead;
    [SerializeField] private Transform muzzleMain;
    [SerializeField] private Transform muzzleSub;
    [SerializeField] private GameObject muzzleEffect;

    private float nextTimeToShoot;
    private GameObject currentTarget;
    private bool shootLeft = true;

    private void Start()
    {
        InvokeRepeating(nameof(CheckForTarget), 0, 1.0f);
        nextTimeToShoot = Time.time;
    }

    private void Update()
    {
        if (currentTarget != null)
        {
            FollowTarget();

            if (Vector3.Distance(transform.position, currentTarget.transform.position) > attackDistance)
            {
                currentTarget = null;
            }
            else
            {
                ShootCheckTrigger();
            }
        }
    }

    private void CheckForTarget()
    {
        Collider[] collidersInRange = Physics.OverlapSphere(transform.position, attackDistance);
        foreach (var collider in collidersInRange)
        {
            if (collider.CompareTag("Player"))
            {
                currentTarget = collider.gameObject;
                break;
            }
        }
    }

    private void FollowTarget()
    {
        Vector3 targetDir = currentTarget.transform.position - turretHead.position;
        targetDir.y = 0;

        turretHead.rotation = Quaternion.RotateTowards(turretHead.rotation,
            Quaternion.LookRotation(targetDir), lockSpeed * Time.deltaTime);
    }

    private void ShootCheckTrigger()
    {
        if (nextTimeToShoot <= Time.time)
        {
            nextTimeToShoot = Time.time + shotCoolDown;
            Shoot();
        }
    }

    private void Shoot()
    {
        Transform shootPoint = shootLeft ? muzzleMain : muzzleSub;
        shootLeft = !shootLeft;

        GameObject bullet = ObjectPool.Instance.GetPooledObject(bulletType);
        bullet.transform.position = shootPoint.position;
        bullet.transform.rotation = Quaternion.LookRotation(currentTarget.transform.position - shootPoint.position);

        // Asignar el objetivo del proyectil
        Projectile projectile = bullet.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.Target = currentTarget.transform; // Asignar el transform del jugador
        }

        bullet.SetActive(true);
        Instantiate(muzzleEffect, shootPoint.position, shootPoint.rotation);
    }
}