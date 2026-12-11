using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 50;

    private int currentHealth;


    void Start()
    {
        currentHealth = maxHealth;
    }


    public void TakeDamage(int damage)
    {
        print("checkpoint2");
        currentHealth -= damage;

        Debug.Log(gameObject.name + " Health: " + currentHealth);


        if (currentHealth <= 0)
        {
            Die();
        }
    }


    void Die()
    {
        Debug.Log(gameObject.name + " Died");

        Destroy(gameObject);
    }
}