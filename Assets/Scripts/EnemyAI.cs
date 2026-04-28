using UnityEngine;
using System.Collections;


[RequireComponent(typeof(CharacterController))]

public class EnemyAI : MonoBehaviour
{

    public enum EnemyState  //states
    {
        Idle,
        Chase,
        Attack,
        Dodge,
        Recover
        //Heal   
    }

    public Transform player;

    public Animator animator;

    public CharacterController controller;

    public GameObject attackHitbox;

    public float detectionDistance = 8f;

    public float attackDistance = 2f;   //enemy dist

    public float stopDistance = 1.6f;            //enemy stop

    public float moveSpeed = 2.5f;

    public float rotationSpeed = 8f;

    
    public float attackChance = 0.5f;       // when player close

    public float dodgeChanceWhenPlayerAttacks = 0.6f;  //when  player attack

    public float attackHitboxDelay = 0.3f;

    public float attackHitboxActiveTime = 0.35f;

    public float attackRecoveryTime = 0.8f;

    public float dodgeDuration = 0.6f;

    public float dodgeRecoveryTime = 0.6f;

    public string idleAnim = "Armature|IdleAnim1";
    public string attackAnim1 = "Armature|AttacAnim1";
    public string attackAnim2 = "Armature|AttacAnim2";
    public string dodgeLeftAnim = "Armature|EvadeAnim";
    public string dodgeBackAnim = "Armature|DashAnim";

    private EnemyState currentState;

    private bool isActionRunning;

    private bool playerStartedAttack;


    void Start()
    {
        if (controller == null)
        {
            controller = GetComponent<CharacterController>();
        }

        if (attackHitbox != null)       //turn off hitbox
        {
            attackHitbox.SetActive(false);
        }

        ChangeState(EnemyState.Idle);



    }



    void Update()
    {
        if (player == null || animator == null)
        {
            return;
        }

        LookAtPlayer();


        switch (currentState)             //call state logic
        {
            case EnemyState.Idle:
                UpdateIdle();
                break;

            case EnemyState.Chase:
                UpdateChase();
                break;

            case EnemyState.Attack:
                UpdateAttack();
                break;

            case EnemyState.Dodge:
                UpdateDodge();
                break;

            case EnemyState.Recover:
                UpdateRecover();
                break;

            //case EnemyState.Heal:
            //    UpdateHealr();
            //    break;
        }



    }

    void ChangeState(EnemyState newState)           //change state 
    {
        
        currentState = newState;

        switch (currentState)
        {

            case EnemyState.Idle:
                animator.Play(idleAnim);
                break;


            case EnemyState.Chase:
                animator.Play(idleAnim);
                break;

            case EnemyState.Attack:
                if (!isActionRunning)
                {
                    StartCoroutine(AttackRoutine());
                }
                break;



            case EnemyState.Dodge:
                if (!isActionRunning)
                {
                    StartCoroutine(DodgeRoutine());
                }
                break;




            case EnemyState.Recover:
                animator.Play(idleAnim);
                break;


        }



        



    }


    void UpdateIdle()
    {

        float distance = GetDistanceToPlayer();

        if (distance <= detectionDistance)
        {

            ChangeState(EnemyState.Chase);       //dist

        }




    }

    void UpdateChase()                                      //if player attack dodge
    {
        float distance = GetDistanceToPlayer();


        if (playerStartedAttack)
        {

            playerStartedAttack = false;

            if (Random.value <= dodgeChanceWhenPlayerAttacks)
            {

                ChangeState(EnemyState.Dodge);

            }

            return;
        }

        if (distance > detectionDistance)          //by default if player too far
        {

            ChangeState(EnemyState.Idle);

            return;

        }

        if (distance <= attackDistance)               //player close
        {

            if (Random.value <= attackChance)
            {

                ChangeState(EnemyState.Attack);

            }
            else
            {

                ChangeState(EnemyState.Dodge);

            }

            return;

        }

        MoveToPlayer();                    //if far

    }

    void UpdateAttack()
    {



    }

    void UpdateDodge()
    {




    }

    void UpdateRecover()
    {

        float distance = GetDistanceToPlayer();

        if (distance <= attackDistance)
        {
            if (Random.value <= attackChance)
            {

                ChangeState(EnemyState.Attack);

            }
            else
            {

                ChangeState(EnemyState.Dodge);

            }
        }
        else
        {
            ChangeState(EnemyState.Chase);
        }



    }

    void MoveToPlayer()
    {

        float distance = GetDistanceToPlayer();

        if (distance <= stopDistance)
        {
            return;
        }

        Vector3 direction = player.position - transform.position;

        direction.y = 0f;

        direction.Normalize();


        controller.Move(direction * moveSpeed * Time.deltaTime);

    }


    void LookAtPlayer()
    {

        Vector3 direction = player.position - transform.position;

        direction.y = 0f;

        if (direction == Vector3.zero)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(transform.rotation,targetRotation,rotationSpeed * Time.deltaTime);

    }

    IEnumerator AttackRoutine()
    {

        isActionRunning = true;

        string selectedAttack = Random.value < 0.5f ? attackAnim1 : attackAnim2;

        animator.Play(selectedAttack);

        yield return new WaitForSeconds(attackHitboxDelay);

        if (attackHitbox != null)
        {

            attackHitbox.SetActive(true);

        }

        yield return new WaitForSeconds(attackHitboxActiveTime);

        if (attackHitbox != null)
        {


            attackHitbox.SetActive(false);

        }

        yield return new WaitForSeconds(attackRecoveryTime);

        isActionRunning = false;

        ChangeState(EnemyState.Recover);


    }

    IEnumerator DodgeRoutine()
    {


        isActionRunning = true;

        string selectedDodge = Random.value < 0.5f ? dodgeLeftAnim : dodgeBackAnim;

        animator.Play(selectedDodge);

        yield return new WaitForSeconds(dodgeDuration);

        yield return new WaitForSeconds(dodgeRecoveryTime);

        isActionRunning = false;

        ChangeState(EnemyState.Recover);




    }

    float GetDistanceToPlayer()
    {

        return Vector3.Distance(transform.position, player.position);

    }

    public void OnPlayerStartedAttack()
    {

        playerStartedAttack = true;

    }


}
