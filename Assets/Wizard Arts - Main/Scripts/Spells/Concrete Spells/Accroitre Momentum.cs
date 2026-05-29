using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class AccroitreMomentum : StationarySpell
{
    [Header("ACCROITRE MOMENTUM Settings")]
    public DynamicMoveProvider playerMovement;
    public float speed;
    public float duration;

    private float originalSpeed;

    private void Start()
    {
        originalSpeed = playerMovement.moveSpeed;
    }

    protected override void OnSpellCasted()
    {
        EnhanceSpeed();
        StartCoroutine(StopVisual());
        StartCoroutine(ResetSpeed());
    }

    protected override void OnSpellDeCasted()
    {
        // nothing
    }

    private void EnhanceSpeed()
    {
        playerMovement.moveSpeed = speed;
    }

    public IEnumerator StopVisual()
    {
        yield return new WaitForSeconds(2f);
        DeCast();
    }

    public IEnumerator ResetSpeed()
    {
        yield return new WaitForSeconds(duration);
        playerMovement.moveSpeed = originalSpeed;
    }
}