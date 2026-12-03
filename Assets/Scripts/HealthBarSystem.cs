using UnityEngine;

public class HealthBarSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;
    private GameUI gameUI;
    
    void Start()
    {
        currentHealth = maxHealth;
        gameUI = FindAnyObjectByType<GameUI>();

        if (gameUI != null)
        {
            gameUI.UpdateHearts(currentHealth);
        }
    }

    public void TakeDamage()
    {
        if (currentHealth <= 0) return;
        
        currentHealth--;

        if (gameUI != null)
        {
            gameUI.UpdateHearts(currentHealth);
        }
        
        Debug.Log("Health: " + currentHealth);

        if (currentHealth == 0)
        {
            Debug.Log("Player has not health left!");
        }
    }  
}
