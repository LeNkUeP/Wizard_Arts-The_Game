using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public abstract class Enemy : MonoBehaviour
{
    [Header("ENEMY SETTINGS")]
    public int health = 3;
    public AudioClip hitSound;
    public AudioClip deathSound;

    [Header("Patroling Settings")]
    public LayerMask whatIsGround;
    public float walkPointRange;
    public float heightRange;

    [Header("Attacking settings")]
    public LayerMask whatIsPlayer;
    public Transform target;
    public float sightRange;
    public float attackRange;
    public float timeBetweenAttacks;

    private NavMeshAgent agent;
    private AudioSource audioSource;
    private Animator animator;
    private Vector3 walkPoint;
    private bool walkPointSet;
    private bool alreadyAttacked;
    private bool playerInSightRange;
    private bool playerInAttackRange;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        //Check for sight and attack range
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        if (!playerInSightRange && !playerInAttackRange) Patroling();
        if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        if (playerInAttackRange && playerInSightRange) AttackTarget();
    }

    public Animator GetAnimator()
    {
        return animator;
    }

    private void Patroling()
    {
        if (!walkPointSet)
        {
            animator.SetBool("isWalking", false);
            SearchWalkPoint();
        }

        if (walkPointSet)
        {
            animator.SetBool("isWalking", true);
            if (agent.enabled && agent.isOnNavMesh)
            {
                agent.SetDestination(walkPoint);
            }
            
        }

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        //Walkpoint reached
        if (distanceToWalkPoint.magnitude < 2f)
            walkPointSet = false;
    }

    private void SearchWalkPoint()
    {
        //Calculate random point in range
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomY = Random.Range(-heightRange, heightRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y + randomY, transform.position.z + randomZ);

        NavMeshHit hit;
        if (Physics.Raycast(walkPoint, -transform.up, 1f, whatIsGround))
            if (NavMesh.SamplePosition(walkPoint, out hit, 0.1f, 1 << NavMesh.GetAreaFromName("Walkable")))
                walkPointSet = true;
    }

    private void ChasePlayer()
    {
        animator.SetBool("isWalking", true);
        if (agent.enabled && agent.isOnNavMesh)
        {
            agent.SetDestination(target.position);
        }
    }

    private void AttackTarget()
    {
        if (agent.enabled && agent.isOnNavMesh)
        {
            agent.SetDestination(transform.position);
        }

        transform.LookAt(target);

        if (!alreadyAttacked)
        {
            animator.SetBool("isAttacking", true);
            OnTargetAttack();
            alreadyAttacked = true;
            Invoke(nameof(ResetAnimation), 0.1f);
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    protected abstract void OnTargetAttack();

    private void ResetAnimation()
    {
        animator.SetBool("isAttacking", false);
        animator.SetBool("isWalking", false);
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    public bool IsPlayerInAttackRange()
    {
        return playerInAttackRange;
    }

    public void DecreaseHealth(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            StartCoroutine(SelfDestruct());
        }
        else
        {
            animator.SetTrigger("isHit");
            audioSource.clip = hitSound;
            audioSource.Play();
        }
    }

    public void IncreaseHealth(int amount)
    {
        health += amount;
    }

    public void Death()
    {
        StartCoroutine(SelfDestruct());
    }

    IEnumerator SelfDestruct()
    {
        audioSource.clip = deathSound;
        audioSource.Play();
        enabled = false;
        agent.enabled = false;
        animator.SetTrigger("isDead");
        yield return new WaitForSeconds(2);
        WaveSpawner.DecreaseEnemyCount();
        WaveSpawner.IncreaseEarnedGold();
        Destroy(gameObject);
    }
}
