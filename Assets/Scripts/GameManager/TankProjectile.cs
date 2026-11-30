
using UnityEngine;

public class TankProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float damage = 20f;
    public float speed = 25f;
    public string targetTag = "Enemy";
    public float lifeTime = 5f;

    private Rigidbody rb;
    private bool hasHit;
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
                "TankProjectile ต้องมี Rigidbody: " + gameObject.name
            );
            return;
        }

        // ป้องกันแรงโน้มถ่วงทำให้กระสุนตก
        rb.useGravity = false;

        // ตั้งค่าความเร็วกระสุน
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = transform.forward * speed;
#else
        rb.velocity = transform.forward * speed;
#endif
    }

    private void OnTriggerEnter(Collider other)
    {
        HitTarget(other);
    }

    private void OnCollisionEnter(Collision collision)
    {
        HitTarget(collision.collider);
    }

    // ตรวจสอบว่า Collider เป็นส่วนหนึ่งของรถถังผู้ยิงหรือไม่
    private bool IsOwnerCollider(Collider other)
    {
        if (owner == null || other == null)
            return false;

        Transform otherTransform = other.transform;
        Transform ownerTransform = owner.transform;

        return otherTransform == ownerTransform ||
               otherTransform.IsChildOf(ownerTransform);
    }

    // ตรวจสอบเป้าหมายและทำดาเมจ
    private void HitTarget(Collider other)
    {
        if (hasHit || other == null)
            return;

        // ไม่ให้กระสุนทำงานกับรถถังผู้ยิง
        if (IsOwnerCollider(other))
            return;

        // 1. ตรวจสอบวัตถุภารกิจ
        MissionObjectHealth missionTarget =
            other.GetComponentInParent<MissionObjectHealth>();

        if (missionTarget != null && !missionTarget.IsDestroyed)
        {
            hasHit = true;

            missionTarget.TakeDamage(damage);

            Destroy(gameObject);
            return;
        }

        // 2. ตรวจสอบ HP Bar ของศัตรู
        EnemyhealthBar enemyHP =
            other.GetComponentInParent<EnemyhealthBar>();

        if (enemyHP != null)
        {
            hasHit = true;

            enemyHP.TakeDamage(damage);

            Debug.Log(
                "Projectile damaged enemy: " +
                enemyHP.gameObject.name +
                " | Damage: " + damage
            );

            Destroy(gameObject);
            return;
        }

        // 3. ตรวจสอบระบบ TankHealth เดิม
        TankHealth health =
            other.GetComponentInParent<TankHealth>();

        if (health == null)
            return;

        if (!health.CompareTag(targetTag))
            return;

        hasHit = true;

        Debug.Log(
            "Damage target: " + health.gameObject.name +
            " | Damage: " + damage
        );

        health.TakeDamage(damage);

        Destroy(gameObject);
    }
}
