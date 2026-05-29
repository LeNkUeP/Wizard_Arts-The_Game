using UnityEngine;

public class SpellRecognizerBridge
{
    private const string PluginClassName = "com.lenkuep.questspells.QuestSpellRecognizer";
    private AndroidJavaObject _pluginInstance;

    public bool IsInitialized => _pluginInstance != null;

    public void Initialize(string unityGameObjectName, string dictionaryPath, string keywordFilePath)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        using var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

        _pluginInstance = new AndroidJavaObject(
            PluginClassName,
            activity,
            unityGameObjectName,
            dictionaryPath,
            keywordFilePath
        );
#else
        Debug.Log("[SpellRecognizerBridge] Initialize skipped: not on Android device.");
#endif
    }

    public void ReloadSpellFiles(string dictionaryPath, string keywordFilePath)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        _pluginInstance?.Call("reloadSpellFiles", dictionaryPath, keywordFilePath);
#endif
    }

    public void StartListening()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        _pluginInstance?.Call("startListening");
#endif
    }

    public void StopListening()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        _pluginInstance?.Call("stopListening");
#endif
    }

    public void Shutdown()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (_pluginInstance != null)
        {
            _pluginInstance.Call("shutdown");
            _pluginInstance.Dispose();
            _pluginInstance = null;
        }
#endif
    }
}