using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    [SerializeField] private Image healthBarFill;      // Image Type must be "Filled"
    [SerializeField] private PlayerAttack playerAttack; // for block check
    [SerializeField] private float aimHeight = 1f;      // where enemies aim on the player

    private int currentHealth;

    public Vector3 AimPoint => transform.position + Vector3.up * aimHeight;

    void Start()
    {
        currentHealth = maxHealth;
        if (!playerAttack) playerAttack = GetComponent<PlayerAttack>();
        UpdateBar();
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        // Holding block negates the hit
        if (playerAttack && playerAttack.IsBlocking)
        {
            if (HitFeedback.Instance) HitFeedback.Instance.Show("Blocked");
            Debug.Log("Attack blocked");
            return;
        }

        currentHealth = Mathf.Max(currentHealth - damage, 0);
        Debug.Log("Player Health: " + currentHealth);
        UpdateBar();

        if (currentHealth <= 0) Die();
    }

    private void UpdateBar()
    {
        if (healthBarFill)
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
    }

    void Die()
    {
        Debug.Log("Player Died");
        GameManager.Instance.EndGame();
    }
}