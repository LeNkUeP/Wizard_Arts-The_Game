using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HostisEvocatus : StationarySpell
{
    public WaveSpawner wavespawner;

    protected override void OnSpellCasted()
    {
        wavespawner.StartWaveOne();
        Invoke("DeCast", 1f);
    }

    protected override void OnSpellDeCasted()
    {
        // Nothing
    }
}
