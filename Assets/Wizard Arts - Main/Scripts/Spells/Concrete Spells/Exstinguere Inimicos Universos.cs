using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.Interaction.Toolkit.AffordanceSystem.Receiver.Primitives;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator;

public class ExstinguereInimicosUniversos : StationarySpell
{
    [Header("Exstinguere Inimicos Universos SETTINGS")]
    public float intensity = 4f;
    public float range = 20f;
    public GameObject enemies;
    public WaveSpawner waveSpawner;
    public float lerpDuration = 2;

    private Light lightSource;

    private void Start()
    {
        GameObject light = new GameObject("Exstinguere Inimicos Universos Light");
        light.transform.parent = transform;
        light.transform.position = this.spawn.transform.position;
        light.transform.rotation = this.spawn.transform.rotation;
        lightSource = light.AddComponent<Light>();
        lightSource.intensity = 0f;
        lightSource.range = range;
        lightSource.color = Color.red;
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
        float timeElapsed = 0;
        while (timeElapsed < lerpDuration)
        {
            lightSource.intensity = Mathf.Lerp(lightSource.intensity, intensity, timeElapsed / lerpDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }

        waveSpawner.DestroyAllEnemies();
        DeCast();
    }
}
