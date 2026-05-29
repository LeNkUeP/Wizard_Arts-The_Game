using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Spell : MonoBehaviour
{
    [Header("SPELL SETTINGS")]
    public GameObject visual;
    public AudioSource sound;
    public GameObject spawn;
    public bool isLocked = false;

    [Header("SPELL IDENTIFIER")]
    [SerializeField] private string spellKey;

    [Header("WINDOWS SPEECH")]
    [Tooltip("Alle Phrasen, die unter Windows erkannt werden dürfen.")]
    [SerializeField] private string[] windowsPhrases;

    [Header("ANDROID / POCKETSPHINX")]
    [Tooltip("Phrase, die als Keyword in der PocketSphinx keyword list landet. Wenn leer, wird SpellKey verwendet.")]
    [SerializeField] private string androidKeyword;

    [Tooltip("PocketSphinx threshold, z.B. 1e-20")]
    [SerializeField] private string threshold = "1e-20";

    [Tooltip("Phonetische Dictionary-Einträge für PocketSphinx.")]
    [SerializeField] private List<DictionaryEntry> dictionaryEntries = new();

    public string SpellKey
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(spellKey))
                return Normalize(spellKey);

            return Normalize(gameObject.name);
        }
    }

    public IEnumerable<string> WindowsPhrases
    {
        get
        {
            HashSet<string> yielded = new();

            string normalizedSpellKey = SpellKey;
            if (!string.IsNullOrWhiteSpace(normalizedSpellKey) && yielded.Add(normalizedSpellKey))
            {
                yield return normalizedSpellKey;
            }

            if (windowsPhrases == null)
                yield break;

            foreach (string phrase in windowsPhrases)
            {
                string normalized = Normalize(phrase);
                if (!string.IsNullOrWhiteSpace(normalized) && yielded.Add(normalized))
                {
                    yield return normalized;
                }
            }
        }
    }

    public string AndroidKeyword
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(androidKeyword))
                return Normalize(androidKeyword);

            return SpellKey;
        }
    }

    public string Threshold
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(threshold))
                return threshold.Trim();

            return "1e-20";
        }
    }

    public IReadOnlyList<DictionaryEntry> DictionaryEntries => dictionaryEntries;

    protected string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        return text.Trim().ToUpperInvariant();
    }

    public abstract void Cast();
    public abstract void DeCast();
}