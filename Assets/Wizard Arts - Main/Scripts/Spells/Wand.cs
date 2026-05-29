using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Wand : MonoBehaviour
{
    [Header("WAND SETTINGS")]
    public SpeechRecognitionUI ui;
    public GameObject wandHolster;
    public SpellIndicator spellIndicator;

    [Header("SPELL SETTINGS")]
    public Spell[] spells;
    public Spell standardSpell;
    public bool triggerRandomSpells;

    [Header("STANDARD SPELL SETTINGS")]
    public float standardSpellCooldown = 0.25f;

    [Header("SWING SETTINGS")]
    [Tooltip("Ab dieser Geschwindigkeit beginnt ein möglicher Swing.")]
    public float swingStartThreshold = 2.0f;

    [Tooltip("Der höchste Punkt des Swings muss mindestens diesen Wert erreichen.")]
    public float swingPeakThreshold = 3.5f;

    [Tooltip("Wenn die Geschwindigkeit nach dem Peak um diesen Wert abfällt, wird der Swing ausgelöst.")]
    public float swingReleaseDrop = 1.0f;

    [Tooltip("Erst unter diesem Wert darf wieder ein neuer Swing erkannt werden.")]
    public float swingResetThreshold = 1.0f;

    [Tooltip("Glättet die Velocity etwas für stabilere Erkennung.")]
    [Range(0f, 1f)]
    public float velocitySmoothing = 0.2f;

    private readonly Dictionary<string, Action> speechActions = new();
    private readonly List<Spell> randomSpellList = new();

    private VelocityInteractable velocityInteractable;

    private bool spellmodeActivated = false;
    private bool cooldown = false;

    private bool swingArmed = true;
    private bool trackingSwing = false;

    private float smoothedVelocity = 0f;
    private float currentSwingPeak = 0f;

    private void Start()
    {
        velocityInteractable = GetComponent<VelocityInteractable>();
        BuildSpeechMappings();
        ValidateSpells();
    }

    private void BuildSpeechMappings()
    {
        speechActions.Clear();
        randomSpellList.Clear();

        foreach (Spell spell in spells)
        {
            if (spell == null)
                continue;

            foreach (string phrase in spell.WindowsPhrases)
            {
                RegisterPhrase(phrase, spell);
            }

            if (spell is MissileSpell)
            {
                randomSpellList.Add(spell);
            }
        }

        Debug.Log($"[Wand] Registered {speechActions.Count} speech mappings.");
    }

    private void RegisterPhrase(string phrase, Spell spell)
    {
        string normalized = NormalizePhrase(phrase);

        if (string.IsNullOrWhiteSpace(normalized) || spell == null)
            return;

        if (speechActions.ContainsKey(normalized))
        {
            Debug.LogWarning($"[Wand] Duplicate speech mapping for '{normalized}'. Overwriting previous spell mapping.");
        }

        speechActions[normalized] = () =>
        {
            if (spell.isLocked)
            {
                Debug.Log($"[Wand] Spell is locked: {normalized}");
                return;
            }

            spell.Cast();
        };
    }

    private string NormalizePhrase(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        return text.Trim().ToUpperInvariant();
    }

    private void ValidateSpells()
    {
        HashSet<string> spellKeys = new();
        Dictionary<string, string> phraseOwners = new();

        foreach (Spell spell in spells)
        {
            if (spell == null)
                continue;

            if (!spellKeys.Add(spell.SpellKey))
            {
                Debug.LogError($"[Wand] Duplicate SpellKey detected: {spell.SpellKey}");
            }

            foreach (string phrase in spell.WindowsPhrases)
            {
                if (phraseOwners.TryGetValue(phrase, out string owner))
                {
                    Debug.LogWarning($"[Wand] Phrase '{phrase}' is used by both '{owner}' and '{spell.SpellKey}'.");
                }
                else
                {
                    phraseOwners[phrase] = spell.SpellKey;
                }
            }

            if (spell.DictionaryEntries == null || spell.DictionaryEntries.Count == 0)
            {
                Debug.LogWarning($"[Wand] Spell '{spell.SpellKey}' has no PocketSphinx dictionary entries.");
            }
        }
    }

    public bool TryRecognizedSpell(string recognizedText)
    {
        string normalized = NormalizePhrase(recognizedText);

        if (string.IsNullOrWhiteSpace(normalized))
            return false;

        if (!spellmodeActivated)
        {
            Debug.Log($"[Wand] Ignored recognized spell because spellmode is inactive: {normalized}");
            return false;
        }

        if (ui != null)
        {
            ui.ShowNotification(normalized);
        }

        if (speechActions.TryGetValue(normalized, out Action action) && action != null)
        {
            Debug.Log($"[Wand] Casting spell from speech: {normalized}");
            action.Invoke();
            return true;
        }

        Debug.LogWarning($"[Wand] No spell mapped for recognized phrase: {normalized}");
        return false;
    }

    public IEnumerable<string> GetWindowsKeywords()
    {
        HashSet<string> result = new();

        foreach (Spell spell in spells)
        {
            if (spell == null)
                continue;

            foreach (string phrase in spell.WindowsPhrases)
            {
                string normalized = NormalizePhrase(phrase);
                if (!string.IsNullOrWhiteSpace(normalized))
                {
                    result.Add(normalized);
                }
            }
        }

        return result;
    }

    public List<SpellDefinition> BuildSpellDefinitions()
    {
        List<SpellDefinition> result = new();
        HashSet<string> usedKeywords = new();

        foreach (Spell spell in spells)
        {
            if (spell == null)
                continue;

            if (spell.DictionaryEntries == null || spell.DictionaryEntries.Count == 0)
            {
                Debug.LogWarning($"[Wand] Skipping spell '{spell.SpellKey}' for Android because no dictionary entries exist.");
                continue;
            }

            string keyword = spell.AndroidKeyword;

            if (string.IsNullOrWhiteSpace(keyword))
            {
                Debug.LogWarning($"[Wand] Skipping spell '{spell.SpellKey}' because AndroidKeyword is empty.");
                continue;
            }

            if (!usedKeywords.Add(keyword))
            {
                Debug.LogError($"[Wand] Duplicate Android keyword detected: {keyword}");
                continue;
            }

            SpellDefinition definition = new SpellDefinition
            {
                Keyword = keyword,
                Threshold = spell.Threshold,
                DictionaryEntries = new List<DictionaryEntry>()
            };

            foreach (DictionaryEntry entry in spell.DictionaryEntries)
            {
                if (entry == null)
                    continue;

                if (string.IsNullOrWhiteSpace(entry.Word) || string.IsNullOrWhiteSpace(entry.Phonemes))
                {
                    Debug.LogWarning($"[Wand] Spell '{spell.SpellKey}' contains an invalid dictionary entry and it will be skipped.");
                    continue;
                }

                definition.DictionaryEntries.Add(new DictionaryEntry
                {
                    Word = entry.Word.Trim().ToUpperInvariant(),
                    Phonemes = entry.Phonemes.Trim().ToUpperInvariant()
                });
            }

            if (definition.DictionaryEntries.Count == 0)
            {
                Debug.LogWarning($"[Wand] Skipping spell '{spell.SpellKey}' because all dictionary entries were invalid.");
                continue;
            }

            result.Add(definition);
        }

        return result;
    }

    public void CastTriggerSpell()
    {
        if (triggerRandomSpells)
        {
            CastRandomSpell();
        }
        else
        {
            CastStandardSpell();
        }
    }

    private void CastRandomSpell()
    {
        if (randomSpellList.Count == 0)
        {
            Debug.LogWarning("[Wand] No random missile spells available.");
            return;
        }

        int rnd = Random.Range(0, randomSpellList.Count);
        randomSpellList[rnd].Cast();
    }

    private void CastStandardSpell()
    {
        if (spellIndicator != null)
        {
            spellIndicator.fadeIndicator();
        }

        if (standardSpell != null)
        {
            standardSpell.Cast();
        }
    }

    public void DeCastAllSpells()
    {
        foreach (Spell spell in spells)
        {
            if (spell != null)
            {
                spell.DeCast();
            }
        }

        ResetSwingState();
        StartCoroutine(Cooldown(standardSpellCooldown));
    }

    public void ReturnToHolster()
    {
        if (wandHolster != null)
        {
            transform.position = wandHolster.transform.position;
            transform.rotation = wandHolster.transform.rotation;
        }
    }

    public void ActivateSpellmode()
    {
        spellmodeActivated = true;
        ResetSwingState();
    }

    public void DeactivateSpellmode()
    {
        spellmodeActivated = false;
        DeCastAllSpells();
    }

    private void FixedUpdate()
    {
        if (!spellmodeActivated || cooldown || velocityInteractable == null)
            return;

        float rawVelocity = Mathf.Abs(velocityInteractable.getVelocityValue());
        smoothedVelocity = Mathf.Lerp(smoothedVelocity, rawVelocity, 1f - velocitySmoothing);

        HandleSwingDetection(smoothedVelocity);
    }

    private void HandleSwingDetection(float velocity)
    {
        if (!trackingSwing)
        {
            if (swingArmed && velocity >= swingStartThreshold)
            {
                trackingSwing = true;
                currentSwingPeak = velocity;
            }
        }
        else
        {
            if (velocity > currentSwingPeak)
            {
                currentSwingPeak = velocity;
            }

            bool peakStrongEnough = currentSwingPeak >= swingPeakThreshold;
            bool droppedEnoughAfterPeak = velocity <= currentSwingPeak - swingReleaseDrop;

            if (peakStrongEnough && droppedEnoughAfterPeak)
            {
                swingArmed = false;
                trackingSwing = false;
                currentSwingPeak = 0f;

                CastTriggerSpell();
                StartCoroutine(Cooldown(standardSpellCooldown));
                return;
            }

            if (velocity <= swingResetThreshold)
            {
                trackingSwing = false;
                currentSwingPeak = 0f;
            }
        }

        if (!swingArmed && velocity <= swingResetThreshold)
        {
            swingArmed = true;
        }
    }

    private void ResetSwingState()
    {
        swingArmed = true;
        trackingSwing = false;
        currentSwingPeak = 0f;
        smoothedVelocity = 0f;
    }

    private IEnumerator Cooldown(float time)
    {
        cooldown = true;
        yield return new WaitForSeconds(time);
        cooldown = false;
    }
}