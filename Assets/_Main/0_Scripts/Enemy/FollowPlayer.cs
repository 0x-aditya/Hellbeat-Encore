
using UnityEngine;
using UnityEngine.AI;

public class FollowPlayer : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Attack")]
    [SerializeField] private float attackWindup = 0.5f;

    [Header("Animation")]
    [SerializeField] private AttackPlayer attackPlayer;

    private NavMeshAgent _agent;

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();

        if (attackPlayer == null)
        {
            attackPlayer = GetComponent<AttackPlayer>();
        }

        if (target == null)
        {
            PlayerHealth player = FindAnyObjectByType<PlayerHealth>();

            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    void Update()
    {
        if (target == null || _agent == null || attackPlayer == null)
            return;

        if (!_agent.isOnNavMesh)
            return;

        // Check if the player is close enough to attack.
        if (attackPlayer.IsInRange)
        {
            // Stop moving while attacking.
            _agent.isStopped = true;

            // Play idle animation while standing still.
            attackPlayer.SetRunning(false);

            // Face the player.
            Vector3 direction = target.position - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion rotation = Quaternion.LookRotation(direction);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    rotation,
                    10f * Time.deltaTime
                );
            }

            // Start punching when not already attacking.
            if (!attackPlayer.IsAttacking)
            {
                attackPlayer.BeginAttack(attackWindup);
            }
        }
        else
        {
            // Follow the player.
            _agent.isStopped = false;
            _agent.SetDestination(target.position);

            // Play running animation.
            bool isRunning = _agent.velocity.sqrMagnitude > 0.1f;

            attackPlayer.SetRunning(isRunning);
        }
    }
}
