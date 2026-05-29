using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugSpell : Spell
{
    private bool debug = false;
    private float originalPitch;

    private void Start()
    {
        originalPitch = sound.pitch;
    }

    public override void Cast()
    {
        if (!debug)
        {
            debug = true;
            // needs to be concrete spell? try
            foreach (TargetSpell spell in transform.parent.GetComponentsInChildren<TargetSpell>())
            {
                spell.debugMode = true;
            }
            sound.pitch = originalPitch;
        }
        else
        {
            debug = false;
            foreach (TargetSpell spell in transform.parent.GetComponentsInChildren<TargetSpell>())
            {
                spell.removeDebugVisuals();
                spell.debugMode = false;
            }
            sound.pitch = 0.6f;
        }
        sound.Play();
    }

    public override void DeCast()
    {
        // nothing
    }
}
