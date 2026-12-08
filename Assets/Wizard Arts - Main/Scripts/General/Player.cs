using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;
using UnityEngine.XR.Interaction.Toolkit;

public class Player : MonoBehaviour
{
    public static int health = 6;
    public bool invincible = false;
    public HealthVignette healthVignette;
    public GameObject mainPlayer;
    public GameObject locomotion;
    public GameObject spawnPoint;
    public AudioSource audioSource;
    public AudioClip healthClip;
    public AudioClip damageClip;

    public WaveSpawner waveSpawner;
    public ArenaMenu arenaMenu;

    public static int gold = 500;

    private bool respawnActive = false;

    public void DecreaseHealth(int amount)
    {
        if (respawnActive || invincible)
        {
            return;
        }

        audioSource.clip = damageClip;
        audioSource.Play();

        health -= amount;
        healthVignette.FadeToNextState();
        if (health == 0)
        {
            Death();
        }
    }

    public void IncreaseHealth(int amount)
    {
        if (health < 6)
        {
            audioSource.clip = healthClip;
            audioSource.Play();
            health += amount;
            healthVignette.FadeToLastState();
        }
    }

    public void Death()
    {
        StartCoroutine(Respawn());
    }

    public static void addGold(int earnedgold)
    {
        gold += earnedgold;
    }

    public void ResetHealth()
    {
        healthVignette.FadeToStartState();
        health = 6;
    }

    IEnumerator Respawn()
    {
        respawnActive = true;
        locomotion.GetComponentInChildren<DynamicMoveProvider>().moveSpeed = 0;
        locomotion.GetComponentInChildren<DynamicMoveProvider>().useGravity = false;
        locomotion.GetComponentInChildren<ContinuousTurnProviderBase>().turnSpeed = 0;
        mainPlayer.transform.position = mainPlayer.transform.position - new Vector3(0,1,0);

        yield return new WaitForSeconds(2f);

        healthVignette.FadeToStartState();
        health = 6;

        locomotion.GetComponentInChildren<DynamicMoveProvider>().moveSpeed = 8;
        locomotion.GetComponentInChildren<DynamicMoveProvider>().useGravity = true;
        locomotion.GetComponentInChildren<ContinuousTurnProviderBase>().turnSpeed = 90;

        mainPlayer.transform.position = spawnPoint.transform.position;
        mainPlayer.transform.rotation = spawnPoint.transform.rotation;

        arenaMenu.Reset();
        waveSpawner.Reset();

        respawnActive = false;
    }
}
