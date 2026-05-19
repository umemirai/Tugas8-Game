using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
 
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class Zombie1 : MonoBehaviour
{
    [Header("Zombie Health and Damage")]
    private float zombieHealth = 100f;
    private float presentHealth;
    public float giveDamage = 5f;
 
    [Header("Zombie Things")]
    public NavMeshAgent zombieAgent;
    public Transform LookPoint;
    public Camera AttackingRaycastArea;
    public Transform playerBody;
    public LayerMask PlayerLayer;
 
    private Animator zombieAnimator;
 
    [Header("Zombie Guarding Var")]
    public GameObject[] walkPoints;
    int currentZombiePosition = 0;
    public float zombieSpeed;
    float walkingPointRadius = 2;
 
    [Header("Zombie Attacking Var")]
    public float timeBtwAttack;
    bool previouslyAttack;
 
    [Header("Zombie mood/states")]
    public float visionRadius;
    public float attackingRadius;
    public bool playerInvisionRadius;
    public bool playerInattackingRadius;
 
   private void Awake()
{
    presentHealth = zombieHealth;
    zombieAgent = GetComponent<NavMeshAgent>();
    zombieAnimator = GetComponent<Animator>();

    zombieAgent.speed = zombieSpeed; 
    zombieAgent.updateRotation = true;
    zombieAgent.updateUpAxis = false;
}
 
    private void Update()
    {
        playerInvisionRadius = Physics.CheckSphere(transform.position, visionRadius, PlayerLayer);
        playerInattackingRadius = Physics.CheckSphere(transform.position, attackingRadius, PlayerLayer); 

        if (!playerInvisionRadius && !playerInattackingRadius) Guard();
        if (playerInvisionRadius && !playerInattackingRadius) Pursueplayer();

        UpdateAnimation();


        if (zombieAgent != null && zombieAgent.isOnNavMesh)
        {
         
            Vector3 targetPost = zombieAgent.nextPosition;
            transform.position = new Vector3(transform.position.x, targetPost.y, transform.position.z);
        }
    }
 
    private void Guard()
    {
        if (walkPoints.Length == 0) return;
 
        zombieAgent.isStopped = false;
        zombieAgent.SetDestination(walkPoints[currentZombiePosition].transform.position);
 
        if (Vector3.Distance(transform.position, walkPoints[currentZombiePosition].transform.position) < walkingPointRadius)
        {
            currentZombiePosition = Random.Range(0, walkPoints.Length);
        }

        Vector3 targetDirection = walkPoints[currentZombiePosition].transform.position - transform.position;
        targetDirection.y = 0;
        if (targetDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }
 
   private void Pursueplayer()
{
    if (playerBody == null) return;

    zombieAgent.isStopped = false;
    zombieAgent.SetDestination(playerBody.position);


    Vector3 direction = playerBody.position - transform.position;
    direction.y = 0; 
    if (direction != Vector3.zero)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
    }
}

private void AttackPlayer()
{
    if (playerBody == null) return;

    zombieAgent.isStopped = true;
    zombieAgent.SetDestination(transform.position);

    
    Vector3 direction = playerBody.position - transform.position;
    if (direction != Vector3.zero)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 15f);
    }

    if (!previouslyAttack)
    {
        RaycastHit hitInfo;
        if (Physics.Raycast(AttackingRaycastArea.transform.position, AttackingRaycastArea.transform.forward, out hitInfo, attackingRadius))
        {
            Debug.Log("Attacking " + hitInfo.transform.name);

            PlayerScript playerBody = hitInfo.transform.GetComponent<PlayerScript>();

            if(playerBody != null)
            {
                playerBody.playerHitDamage(giveDamage);
            }
        }
        previouslyAttack = true;
        Invoke(nameof(ActiveAttacking), timeBtwAttack);
    }
}
 
    private void ActiveAttacking()
    {
        previouslyAttack = false;
    }
 
    private void UpdateAnimation()
    {
        if (zombieAnimator != null)
        {
            float currentSpeed = zombieAgent.velocity.magnitude;
            zombieAnimator.SetFloat("Speed", currentSpeed);
        }
    }
 
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackingRadius);
    }

    public void zombieHitDamage(float takeDamage)
    {
        presentHealth -= takeDamage;

        if(presentHealth <= 0)
        {
            zombieDie();
        }
    }

    private void zombieDie()
    {
        zombieAgent.SetDestination(transform.position);
        zombieSpeed = 0f;
        attackingRadius = 0f;
        visionRadius = 0f;
        playerInattackingRadius = false;
        playerInvisionRadius = false;
        Object.Destroy(gameObject, 5.0f);
    }
}