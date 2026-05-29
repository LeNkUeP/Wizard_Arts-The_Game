using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.AffordanceSystem.Receiver.Primitives;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator;

public class Lumos : StationarySpell
{
    [Header("LUMOS SETTINGS")]
    public float intensity = 2f;
    public float range = 3f;
    public float fadeSpeed = 1f;

    private Light lightSource;

    private void Start()
    {
        GameObject light = new GameObject("Lumos Light");
        light.transform.parent = transform;
        light.transform.position = this.spawn.transform.position;
        light.transform.rotation = this.spawn.transform.rotation;
        lightSource = light.AddComponent<Light>();
        lightSource.intensity = 0f;
        lightSource.range = range;
    }

    protected override void OnSpellCasted()
    {
        Illuminate();
    }

    protected override void OnSpellDeCasted()
    {
        Delluminate();
    }

    private void Illuminate()
    {
        StopAllCoroutines();
        lightSource.enabled = true;
        StartCoroutine(FadeLight());
    }

    private void Delluminate()
    {
        StopAllCoroutines();
        lightSource.intensity = 0f;
        lightSource.enabled = false;
    }

    IEnumerator FadeLight()
    {
        while (lightSource.intensity <= intensity)
        {
            lightSource.intensity = Mathf.Lerp(lightSource.intensity, intensity, Time.deltaTime * fadeSpeed);
            yield return null;
        }
    }
}
