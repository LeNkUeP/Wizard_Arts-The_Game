using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class ArenaMenu : MonoBehaviour
{
    public Player player;
    public GameObject rightController;
    public GameObject leftController;

    public GameObject menuView;
    public GameObject startButton;
    public GameObject leaveButton;
    public GameObject defendTheArenaText;
    public GameObject reenterText;
    public TextMeshProUGUI bonusText;
    public GameObject goldText;

    public Door arenaDoor;
    public Door castleDoor;

    public AudioSource victorySound;
    public WaveSpawner waveSpawner;

    private string goldAmountText = "Gold - ";

    private bool playerMustEnterArena = false;
    private bool arenaModeActive = false;
    private bool playerMustEnterSaferoom = false;

    private int currentWave = 1;

    private void Start()
    {
        //menuView.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        // show menu
        //menuView.SetActive(true);

        if (playerMustEnterSaferoom)
        {
            playerMustEnterSaferoom = false;
            playerMustEnterArena = true;
        }

        rightController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = true;
        leftController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = true;
    }

    private void OnTriggerExit(Collider other)
    {
        // hide menu
        //menuView.SetActive(false);

        rightController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = false;
        leftController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = false;
    }

    public void StartArenaMode()
    {
        arenaDoor.OpenDoor();
        castleDoor.CloseDoor();
        castleDoor.GetComponent<BoxCollider>().enabled = false;
        playerMustEnterArena = true;
        arenaModeActive = true;
        startButton.SetActive(false);
        defendTheArenaText.SetActive(true);
        MusicHandler.Instance.SwitchToMusic("battle");
    }

    public void Reset()
    {
        StopAllCoroutines();
        arenaDoor.CloseDoor();
        castleDoor.OpenDoor();
        castleDoor.GetComponent<BoxCollider>().enabled = true;
        leaveButton.SetActive(false);
        startButton.SetActive(true);
        reenterText.SetActive(false);
        arenaModeActive = false;
        currentWave = 1;
        goldText.GetComponentInChildren<TextMeshProUGUI>().text = "";
        goldText.SetActive(false);
    }

    public void RemoveGold(int gold)
    {
        WaveSpawner.gold = WaveSpawner.gold - gold;
        goldText.GetComponentInChildren<TextMeshProUGUI>().text = goldAmountText + WaveSpawner.gold;
    }

    public void LeaveArenaMode()
    {
        Reset();
        int earnedGold = WaveSpawner.gold;
        WaveSpawner.ResetGold();
        Player.addGold(earnedGold);
        player.ResetHealth();
        MusicHandler.Instance.SwitchToMusic("main");
    }

    public void PlayerEnteredArena()
    {
        if (arenaModeActive && playerMustEnterArena && !playerMustEnterSaferoom)
        {
            arenaDoor.CloseDoor();
            playerMustEnterArena = false;
            leaveButton.SetActive(true);
            reenterText.SetActive(true);
            defendTheArenaText.SetActive(false);
            waveSpawner.startWave(currentWave);
            currentWave++;
            StartCoroutine(CheckIfEnemiesDefeated());
            MusicHandler.Instance.SwitchToMusic("battle");
        }
    }

    public void AllEnemiesDefeated()
    {
        goldText.SetActive(true);
        goldText.GetComponentInChildren<TextMeshProUGUI>().text = goldAmountText + WaveSpawner.gold;
        bonusText.text = "x" + currentWave;
        arenaDoor.OpenDoor();
        playerMustEnterSaferoom = true;
        MusicHandler.Instance.SwitchToMusic("winning");
        victorySound.Play();
    }

    IEnumerator CheckIfEnemiesDefeated()
    {
        while (WaveSpawner.enemyCount != 0)
        {
            yield return null;
        }
        AllEnemiesDefeated();
    }
}
