
using UnityEngine;

public class TankPlayerShooting : MonoBehaviour
{
    [Header("Shooting")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireCooldown = 0.4f;
    public float projectileDamage = 20f;
    public float projectileSpeed = 25f;

    private float nextFireTime;
    private TankHealth playerHealth;

    private void Awake()
    {
        playerHealth = GetComponentInParent<TankHealth>();
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.GameEnded)
            return;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (Input.GetMouseButton(0) &&
            Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    private void Shoot()
    {
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogError(
                "กรุณากำหนด Projectile Prefab และ Fire Point"
            );
            return;
        }

        GameObject bullet = Instantiate(
            projectilePrefab,
            firePoint.position,
            firePoint.rotation
        );

        TankProjectile projectile =
            bullet.GetComponent<TankProjectile>();

        if (projectile != null)
        {
            projectile.damage = projectileDamage;
            projectile.speed = projectileSpeed;
            projectile.targetTag = "Enemy";
        }
        else
        {
            Debug.LogError(
                "Projectile Prefab ไม่มี TankProjectile"
            );
        }
    }
}
