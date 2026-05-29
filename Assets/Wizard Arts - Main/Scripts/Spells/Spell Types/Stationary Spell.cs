using System.Collections;
using System.Collections.Generic;
using Unity.XR.Oculus;
using UnityEngine;

public abstract class StationarySpell : Spell
{
    private GameObject obj;

    public override void Cast()
    {
        if (isLocked)
        {
            return;
        }

        obj = Instantiate(this.visual, this.spawn.transform.position, Quaternion.identity);
        obj.transform.parent = transform;
        this.sound.Play();
        OnSpellCasted();
    }

    public override void DeCast()
    {
        Destroy(obj);
        OnSpellDeCasted();
    }

    protected abstract void OnSpellCasted();

    protected abstract void OnSpellDeCasted();
}
