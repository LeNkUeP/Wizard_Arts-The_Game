using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Android;

#if UNITY_EDITOR || UNITY_STANDALONE_WIN
using UnityEngine.Windows.Speech;
#endif

public class SpellRecognitionManager : MonoBehaviour
{
    [SerializeField] private string unityReceiverObjectName = "SpellRecognitionManager";
    [SerializeField] private Wand targetWand;

    private SpellRecognizerBridge _bridge;
    private bool _permissionRequested;

    #if UNITY_EDITOR || UNITY_STANDALONE_WIN
    private KeywordRecognizer _keywordRecognizer;
    private readonly Dictionary<string, Action> _windowsActions = new();
    #endif

    private void Awake()
    {
        Debug.Log("[SpellRecognitionManager] Awake");
        gameObject.name = unityReceiverObjectName;
        _bridge = new SpellRecognizerBridge();

        if (targetWand == null)
        {
            targetWand = FindFirstObjectByType<Wand>();
        }
    }

    private void Start()
    {
        Debug.Log("[SpellRecognitionManager] Start");

        #if UNITY_ANDROID && !UNITY_EDITOR
        EnsureMicPermissionAndStart();
        #else
        StartWindowsRecognizer();
        #endif
    }

    #if UNITY_ANDROID && !UNITY_EDITOR
    private void EnsureMicPermissionAndStart()
    {
        if (Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            InitAndroidRecognizerAndStart();
            return;
        }

        if (_permissionRequested)
            return;

        _permissionRequested = true;

        var callbacks = new PermissionCallbacks();

        callbacks.PermissionGranted += _ =>
        {
            Debug.Log("[SpellRecognitionManager] Microphone permission granted.");
            InitAndroidRecognizerAndStart();
        };

        callbacks.PermissionDenied += _ =>
        {
            Debug.LogWarning("[SpellRecognitionManager] Microphone permission denied.");
        };

        callbacks.PermissionDeniedAndDontAskAgain += _ =>
        {
            Debug.LogError("[SpellRecognitionManager] Microphone permission denied permanently.");
        };

        Permission.RequestUserPermission(Permission.Microphone, callbacks);
    }

    private void InitAndroidRecognizerAndStart()
    {
        Debug.Log("[SpellRecognitionManager] InitAndroidRecognizerAndStart");

        if (targetWand == null)
        {
            targetWand = FindFirstObjectByType<Wand>();
        }

        if (targetWand == null)
        {
            Debug.LogError("[SpellRecognitionManager] No Wand assigned/found.");
            return;
        }

        List<SpellDefinition> spellDefinitions = targetWand.BuildSpellDefinitions();

        if (spellDefinitions.Count == 0)
        {
            Debug.LogError("[SpellRecognitionManager] No valid spell definitions generated for Android.");
            return;
        }

        SpellFileWriter.WriteFiles(spellDefinitions);

        string dictPath = SpellFileWriter.GetDictionaryPath();
        string kwsPath = SpellFileWriter.GetKeywordFilePath();

        Debug.Log($"[SpellRecognitionManager] dictPath: {dictPath}");
        Debug.Log($"[SpellRecognitionManager] kwsPath: {kwsPath}");

        if (!_bridge.IsInitialized)
        {
            _bridge.Initialize(unityReceiverObjectName, dictPath, kwsPath);
        }

        _bridge.StartListening();
    }

    public void ReloadSpells()
    {
        if (targetWand == null)
        {
            targetWand = FindFirstObjectByType<Wand>();
        }

        if (targetWand == null)
        {
            Debug.LogError("[SpellRecognitionManager] No Wand assigned/found.");
            return;
        }

        List<SpellDefinition> spellDefinitions = targetWand.BuildSpellDefinitions();

        if (spellDefinitions.Count == 0)
        {
            Debug.LogError("[SpellRecognitionManager] No valid spell definitions generated for Android reload.");
            return;
        }

        SpellFileWriter.WriteFiles(spellDefinitions);

        string dictPath = SpellFileWriter.GetDictionaryPath();
        string kwsPath = SpellFileWriter.GetKeywordFilePath();

        Debug.Log("[SpellRecognitionManager] Reloading Android spells...");

        if (_bridge != null && _bridge.IsInitialized)
        {
            _bridge.ReloadSpellFiles(dictPath, kwsPath);
        }
        else
        {
            _bridge.Initialize(unityReceiverObjectName, dictPath, kwsPath);
            _bridge.StartListening();
        }
    }
    #endif

    #if UNITY_EDITOR || UNITY_STANDALONE_WIN
    private void StartWindowsRecognizer()
    {
        if (targetWand == null)
        {
            targetWand = FindFirstObjectByType<Wand>();
        }

        if (targetWand == null)
        {
            Debug.LogError("[SpellRecognitionManager] No Wand found for Windows speech recognition.");
            return;
        }

        _windowsActions.Clear();

        foreach (string keyword in targetWand.GetWindowsKeywords())
        {
            string localKeyword = keyword;
            _windowsActions[localKeyword] = () => OnSpellRecognized(localKeyword);
        }

        if (_windowsActions.Count == 0)
        {
            Debug.LogWarning("[SpellRecognitionManager] No Windows keywords found.");
            return;
        }

        _keywordRecognizer = new KeywordRecognizer(_windowsActions.Keys.ToArray());
        _keywordRecognizer.OnPhraseRecognized += OnWindowsPhraseRecognized;
        _keywordRecognizer.Start();

        Debug.Log($"[SpellRecognitionManager] Windows recognizer started with {_windowsActions.Count} keywords.");
    }

    private void OnWindowsPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        string recognized = args.text.Trim().ToUpperInvariant();

        if (_windowsActions.TryGetValue(recognized, out Action action) && action != null)
        {
            action.Invoke();
        }
    }

    private void StopWindowsRecognizer()
    {
        if (_keywordRecognizer == null)
            return;

        if (_keywordRecognizer.IsRunning)
        {
            _keywordRecognizer.Stop();
        }

        _keywordRecognizer.OnPhraseRecognized -= OnWindowsPhraseRecognized;
        _keywordRecognizer.Dispose();
        _keywordRecognizer = null;
    }
    #endif

    public void OnSpellLog(string message)
    {
        Debug.Log($"[SpellRecognitionManager] {message}");
    }

    public void OnSpellError(string error)
    {
        Debug.LogError($"[SpellRecognitionManager] {error}");
    }

    public void OnSpellRecognized(string spell)
    {
        Debug.Log($"[SpellRecognitionManager] Spell recognized: {spell}");

        if (targetWand == null)
        {
            targetWand = FindFirstObjectByType<Wand>();
        }

        if (targetWand == null)
        {
            Debug.LogWarning("[SpellRecognitionManager] No Wand found to receive recognized spell.");
            return;
        }

        targetWand.TryRecognizedSpell(spell);
    }

    private void OnDestroy()
    {
        #if UNITY_EDITOR || UNITY_STANDALONE_WIN
        StopWindowsRecognizer();
        #endif

        _bridge?.Shutdown();
    }

    private void OnApplicationPause(bool pause)
    {
        #if UNITY_ANDROID && !UNITY_EDITOR
        if (_bridge == null || !_bridge.IsInitialized)
            return;

        if (pause) _bridge.StopListening();
        else _bridge.StartListening();
        #endif
    }
}