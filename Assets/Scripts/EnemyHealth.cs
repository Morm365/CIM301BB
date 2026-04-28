using UnityEngine;




public class EnemyHealth : MonoBehaviour
{

    public int maxHealth = 100;

    public int currentHealth;



    void Start()
    {
        currentHealth = maxHealth;
    }



    public void TakeDamage(int damage)
    {

        currentHealth -= damage;

        if (currentHealth < 0)
        {

            currentHealth = 0;

        }


        Debug.Log("Boss health: " + currentHealth);



        if (currentHealth <= 0)
        {
            Debug.Log("Boss dead");
        }

    }



}
