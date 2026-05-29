using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Standard : MissileSpell
{
    protected override void OnCollision(GameObject hit)
    {
        //Debug.Log(this.vocals[0] + " hitted " + hit.gameObject.name );
        if (hit.layer == LayerMask.NameToLayer("Player"))
        {
            if(hit != null)
            {
                hit.GetComponent<Player>().DecreaseHealth(damage);
            }
        }
        if (hit.layer == LayerMask.NameToLayer("Enemy"))
        {
            if (hit != null && hit.GetComponent<Enemy>() != null)
            {
                hit.GetComponent<Enemy>().DecreaseHealth(damage);
            }
        }
    }
}
