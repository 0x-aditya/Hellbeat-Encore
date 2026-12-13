
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;


public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 50;

    [SerializeField] private Image healthBarFill;

    [Header("Death Animation")]
    [SerializeField] private float deathAnimationLength = 2f;

    private int currentHealth;
    private Animator _animator;
    private bool _isDead = false;

    void Start()
    {
        currentHealth = maxHealth;

        _animator = GetComponentInChildren<Animator>();

        if (_animator == null)
        {
            Debug.LogError("EnemyHealth: No Animator found on enemy!");
        }

        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = 1f;
        }
    }

    public void TakeDamage(int damage)
    {
        if (_isDead)
            return;

        currentHealth -= damage;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBarFill != null)
        {
            healthBarFill.fillAmount =
                (float)currentHealth / maxHealth;
        }

        Debug.Log(gameObject.name + " Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (_isDead)
            return;

        _isDead = true;
        FollowPlayer followPlayer = GetComponent<FollowPlayer>();

        if (followPlayer != null)
        {
            followPlayer.enabled = false;
        }

        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.isStopped = true;
        }

        Debug.Log(gameObject.name + " Died");

        // Stop the enemy from attacking.
        AttackPlayer attackPlayer = GetComponent<AttackPlayer>();

        if (attackPlayer != null)
        {
            attackPlayer.enabled = false;
        }

        // Play death animation.
        if (_animator != null)
        {
            _animator.ResetTrigger("Punch");
            _animator.SetTrigger("Die");
        }

        // Destroy after the death animation.
        StartCoroutine(DestroyAfterDeath());
    }

    private IEnumerator DestroyAfterDeath()
    {
        yield return new WaitForSeconds(deathAnimationLength);

        Destroy(gameObject);
    }
}
