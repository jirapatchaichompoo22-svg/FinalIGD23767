
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Player Detection")]
    public Transform player;
    public float detectionRange = 8f;

    [Header("Movement")]
    public float chaseSpeed = 5f;
    public float stopDistance = 2.5f;

    [Tooltip("ระยะสุ่มตำแหน่งรอบ Player")]
    public float approachRadius = 2f;

    [Tooltip("ช่วงเวลาอัปเดตเส้นทาง")]
    public float destinationUpdateInterval = 0.25f;

    [Header("Animator")]
    public Animator animator;
    public string speedParameter = "Speed";
    public string RunParameter = "Run";

    private NavMeshAgent agent;
    private bool isChasing;
    private float nextDestinationUpdate;

    // แต่ละ Enemy ที่สร้างจาก Prefab เดียวกันจะสุ่มค่าของตัวเอง
    private float approachAngle;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        // ช่วยให้ Agent แต่ละตัวมีลำดับการหลบหลีกต่างกัน
        agent.avoidancePriority = Random.Range(20, 80);

        // สุ่มทิศทางเข้าหา Player ของ Enemy แต่ละตัว
        approachAngle = Random.Range(0f, 360f);
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        agent.speed = chaseSpeed;
        agent.stoppingDistance = stopDistance;
        agent.autoBraking = true;

        // เริ่มเกมด้วยการยืนนิ่ง
        agent.isStopped = true;
        agent.ResetPath();

        if (player == null)
            Debug.LogError("EnemyAI: ไม่พบ Player Tag!");

        if (animator != null)
        {
            animator.SetBool(RunParameter, false);
            animator.SetFloat(speedParameter, 0f);
        }
    }

    private void Update()
    {
        if (player == null || !agent.isOnNavMesh)
            return;

        // หยุดการเคลื่อนที่เมื่อเกมจบหรือหยุดชั่วคราว
        if (GameManager.Instance != null &&
            (GameManager.Instance.GameEnded ||
             GameManager.Instance.IsPaused))
        {
            agent.isStopped = true;
            UpdateAnimation();
            return;
        }

        Vector3 enemyPosition = transform.position;
        Vector3 playerPosition = player.position;

        enemyPosition.y = 0f;
        playerPosition.y = 0f;

        float distance = Vector3.Distance(
            enemyPosition,
            playerPosition
        );

        // เริ่มไล่เมื่อ Player เข้ามาในระยะตรวจจับ
        if (!isChasing && distance <= detectionRange)
        {
            isChasing = true;
            agent.isStopped = false;
            nextDestinationUpdate = 0f;

            Debug.Log(name + ": เริ่มไล่ Player!");
        }

        if (!isChasing)
        {
            UpdateAnimation();
            return;
        }

        // หยุดเมื่อเข้าใกล้ระยะที่กำหนด
        if (distance <= stopDistance)
        {
            if (!agent.isStopped)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }

            UpdateAnimation();
            return;
        }

        // ไม่สั่ง SetDestination ทุกเฟรม
        if (Time.time >= nextDestinationUpdate)
        {
            UpdateApproachPosition();
            nextDestinationUpdate =
                Time.time + destinationUpdateInterval;
        }

        if (agent.isStopped)
            agent.isStopped = false;

        UpdateAnimation();
    }

    private void UpdateApproachPosition()
    {
        Vector3 offset = new Vector3(
            Mathf.Sin(approachAngle * Mathf.Deg2Rad),
            0f,
            Mathf.Cos(approachAngle * Mathf.Deg2Rad)
        ) * approachRadius;

        Vector3 targetPosition = player.position + offset;

        // ตรวจสอบว่าจุดหมายอยู่บน NavMesh
        if (NavMesh.SamplePosition(
            targetPosition,
            out NavMeshHit hit,
            approachRadius + 2f,
            NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
        else
        {
            // หากหาจุดหมายไม่ได้ ให้ไล่ Player โดยตรง
            agent.SetDestination(player.position);
        }
    }

    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        float speed = agent.velocity.magnitude;

        animator.SetFloat(speedParameter, speed);
        animator.SetBool(
            RunParameter,
            isChasing && !agent.isStopped && speed > 0.1f
        );
    }
}
