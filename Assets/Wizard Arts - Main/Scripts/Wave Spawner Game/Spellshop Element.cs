using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class SpellshopElement : MonoBehaviour
{
    public Spell spell;
    public Button button;
    public int spellCosts;
    public TextMeshProUGUI costsText;

    private void Start()
    {
        if (button.IsInteractable())
        {
            costsText.text = "" + spellCosts;
        }
        else
        {
            costsText.text = "";
        }
    }

    public void BuySpell()
    {
        if (Player.gold >= spellCosts)
        {
            spell.isLocked = false;
            button.interactable = false;
            costsText.text = "";
            Player.gold = Player.gold - spellCosts;
        }
    }


}
