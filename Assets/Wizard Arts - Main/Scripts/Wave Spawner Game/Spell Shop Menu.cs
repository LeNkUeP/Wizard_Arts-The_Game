using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class SpellShopMenu : MonoBehaviour
{
    public GameObject rightController;
    public GameObject leftController;
    public GameObject menuView;
    public TextMeshProUGUI goldText;

    private int gold = 0;

    private void Start()
    {
        menuView.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        // show menu
        menuView.SetActive(true);

        rightController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = true;
        leftController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = true;
    }

    private void OnTriggerExit(Collider other)
    {
        // hide menu
        menuView.SetActive(false);

        rightController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = false;
        leftController.GetComponentInChildren<UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals.XRInteractorLineVisual>().enabled = false;
    }

    private void Update()
    {
        if (gold != Player.gold)
        {
            gold = Player.gold;
            goldText.text = "Gold - " + gold;
        }
    }
}
