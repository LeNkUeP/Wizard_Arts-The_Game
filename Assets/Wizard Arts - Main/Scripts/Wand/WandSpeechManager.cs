using System;
using System.Collections.Generic;
using UnityEngine;

public class WandSpeechManager
{
    private readonly Dictionary<string, Action> speechActions = new();

    public void BuildMappings(Spell[] spells)
    {
        speechActions.Clear();

        if (spells == null)
            return;

        foreach (Spell spell in spells)
        {
            if (spell == null)
                continue;

            foreach (string phrase in spell.WindowsPhrases)
            {
                RegisterPhrase(phrase, spell);
            }
        }

        Debug.Log($"[SpeechManager] Registered {speechActions.Count} speech mappings.");
    }

    private void RegisterPhrase(string phrase, Spell spell)
    {
        string normalized = NormalizePhrase(phrase);

        if (string.IsNullOrWhiteSpace(normalized))
            return;

        if (speechActions.ContainsKey(normalized))
        {
            Debug.LogWarning($"[SpeechManager] Duplicate speech mapping: {normalized}");
        }

        speechActions[normalized] = () =>
        {
            if (spell.isLocked)
            {
                Debug.Log($"[SpeechManager] Spell locked: {normalized}");
                return;
            }

            spell.Cast();
        };
    }

    public bool TryCast(string recognizedText)
    {
        string normalized = NormalizePhrase(recognizedText);

        if (speechActions.TryGetValue(normalized, out Action action))
        {
            action.Invoke();
            return true;
        }

        return false;
    }

    public IEnumerable<string> GetKeywords()
    {
        return speechActions.Keys;
    }

    private string NormalizePhrase(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        return text.Trim().ToUpperInvariant();
    }
}