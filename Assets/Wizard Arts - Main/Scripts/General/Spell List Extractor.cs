using System.Text;
using TMPro;
using UnityEngine;

public class SpellListExtractor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject wand;
    [SerializeField] private TextMeshProUGUI targetText;

    private void Start()
    {
        targetText.text = "";
        RefreshList();
    }

    [ContextMenu("Refresh Spell List")]
    public void RefreshList()
    {
        if (wand == null || targetText == null)
        {
            Debug.LogWarning("SpellListExtractor: Wand oder TargetText fehlt.");
            return;
        }

        StringBuilder sb = new StringBuilder();

        foreach (Transform child in wand.transform)
        {
            Spell spell = child.GetComponent<Spell>();

            if (spell == null)
                continue;

            sb.AppendLine($"{spell.SpellKey}");
        }

        targetText.text = sb.ToString();
    }
}