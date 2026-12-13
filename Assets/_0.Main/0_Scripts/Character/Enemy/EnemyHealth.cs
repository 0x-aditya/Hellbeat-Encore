using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 50;
    [SerializeField] private Image healthBarFill;
    [SerializeField] private Animator animator;
    
    private int currentHealth;
    private bool _dead;

    void Start()
    {
        currentHealth = maxHealth;
        if (!animator) animator = GetComponentInChildren<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (_dead) return;

        currentHealth -= damage;

        if (healthBarFill)
            healthBarFill.fillAmount = Mathf.Clamp01((float)currentHealth / maxHealth);

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        GameManager.Instance.UpdateScore2(100);
        _dead = true;

        AttackPlayer attack = GetComponent<AttackPlayer>();

        if (EnemyManager.Instance)
            EnemyManager.Instance.OnEnemyDied(attack);

        if (attack)
        {
            attack.enabled = false;
        }

        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = false;


        Destroy(gameObject);
    }
}