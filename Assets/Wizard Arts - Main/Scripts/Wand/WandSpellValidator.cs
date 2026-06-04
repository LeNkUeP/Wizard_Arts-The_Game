using System.Collections.Generic;
using UnityEngine;

public static class WandSpellValidator
{
    public static void Validate(Spell[] spells)
    {
        HashSet<string> spellKeys = new();
        Dictionary<string, string> phraseOwners = new();

        foreach (Spell spell in spells)
        {
            if (spell == null)
                continue;

            if (!spellKeys.Add(spell.SpellKey))
            {
                Debug.LogError($"Duplicate SpellKey: {spell.SpellKey}");
            }

            foreach (string phrase in spell.WindowsPhrases)
            {
                string normalized = Normalize(phrase);

                if (phraseOwners.TryGetValue(normalized, out string owner))
                {
                    Debug.LogWarning(
                        $"Phrase '{normalized}' used by '{owner}' and '{spell.SpellKey}'");
                }
                else
                {
                    phraseOwners[normalized] = spell.SpellKey;
                }
            }

            if (spell.DictionaryEntries == null ||
                spell.DictionaryEntries.Count == 0)
            {
                Debug.LogWarning(
                    $"Spell '{spell.SpellKey}' has no dictionary entries.");
            }
        }
    }

    private static string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        return text.Trim().ToUpperInvariant();
    }
}