using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class AttackHitbox : MonoBehaviour
{
    public int damage = 25;
    public LayerMask enemyLayer;

    private readonly HashSet<Collider> _inside = new HashSet<Collider>();
    private readonly HashSet<EnemyHealth> _hitThisSwing = new HashSet<EnemyHealth>();

    void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if ((enemyLayer.value & (1 << other.gameObject.layer)) != 0)
            _inside.Add(other);
        print(other.gameObject.name);
    }

    void OnTriggerExit(Collider other)
    {
        _inside.Remove(other);
    }

    public void DealDamage()
    {
        print(1);
        if (Time.timeScale == 0f)
            return;

        print(2);
        _inside.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);

        _hitThisSwing.Clear();
        
        foreach (Collider c in _inside)
        {
            print(c.gameObject.name);
            EnemyHealth health = c.GetComponent<EnemyHealth>();

            if (health != null && _hitThisSwing.Add(health))
                health.TakeDamage(damage);
            print(health);
        }
    }

    void OnDisable()
    {
        _inside.Clear();
    }
}