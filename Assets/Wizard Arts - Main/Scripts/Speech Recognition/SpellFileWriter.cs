using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public static class SpellFileWriter
{
    private const string SpellFolderName = "spells";
    private const string DictionaryFileName = "spells.dict";
    private const string KeywordFileName = "spells.kws";

    public static string GetSpellDirectory()
    {
        string dir = Path.Combine(Application.persistentDataPath, SpellFolderName);

        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        return dir;
    }

    public static string GetDictionaryPath()
    {
        return Path.Combine(GetSpellDirectory(), DictionaryFileName);
    }

    public static string GetKeywordFilePath()
    {
        return Path.Combine(GetSpellDirectory(), KeywordFileName);
    }

    public static void WriteFiles(IReadOnlyList<SpellDefinition> spells)
    {
        if (spells == null)
        {
            Debug.LogError("[SpellFileWriter] Spell list is null.");
            return;
        }

        var dictBuilder = new StringBuilder();
        var kwsBuilder = new StringBuilder();

        var writtenWords = new HashSet<string>();
        var utf8NoBom = new UTF8Encoding(false);

        foreach (var spell in spells)
        {
            if (spell == null)
                continue;

            if (string.IsNullOrWhiteSpace(spell.Keyword))
            {
                Debug.LogWarning("[SpellFileWriter] Skipping spell with empty keyword.");
                continue;
            }

            string keyword = spell.Keyword.Trim().ToUpperInvariant();
            string threshold = string.IsNullOrWhiteSpace(spell.Threshold) ? "1e-5" : spell.Threshold.Trim();

            kwsBuilder.AppendLine($"{keyword} /{threshold}/");

            if (spell.DictionaryEntries == null)
                continue;

            foreach (var entry in spell.DictionaryEntries)
            {
                if (entry == null)
                    continue;

                if (string.IsNullOrWhiteSpace(entry.Word) || string.IsNullOrWhiteSpace(entry.Phonemes))
                    continue;

                string word = entry.Word.Trim().ToUpperInvariant();
                string phonemes = entry.Phonemes.Trim().ToUpperInvariant();

                if (writtenWords.Add(word))
                {
                    dictBuilder.AppendLine($"{word} {phonemes}");
                }
            }
        }

        string dictPath = GetDictionaryPath();
        string kwsPath = GetKeywordFilePath();

        File.WriteAllText(dictPath, dictBuilder.ToString(), utf8NoBom);
        File.WriteAllText(kwsPath, kwsBuilder.ToString(), utf8NoBom);

        Debug.Log($"[SpellFileWriter] Dictionary written to: {dictPath}");
        Debug.Log($"[SpellFileWriter] Keywords written to: {kwsPath}");
    }
}