using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StuporOld: MissileSpell
{
    protected override void OnCollision(GameObject hit)
    {
        //Debug.Log(this.vocals[0] + " hitted " + hit.name);
    }
}
