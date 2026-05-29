using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class HealthShopMenu : MonoBehaviour
{
    public Player player;
    public GameObject rightController;
    public GameObject leftController;
    public Button healthButton;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI healthText;
    public ArenaMenu arenaMenu;
    public int healthCost = 50;

    private int gold;
    private int health;

    public void buyOneHealth()
    {
        if (playerHasEnoughGold() && Player.health != 6)
        {
            player.IncreaseHealth(1);

            int currentWaveGoldCalc = WaveSpawner.gold - healthCost;

            if (currentWaveGoldCalc < 0)
            {
                arenaMenu.RemoveGold(WaveSpawner.gold);
                Player.gold = Player.gold + currentWaveGoldCalc;
            }
            else
            {
                arenaMenu.RemoveGold(healthCost);
            }

            gold = Player.gold + WaveSpawner.gold;
            goldText.text = "Gold - " + gold;

            health = Player.health;
            healthText.text = Player.health + " / 6";

            if (Player.health == 6 || !playerHasEnoughGold())
            {
                healthButton.interactable = false;
            }
        }

    }

    private void Update()
    {
        if (gold != Player.gold + WaveSpawner.gold)
        {
            gold = Player.gold + WaveSpawner.gold;
            goldText.text = "Gold - " + gold;
        }

        if (health != Player.health)
        {
            health = Player.health;
            healthText.text = Player.health + " / 6";
        }

        if (health == 6)
        {
            healthButton.interactable = false;
        }

        if (!healthButton.IsInteractable() && playerHasEnoughGold() && health != 6)
        {
            healthButton.interactable = true;
        }
    }

    private bool playerHasEnoughGold()
    {
        if ((Player.gold + WaveSpawner.gold) >= healthCost)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
