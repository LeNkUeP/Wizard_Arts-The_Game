using UnityEngine;

public class Flipendo: MissileSpell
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
            }
        }
    }
}
