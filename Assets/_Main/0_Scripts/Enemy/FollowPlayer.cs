using UnityEngine;
using UnityEngine.AI;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform target;
    private NavMeshAgent _agent;

    void Start() => _agent = GetComponent<NavMeshAgent>();

    void Update()
    {
        if (target != null) _agent.SetDestination(target.position);
    }
}