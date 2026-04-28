using UnityEngine;



public class PlayerDamage : MonoBehaviour
{


    public int damage = 25;

    private bool hasHit;



    void OnEnable()
    {

        hasHit = false;


    }

    void OnTriggerEnter(Collider other)
    {

        if (hasHit)
        {
            return;
        }


        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);

            hasHit = true;
        }

    }


}
