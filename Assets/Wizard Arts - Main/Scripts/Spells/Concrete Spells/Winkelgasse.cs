using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.AffordanceSystem.Receiver.Primitives;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;
using static UnityEngine.GraphicsBuffer;
using static UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRDeviceSimulator;

public class Winkelgasse : StationarySpell
{
    [Header("PORTALIS SETTINGS")]
    public float intensity = 2f;
    public float range = 3f;
    public float fadeSpeed = 2f;
    public float teleportSpeed = 2.5f;
    public Color lightColor;

    public GameObject mainPlayer;
    public GameObject rightController;
    public GameObject leftController;
    public GameObject locomotion;
    public GameObject spawnPoint;
    public GameObject lastPlayerSpawn;

    private Light lightSource;

    private void Start()
    {
        GameObject light = new GameObject("Winkelgasse Light");
        light.transform.parent = transform;
        light.transform.position = this.spawn.transform.position;
        light.transform.rotation = this.spawn.transform.rotation;
        lightSource = light.AddComponent<Light>();
        lightSource.intensity = 0f;
        lightSource.range = range;
        lightSource.color = lightColor;
    }

    protected override void OnSpellCasted()
    {
        Illuminate();

        StartCoroutine(UpdatePlayerPosition(teleportSpeed));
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

    IEnumerator UpdatePlayerPosition(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);

        DeCast();

        locomotion.GetComponentInChildren<DynamicMoveProvider>().moveSpeed = 0;
        locomotion.GetComponentInChildren<DynamicMoveProvider>().useGravity = false;
        locomotion.GetComponentInChildren<ContinuousTurnProviderBase>().turnSpeed = 0;

        // save last spawn point
        lastPlayerSpawn.transform.position = mainPlayer.transform.position;
        lastPlayerSpawn.transform.rotation = mainPlayer.transform.rotation;

        // spawn in main menue room
        mainPlayer.transform.position = spawnPoint.transform.position;
        mainPlayer.transform.rotation = spawnPoint.transform.rotation;

        MusicHandler.Instance.SwitchToMusic("menue");
    }
}
