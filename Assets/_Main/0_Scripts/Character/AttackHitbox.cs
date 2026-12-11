using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class AttackHitbox : MonoBehaviour
{
    public int damage = 25;
    public LayerMask enemyLayer;

    private BoxCollider _box;
    private readonly HashSet<EnemyHealth> _alreadyHit = new HashSet<EnemyHealth>();

    void Awake()
    {
        _box = GetComponent<BoxCollider>();
    }

    public void DealDamage()
    {
        print("checkpoint3");
        if (!_box) _box = GetComponent<BoxCollider>();

        Vector3 center = transform.TransformPoint(_box.center);
        Vector3 halfExtents = Vector3.Scale(_box.size * 0.5f, Abs(transform.lossyScale));

        Collider[] hits = Physics.OverlapBox(
            center,
            halfExtents,
            transform.rotation,
            enemyLayer,
            QueryTriggerInteraction.Ignore
        );

        _alreadyHit.Clear();

        foreach (Collider hit in hits)
        {
            EnemyHealth health = hit.GetComponent<EnemyHealth>();
            print("checkpoin4");
            if (health != null)
            {
                health.TakeDamage(damage);
            }
        }
    }

    private static Vector3 Abs(Vector3 v)
    {
        return new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
    }

    private void OnDrawGizmosSelected()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (!box) return;

        Gizmos.color = Color.red;
        Gizmos.matrix = Matrix4x4.TRS(
            transform.TransformPoint(box.center),
            transform.rotation,
            transform.lossyScale
        );
        Gizmos.DrawWireCube(Vector3.zero, box.size);
    }
}