using UnityEngine;




public class EnemyDamage : MonoBehaviour
{
    //public int heavyDamage = 30;

    public int damage = 20;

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


        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);

            hasHit = true;

            Debug.Log("Enemy damaged player");

        }


    }


}
