
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class AttackHitbox : MonoBehaviour
{
    public int damage = 25;
    public LayerMask enemyLayer;

    private BoxCollider _box;

    private readonly HashSet<EnemyHealth> _alreadyHit =
        new HashSet<EnemyHealth>();

    void Awake()
    {
        _box = GetComponent<BoxCollider>();
    }

    public void DealDamage()
    {
        // Prevent damage while paused.
        if (Time.timeScale == 0f)
            return;

        if (_box == null)
            _box = GetComponent<BoxCollider>();

        if (_box == null)
            return;

        Vector3 center = transform.TransformPoint(_box.center);

        Vector3 halfExtents = Vector3.Scale(
            _box.size * 0.5f,
            Abs(transform.lossyScale)
        );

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

            if (health == null)
                health = hit.GetComponentInParent<EnemyHealth>();

            if (health != null && _alreadyHit.Add(health))
            {
                health.TakeDamage(damage);
            }
        }
    }

    private static Vector3 Abs(Vector3 v)
    {
        return new Vector3(
            Mathf.Abs(v.x),
            Mathf.Abs(v.y),
            Mathf.Abs(v.z)
        );
    }

    private void OnDrawGizmosSelected()
    {
        BoxCollider box = GetComponent<BoxCollider>();

        if (box == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.matrix = Matrix4x4.TRS(
            transform.TransformPoint(box.center),
            transform.rotation,
            transform.lossyScale
        );

        Gizmos.DrawWireCube(Vector3.zero, box.size);
    }
}
