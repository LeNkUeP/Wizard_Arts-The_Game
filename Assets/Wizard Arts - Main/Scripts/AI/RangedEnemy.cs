
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class RangedEnemy : Enemy
{
    [Header("RANGED ENEMY SETTINGS")]
    public Spell spell;
    public float spellAnimationDelay = 0.25f;

    protected override void OnTargetAttack()
    {
        StartCoroutine(StartDelayedAttack());
    }

    IEnumerator StartDelayedAttack()
    {
        yield return new WaitForSeconds(spellAnimationDelay);
        if (spell is TargetSpell)
        {
            ((TargetSpell)spell).shootAtTarget(target.gameObject);
        }
        else
        {
            spell.Cast();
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
