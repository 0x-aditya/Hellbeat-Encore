using UnityEngine;
using UnityEngine.UI;
public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 50;

    private int currentHealth;
    
    [SerializeField] private Image healthBarFill;


    void Start()
    {
        currentHealth = maxHealth;
    }


    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthBarFill.fillAmount = (float)currentHealth / maxHealth;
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