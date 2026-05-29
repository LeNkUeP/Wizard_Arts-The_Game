using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DictionaryEntry
{
    public string Word;
    public string Phonemes;
}

[Serializable]
public class SpellDefinition
{
    public string Keyword;
    public string Threshold = "1e-5";
    public List<DictionaryEntry> DictionaryEntries = new();
}