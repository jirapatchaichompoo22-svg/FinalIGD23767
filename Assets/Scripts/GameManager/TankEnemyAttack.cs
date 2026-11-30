
using UnityEngine;

public class TankEnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 3f;
    public float damage = 10f;
    public float attackCooldown = 1.5f;

    [Header("Animation")]
    public string attackTrigger = "Attack";

    private Transform player;
    private TankHealth playerHealth;
    private Animator animator;
    private float nextAttackTime;

    private void Awake()
    {
        // ค้นหา Animator ในตัว Enemy และ Object ลูก
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        // ค้นหา Player จาก Tag
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogError("ไม่พบ Player! กรุณาตั้ง Tag เป็น Player");
            return;
        }

        player = playerObject.transform;

        // ค้นหา TankHealth ใน Player และ Object ลูก/แม่
        playerHealth = playerObject.GetComponent<TankHealth>();

        if (playerHealth == null)
            playerHealth = playerObject.GetComponentInChildren<TankHealth>();

        if (playerHealth == null)
            playerHealth = playerObject.GetComponentInParent<TankHealth>();

        if (playerHealth == null)
        {
            Debug.LogError("ไม่พบ TankHealth ของ Player");
            return;
        }

        Debug.Log("Enemy พร้อมโจมตี Player");
    }

    private void Update()
    {
        if (player == null || playerHealth == null)
            return;

        if (playerHealth.IsDead)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.GameEnded)
            return;

        // คำนวณระยะห่างบนพื้น XZ ไม่รวมความสูง Y
        Vector3 enemyPosition = transform.position;
        Vector3 playerPosition = player.position;

        enemyPosition.y = 0f;
        playerPosition.y = 0f;

        float distance = Vector3.Distance(
            enemyPosition, playerPosition);

        if (distance <= attackRange &&
            Time.time >= nextAttackTime)
        {
            AttackPlayer();
        }
    }

    private void AttackPlayer()
    {
        nextAttackTime = Time.time + attackCooldown;

        //เล่นAnimation
        if (animator != null)
        {
            animator.SetTrigger(attackTrigger);
        }

        // ทำดาเมจให้ Player
        playerHealth.TakeDamage(damage);

        Debug.Log(
            "Monster โจมตี Player! ดาเมจ: " + damage +
            " | HP Player เหลือ: " + playerHealth.CurrentHealth
);
    }
}
