using UnityEngine;
using System.Collections;


public class PlayerAttack : MonoBehaviour
{

    public float forwardDistance = 1.5f;

    public float forwardSpeed = 8f;

    public float returnSpeed = 6f;

    private Vector3 startLocalPosition;

    private bool isAttacking;

    public GameObject attackHitbox;

    public EnemyAI enemyAI;


    void Start()
    {

        startLocalPosition = transform.localPosition;

        if (attackHitbox != null)
        {

            attackHitbox.SetActive(false);

        }


    }



    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {

            if (enemyAI != null)
            {
                enemyAI.OnPlayerStartedAttack();
            }

            StartCoroutine(AttackRoutine());

        }


    }

    IEnumerator AttackRoutine()
    {

        isAttacking = true;

        Vector3 targetLocalPosition = startLocalPosition + Vector3.forward * forwardDistance;

        if (attackHitbox != null)
        {
            attackHitbox.SetActive(true);
        }

        while (Vector3.Distance(transform.localPosition, targetLocalPosition) > 0.01f)
        {

            transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetLocalPosition, forwardSpeed * Time.deltaTime);

            yield return null;

        }

        if (attackHitbox != null)   //turnof dam
        {

            attackHitbox.SetActive(false);

        }

        while (Vector3.Distance(transform.localPosition, startLocalPosition) > 0.01f)
        {

            transform.localPosition = Vector3.MoveTowards(transform.localPosition, startLocalPosition, returnSpeed * Time.deltaTime);


            yield return null;

        }




        transform.localPosition = startLocalPosition;

        isAttacking = false;

    }

}