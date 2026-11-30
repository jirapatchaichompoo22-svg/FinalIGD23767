
using UnityEngine;
using System.Collections.Generic;

public class TankShellProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float damage = 40f;
    public float speed = 20f;
    public float explosionRadius = 4f;
    public float lifeTime = 5f;

    [Header("Explosion Effect")]
    public GameObject explosionEffect;

    private Rigidbody rb;
    private bool exploded;
    private GameObject owner;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, lifeTime);
    }

    // กำหนดรถถังที่ยิงกระสุนออกมา
    public void SetOwner(GameObject projectileOwner)
    {
        owner = projectileOwner;

        if (owner == null)
            return;

        Collider[] projectileColliders =
            GetComponentsInChildren<Collider>(true);

        Collider[] ownerColliders =
            owner.GetComponentsInChildren<Collider>(true);

        foreach (Collider projectileCollider in projectileColliders)
        {
            if (projectileCollider == null)
                continue;

            foreach (Collider ownerCollider in ownerColliders)
            {
                if (ownerCollider == null)
                    continue;

                Physics.IgnoreCollision(
                    projectileCollider,
                    ownerCollider,
                    true
                );
            }
        }
    }

    private void Start()
    {
        if (rb == null)
        {
            Debug.LogError(
                "TankShellProjectile ต้องมี Rigidbody: " +
                gameObject.name
            );
            return;
        }

        rb.useGravity = false;
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = transform.forward * speed;
#else
        rb.velocity = transform.forward * speed;
#endif
    }

    private bool IsOwnerCollider(Collider other)
    {
        if (owner == null || other == null)
            return false;

        Transform otherTransform = other.transform;
        Transform ownerTransform = owner.transform;

        return otherTransform == ownerTransform ||
               otherTransform.IsChildOf(ownerTransform);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsOwnerCollider(other))
            return;

        Explode();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (IsOwnerCollider(collision.collider))
            return;

        Explode();
    }

    private void Explode()
    {
        if (exploded)
            return;

        exploded = true;

        Vector3 center = transform.position;

        if (explosionEffect != null)
        {
            Instantiate(
                explosionEffect,
                center,
                Quaternion.identity
            );
        }

        Collider[] hits = Physics.OverlapSphere(
            center,
            explosionRadius
        );

        // ป้องกันดาเมจซ้ำจากหลาย Collider
        HashSet<EnemyhealthBar> damagedHPBars =
            new HashSet<EnemyhealthBar>();

        HashSet<TankHealth> damagedEnemies =
            new HashSet<TankHealth>();

        HashSet<MissionObjectHealth> damagedMissionObjects =
            new HashSet<MissionObjectHealth>();

        foreach (Collider hit in hits)
        {
            if (hit == null)
                continue;

            if (IsOwnerCollider(hit))
                continue;

            // 1. วัตถุภารกิจ
            MissionObjectHealth missionTarget =
                hit.GetComponentInParent<MissionObjectHealth>();

            if (missionTarget != null &&
                !missionTarget.IsDestroyed)
            {
                if (damagedMissionObjects.Add(missionTarget))
                {
                    missionTarget.TakeDamage(damage);
                }

                continue;
            }

            // 2. ระบบ HP Bar ของศัตรู
            EnemyhealthBar enemyHP =
                hit.GetComponentInParent<EnemyhealthBar>();

            if (enemyHP != null)
            {
                if (damagedHPBars.Add(enemyHP))
                {
                    enemyHP.TakeDamage(damage);
                }

                continue;
            }

            // 3. ระบบ TankHealth เดิม
            TankHealth health =
                hit.GetComponentInParent<TankHealth>();

            if (health == null)
                continue;

            if (!health.CompareTag("Enemy"))
                continue;

            if (damagedEnemies.Add(health))
            {
                health.TakeDamage(damage);
            }
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            explosionRadius
        );
    }
}
