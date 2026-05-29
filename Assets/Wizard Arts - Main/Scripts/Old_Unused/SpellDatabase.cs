using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpellDatabase", menuName = "Quest Spells/Spell Database")]
public class SpellDatabase : ScriptableObject
{
    public List<SpellDefinition> spells = new()
    {
        new SpellDefinition
        {
            Keyword = "STUPIFY",
            Threshold = "1e-10",
            DictionaryEntries = new()
            {
                new DictionaryEntry { Word = "STUPIFY", Phonemes = "S T UW P AH F AY" },
                new DictionaryEntry { Word = "STUPIFY", Phonemes = "S T Y UW P AH F AY" }
            }
        },

        new SpellDefinition
        {
            Keyword = "WINGARDIUM LEVIOSA",
            Threshold = "1e-50",
            DictionaryEntries = new()
            {
                new DictionaryEntry { Word = "WINGARDIUM", Phonemes = "W IH N G AA R D IY AH M" },
                new DictionaryEntry { Word = "WINGARDIUM", Phonemes = "W IH NG G AA R D IY AH M" },
                new DictionaryEntry { Word = "WINGARDIUM", Phonemes = "W IH N G AA D IY AH M" },

                new DictionaryEntry { Word = "LEVIOSA", Phonemes = "L EH V IY OW S AH" },
                new DictionaryEntry { Word = "LEVIOSA", Phonemes = "L IY V IY OW S AH" },
                new DictionaryEntry { Word = "LEVIOSA", Phonemes = "L EH V IY OW Z AH" }
            }
        },

        new SpellDefinition
        {
            Keyword = "FLIPENDO",
            Threshold = "1e-20",
            DictionaryEntries = new()
            {
                new DictionaryEntry { Word = "FLIPENDO", Phonemes = "F L IH P EH N D OW" },
                new DictionaryEntry { Word = "FLIPENDO", Phonemes = "F L IY P EH N D OW" }
            }
        },

        new SpellDefinition
        {
            Keyword = "BOMBARDA",
            Threshold = "1e-30",
            DictionaryEntries = new()
            {
                new DictionaryEntry { Word = "BOMBARDA", Phonemes = "B AA M B AA R D AH" },
                new DictionaryEntry { Word = "BOMBARDA", Phonemes = "B AO M B AA R D AH" }
            }
        },

        new SpellDefinition
        {
            Keyword = "ALOHOMORA",
            Threshold = "1e-50",
            DictionaryEntries = new()
            {
                new DictionaryEntry { Word = "ALOHOMORA", Phonemes = "AH L OW HH OW M AO R AH" },
                new DictionaryEntry { Word = "ALOHOMORA", Phonemes = "AE L OW HH OW M AO R AH" },
                new DictionaryEntry { Word = "ALOHOMORA", Phonemes = "AH L OW M AO R AH" }
            }
        },

        new SpellDefinition
        {
            Keyword = "DIAGON ALLEY",
            Threshold = "1e-50",
            DictionaryEntries = new()
            {
                new DictionaryEntry { Word = "DIAGON", Phonemes = "D AY AE G AA N" },
                new DictionaryEntry { Word = "DIAGON", Phonemes = "D AY AE G AH N" },

                new DictionaryEntry { Word = "ALLEY", Phonemes = "AE L IY" },
                new DictionaryEntry { Word = "ALLEY", Phonemes = "AE L EY" }
            }
        },

        new SpellDefinition
        {
            Keyword = "DEBUG",
            Threshold = "1e-5",
            DictionaryEntries = new()
            {
                new DictionaryEntry { Word = "DEBUG", Phonemes = "D IY B AH G" },
                new DictionaryEntry { Word = "DEBUG", Phonemes = "D IH B AH G" }
            }
        },

        new SpellDefinition
        {
            Keyword = "LUMOS",
            Threshold = "1e-5",
            DictionaryEntries = new()
            {
                new DictionaryEntry { Word = "LUMOS", Phonemes = "L UW M OW S" },
                new DictionaryEntry { Word = "LUMOS", Phonemes = "L UW M AA S" }
            }
        }
    };
}