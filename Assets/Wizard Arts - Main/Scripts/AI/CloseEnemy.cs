
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CloseEnemy : Enemy
{
    [Header("CLOSE ENEMY SETTINGS")]
    public float attackAnimationDelay = 2f;
    public int damage = 1;

    protected override void OnTargetAttack()
    {
        StartCoroutine(StartDelayedAttack());
    }

    IEnumerator StartDelayedAttack()
    {
        yield return new WaitForSeconds(attackAnimationDelay);
        if (IsPlayerInAttackRange())
        {
            target.GetComponent<Player>().DecreaseHealth(damage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}
