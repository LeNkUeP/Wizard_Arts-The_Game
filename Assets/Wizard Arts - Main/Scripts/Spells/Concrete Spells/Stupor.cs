using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Stupor: MissileSpell
{
    protected override void OnCollision(GameObject hit)
    {
        //Debug.Log(this.vocal + " hitted " + hit.name);
        if (hit.layer == LayerMask.NameToLayer("Player"))
        {
            if (hit != null)
            {
                hit.GetComponent<Player>().DecreaseHealth(damage);
            }
        }
        if (hit.layer == LayerMask.NameToLayer("Enemy"))
        {
            if (hit != null && hit.GetComponent<Enemy>() != null)
            {
                hit.GetComponent<Enemy>().DecreaseHealth(damage);
                if (hit.GetComponent<Enemy>().health != 0)
                {
                    Vector3 direction = ((hit.transform.position + new Vector3(0, 1, 0)) - transform.position).normalized;
                    hit.GetComponent<NavMeshAgent>().enabled = false;
                    hit.GetComponent<Rigidbody>().isKinematic = false;
                    hit.GetComponent<Rigidbody>().useGravity = true;
                    hit.GetComponent<Rigidbody>().freezeRotation = true;
                    hit.GetComponent<Enemy>().GetAnimator().SetTrigger("isPushed");
                    hit.GetComponent<Enemy>().GetAnimator().ResetTrigger("isHit");
                    hit.GetComponent<Rigidbody>().AddForce(direction * 20f, ForceMode.Impulse);
                    StartCoroutine(ReactivateEnemy(hit));
                }
            }
        }
    }

    IEnumerator ReactivateEnemy(GameObject enemy)
    {
        yield return new WaitForSeconds(2);
        if (enemy != null)
        {
            enemy.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePosition;
            yield return new WaitForSeconds(1);
            enemy.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.None;
            enemy.GetComponent<Rigidbody>().freezeRotation = false;
            enemy.GetComponent<Enemy>().GetAnimator().ResetTrigger("isPushed");
            enemy.GetComponent<NavMeshAgent>().enabled = true;
            enemy.GetComponent<Rigidbody>().isKinematic = true;
            enemy.GetComponent<Rigidbody>().useGravity = false;
        }
    }
}
