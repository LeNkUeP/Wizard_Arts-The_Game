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

    [Header("COMBO SETTINGS")]
    public float comboWindow = 1.2f;
    public int maxCombo = 3;

    [Header("COMBO COOLDOWN")]
    public float comboCooldownTime = 1.5f;

    private float comboTimer;
    private bool comboActive;

    private bool comboCooldown;
    private Coroutine comboCooldownRoutine;

    private int comboCount;

    [Header("SWING SETTINGS")]
    public float swingStartThreshold = 2.0f;
    public float swingPeakThreshold = 3.5f;
    public float swingReleaseDrop = 1.0f;
    public float swingResetThreshold = 1.0f;

    [Range(0f, 1f)]
    public float velocitySmoothing = 0.2f;

    private VelocityInteractable velocityInteractable;
    private WandSpeechManager speechManager;
    private WandSwingDetector swingDetector;

    private readonly List<Spell> randomSpellList = new();

    private bool spellmodeActivated;

    // -------------------------
    // INIT
    // -------------------------

    private void Awake()
    {
        speechManager = new WandSpeechManager();
        speechManager.BuildMappings(spells);
    }

    private void Start()
    {
        velocityInteractable = GetComponent<VelocityInteractable>();

        swingDetector = new WandSwingDetector(
            swingStartThreshold,
            swingPeakThreshold,
            swingReleaseDrop,
            swingResetThreshold,
            velocitySmoothing);

        swingDetector.OnSwingDetected += OnSwingDetected;

        BuildRandomSpellList();

        WandSpellValidator.Validate(spells);
    }

    private void OnDestroy()
    {
        if (swingDetector != null)
            swingDetector.OnSwingDetected -= OnSwingDetected;
    }

    // -------------------------
    // UPDATE
    // -------------------------

    private void FixedUpdate()
    {
        if (!spellmodeActivated || velocityInteractable == null)
            return;

        float velocity = Mathf.Abs(velocityInteractable.getVelocityValue());

        swingDetector.Update(velocity);

        HandleComboTimer();
    }

    // -------------------------
    // COMBO SYSTEM
    // -------------------------

    private void OnSwingDetected()
    {
        if (comboCooldown)
            return;

        CastTriggerSpell();

        comboCount++;

        StartOrExtendCombo();

        if (comboCount >= maxCombo)
        {
            EndCombo(true);
        }
    }

    private void StartOrExtendCombo()
    {
        comboActive = true;
        comboTimer = comboWindow;
    }

    private void HandleComboTimer()
    {
        if (!comboActive)
            return;

        comboTimer -= Time.fixedDeltaTime;

        if (comboTimer <= 0f)
        {
            EndCombo(false);
        }
    }

    private void EndCombo(bool reachedMax)
    {
        comboActive = false;
        comboTimer = 0f;

        ResetSwingState();

        StartComboCooldown();
    }

    private void StartComboCooldown()
    {
        if (comboCooldownRoutine != null)
            StopCoroutine(comboCooldownRoutine);

        comboCooldownRoutine = StartCoroutine(ComboCooldownRoutine());
    }

    private IEnumerator ComboCooldownRoutine()
    {
        comboCooldown = true;

        yield return new WaitForSeconds(comboCooldownTime);

        comboCooldown = false;
        comboCount = 0;
    }

    private void ResetSwingState()
    {
        swingDetector?.Reset();
    }

    // -------------------------
    // SPELL CASTING
    // -------------------------

    public void CastTriggerSpell()
    {
        if (comboCooldown)
            return;

        if (triggerRandomSpells)
            CastRandomSpell();
        else
            CastStandardSpell();
    }

    private void CastRandomSpell()
    {
        if (randomSpellList.Count == 0)
            return;

        int rnd = Random.Range(0, randomSpellList.Count);
        randomSpellList[rnd].Cast();
    }

    private void CastStandardSpell()
    {
        spellIndicator?.fadeIndicator();
        standardSpell?.Cast();
    }

    // -------------------------
    // SPELL MODE
    // -------------------------

    public void ActivateSpellmode()
    {
        spellmodeActivated = true;

        ResetSwingState();

        comboActive = false;
        comboCooldown = false;
        comboCount = 0;
    }

    public void DeactivateSpellmode()
    {
        spellmodeActivated = false;

        foreach (Spell spell in spells)
            spell?.DeCast();

        comboActive = false;
        comboCooldown = false;
        comboCount = 0;
    }

    // -------------------------
    // SPEECH SYSTEM
    // -------------------------

    public bool TryRecognizedSpell(string recognizedText)
    {
        if (!spellmodeActivated)
            return false;

        string normalized = recognizedText.Trim().ToUpperInvariant();

        ui?.ShowNotification(normalized);

        bool success = speechManager.TryCast(normalized);

        if (!success)
            Debug.LogWarning($"[Wand] No spell mapped: {normalized}");

        return success;
    }

    public IEnumerable<string> GetWindowsKeywords()
    {
        return speechManager.GetKeywords();
    }

    // -------------------------
    // RANDOM SPELLS
    // -------------------------

    private void BuildRandomSpellList()
    {
        randomSpellList.Clear();

        foreach (Spell spell in spells)
        {
            if (spell is MissileSpell)
                randomSpellList.Add(spell);
        }
    }

    // -------------------------
    // HOLSTER
    // -------------------------

    public void ReturnToHolster()
    {
        if (wandHolster == null)
            return;

        transform.position = wandHolster.transform.position;
        transform.rotation = wandHolster.transform.rotation;
    }

    // -------------------------
    // SPELL DEFINITIONS
    // -------------------------

    public List<SpellDefinition> BuildSpellDefinitions()
    {
        List<SpellDefinition> result = new();
        HashSet<string> usedKeywords = new();

        foreach (Spell spell in spells)
        {
            if (spell == null)
                continue;

            if (spell.DictionaryEntries == null || spell.DictionaryEntries.Count == 0)
                continue;

            string keyword = spell.AndroidKeyword;

            if (string.IsNullOrWhiteSpace(keyword))
                continue;

            if (!usedKeywords.Add(keyword))
                continue;

            SpellDefinition def = new()
            {
                Keyword = keyword,
                Threshold = spell.Threshold,
                DictionaryEntries = new List<DictionaryEntry>()
            };

            foreach (DictionaryEntry entry in spell.DictionaryEntries)
            {
                if (entry == null)
                    continue;

                def.DictionaryEntries.Add(new DictionaryEntry
                {
                    Word = entry.Word.Trim().ToUpperInvariant(),
                    Phonemes = entry.Phonemes.Trim().ToUpperInvariant()
                });
            }

            if (def.DictionaryEntries.Count > 0)
                result.Add(def);
        }

        return result;
    }
}