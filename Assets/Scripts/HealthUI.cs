using UnityEngine;
using UnityEngine.UI;


public class HealthUI : MonoBehaviour
{
    public Slider enemyHealthBar;

    public PlayerHealth playerHealth;

    public EnemyHealth enemyHealth;

    public Slider playerHealthBar;

    

    void Start()
    {
        
    }



    void Update()
    {

        if (playerHealth != null && playerHealthBar != null)
        {

            playerHealthBar.value = playerHealth.currentHealth;

        }


        if (enemyHealth != null && enemyHealthBar != null)
        {

            enemyHealthBar.value = enemyHealth.currentHealth;

        }

    }
}
