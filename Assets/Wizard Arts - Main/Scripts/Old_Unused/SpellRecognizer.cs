using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Android;
#if (UNITY_EDITOR) || (UNITY_STANDALONE_WIN)
using UnityEngine.Windows.Speech;
#endif

public class SpellRecognizer : MonoBehaviour
{
    public Spell[] spells;

    #if (UNITY_EDITOR) || (UNITY_STANDALONE_WIN)
    public ConfidenceLevel confidence = ConfidenceLevel.Medium;
    private Dictionary<string, Action> keywordActions = new Dictionary<string, Action>();
    private KeywordRecognizer keywordRecognizer;
    #endif

    private AndroidJavaObject speechRecognizer;
    private string recognizedText;
    public SpeechRecognitionUI ui;

    public Lumos lumosSpell;
    public Standard standardSpell;

    private const int VOICE_RECOGNITION_REQUEST_CODE = 1001; // Code für die Spracherkennungsanfrage


#if (UNITY_EDITOR) || (UNITY_STANDALONE_WIN)
    // Start is called before the first frame update
    void Start()
    {
        if (spells.Length == 0)
        {
            keywordActions.Add("lumoß", lumosSpell.Cast);
            keywordActions.Add("lumoss", lumosSpell.Cast);
            keywordActions.Add("humoß", lumosSpell.Cast);
            keywordActions.Add("umoß", lumosSpell.Cast);
            keywordActions.Add("lumes", lumosSpell.Cast);
            keywordActions.Add("stupor", standardSpell.Cast);
            keywordActions.Add("stupifei", Stupor);
            keywordActions.Add("ztupifei", Stupor);
            keywordActions.Add("inzendio", Inzendio);
            keywordActions.Add("incendio", Inzendio);
            keywordActions.Add("Avada Kedavra", AvadaKedavra);
            keywordActions.Add("Akio", null);
            keywordActions.Add("Depulso", null);
            keywordActions.Add("Reparo", null);
            keywordActions.Add("Krozio", null);
            keywordActions.Add("Askendio", null);
            keywordActions.Add("Sektrum Sempra", null);
            keywordActions.Add("Okulus Reparo", null);
            keywordActions.Add("Schluck Schnecken", null);
            keywordActions.Add("Imperio", null);
            keywordActions.Add("Bombada", null);
        }
        else
        {
            foreach (Spell spell in spells)
            {
                // add all vocals
                //for (int i = 0; i < spell.vocals.Length; i++)
                //{
                //    keywordActions.Add(spell.vocals[i], spell.Cast);
                //}
            }
        }

        keywordRecognizer = new KeywordRecognizer(keywordActions.Keys.ToArray(), confidence);
        keywordRecognizer.OnPhraseRecognized += OnKeywordsRecognized;
        keywordRecognizer.Start();
    }

    private void OnKeywordsRecognized(PhraseRecognizedEventArgs args)
    {
        ui.ShowNotification(args.text);
        Debug.Log("Keyword detected! Keyword: " + args.text);
        if (keywordActions[args.text] != null)
        {
            keywordActions[args.text].Invoke();
        }
    }
#endif

    private void Stupor()
    {
        Debug.Log("Stupor");
    }

    private void Inzendio()
    {
        Debug.Log("Inzendio");
    }

    private void AvadaKedavra()
    {
        Debug.Log("Avada Kedavra");
    }




    // *************
    // ANDROID STUFF
    // *************


    void Start3()
    {
        StartCoroutine(StartMicrophone());
        speechRecognizer = new AndroidJavaObject("android.speech.SpeechRecognizer");
        AndroidJavaClass unityPlayerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayerClass.GetStatic<AndroidJavaObject>("currentActivity");

        // Erstelle das SpeechRecognizer-Objekt auf dem UI-Thread
        currentActivity.Call("runOnUiThread", new AndroidJavaRunnable(StartListening2));
    }

    private IEnumerator StartMicrophone()
    {
        // Warte einen Frame, um sicherzustellen, dass die Berechtigungsabfrage aufgerufen wird
        yield return null;

        // Starte das Mikrofon
        string microphoneDevice = Microphone.devices.Length > 0 ? Microphone.devices[0] : null;
        if (microphoneDevice != null)
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();

            audioSource.clip = Microphone.Start(microphoneDevice, true, 1, 44100);
            audioSource.loop = true;

            // Warte, bis das Mikrofon bereit ist
            while (!(Microphone.GetPosition(null) > 0)) { }

            // Starte die Aufnahme
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("No microphone device found.");
        }
    }

    void Start2()
    {
        // Versuche, das Mikrofon zu starten
        StartCoroutine(StartMicrophone());

        // Überprüfe, ob die Berechtigung zum Zugriff auf das Mikrofon erteilt wurde
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            // Fordere die Berechtigung zum Zugriff auf das Mikrofon an
            Permission.RequestUserPermission(Permission.Microphone);
        }

        // Starte die Spracherkennung, wenn die Berechtigung erteilt wurde
        if (Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            StartListening2();
        }
    }

    void StartListening2()
    {
        ui.ShowNotification("Waiting");

        // Starte die Android-Spracherkennung
        AndroidJavaClass unityPlayerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayerClass.GetStatic<AndroidJavaObject>("currentActivity");
        AndroidJavaObject voiceRecognizer = new AndroidJavaObject("android.speech.Recognizer");
        currentActivity.Call("startActivityForResult", voiceRecognizer, VOICE_RECOGNITION_REQUEST_CODE);
    }

    void StartListening6()
    {
        ui.ShowNotification("Waiting");

        // Starte die Android-Spracherkennung
        AndroidJavaClass unityPlayerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayerClass.GetStatic<AndroidJavaObject>("currentActivity");
        AndroidJavaObject voiceRecognizer = new AndroidJavaObject("android.speech.Recognizer");
        currentActivity.Call("startActivityForResult", voiceRecognizer, VOICE_RECOGNITION_REQUEST_CODE);
    }

    void onActivityResult22(string recognizedText)
    {
        ui.ShowNotification(recognizedText);
        Debug.Log("Recognized Texts: " + recognizedText);
        // Hier kannst du den erkannten Text weiterverarbeiten, z.B. in deine Spiellogik integrieren

        // Starte die Spracherkennung erneut
        //StartListening2();
    }

    private const int REQUEST_CODE = 1000;

    public void StartVoiceRecognition()
    {
        AndroidJavaClass unityPlayerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayerClass.GetStatic<AndroidJavaObject>("currentActivity");

        AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent", "android.speech.action.RECOGNIZE_SPEECH");
        intent.Call<AndroidJavaObject>("putExtra", "android.speech.extra.CALLING_PACKAGE", currentActivity.Call<string>("getPackageName"));
        intent.Call<AndroidJavaObject>("putExtra", "android.speech.extra.LANGUAGE_MODEL", "free_form");
        intent.Call<AndroidJavaObject>("putExtra", "android.speech.extra.MAX_RESULTS", 1000);
        intent.Call<AndroidJavaObject>("putExtra", "android.speech.extra.LANGUAGE", "en-US");
        intent.Call<AndroidJavaObject>("putExtra", "android.speech.extra.PROMPT", "Your Prompt");

        currentActivity.Call("startActivityForResult", intent, REQUEST_CODE);
    }

    private void HandleVoiceRecognitionResult(string result)
    {
        Debug.Log("Voice Recognition Result: " + result);
    }

    void onActivityResult(int requestCode, int resultCode, AndroidJavaObject data)
    {
        Debug.Log("Finally");
        if (requestCode == REQUEST_CODE && resultCode == -1)
        {
            string result = data.Call<string>("getStringExtra", "android.speech.extra.RESULTS");
            HandleVoiceRecognitionResult(result);
        }
    }
    void Start22()
    {
        Debug.Log("Test123");
        AndroidJavaClass unityPlayerClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayerClass.GetStatic<AndroidJavaObject>("currentActivity");
        currentActivity.Call("runOnUiThread", new AndroidJavaRunnable(StartVoiceRecognition));
    }

    void StartListening()
    {
        ui.ShowNotification("Waiting");
        AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent");
        speechRecognizer.Call("startListening", intent);
    }

    void OnSpeechRecognized44(string result)
    {
        ui.ShowNotification(result);
        recognizedText = result;
        if (recognizedText.Equals("Lumos"))
        {
            lumosSpell.Cast();
        }
        Debug.Log("Speech recognized: " + recognizedText);
    }
}
