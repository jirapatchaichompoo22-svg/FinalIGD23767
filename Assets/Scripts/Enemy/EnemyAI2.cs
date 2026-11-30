using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI2 : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float detectionRange = 10f;

    [Header("Chase")]
    [SerializeField] private float attackRange = 1.5f;

    private NavMeshAgent agent;
    private Transform player;

    private bool isChasing = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("EnemyAI: ไม่พบ Player ที่มี Tag = Player");
        }
    }

    private void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // ยังไม่เจอ Player
        if (!isChasing)
        {
            if (distance <= detectionRange)
            {
                isChasing = true;
                Debug.Log("Enemy พบ Player! เริ่มไล่");
            }
            else
            {
                agent.isStopped = true;
                return;
            }
        }


        if (distance > attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
            agent.ResetPath();

            // ตรงนี้ค่อยเพิ่มระบบโจมตีภายหลัง
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );
    }
}