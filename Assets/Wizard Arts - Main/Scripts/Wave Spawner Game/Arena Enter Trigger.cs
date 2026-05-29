using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ArenaEnterTrigger : MonoBehaviour
{
    public ArenaMenu arenamenu;

    private void OnTriggerEnter(Collider other)
    {
        arenamenu.PlayerEnteredArena();
    }
}
