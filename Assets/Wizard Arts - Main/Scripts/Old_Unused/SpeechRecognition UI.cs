using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpeechRecognitionUI : MonoBehaviour
{
    public TMP_Text notificationText; // Referenz auf das Textfeld für die Benachrichtigung

    void Start()
    {
        // Verstecke die Benachrichtigung zu Beginn
        //notificationText.gameObject.SetActive(false);
    }

    // Methode, um die Benachrichtigung anzuzeigen
    public void ShowNotification(string message)
    {
        // Setze den Text der Benachrichtigung
        notificationText.text = message;

        // Zeige die Benachrichtigung an
        //notificationText.gameObject.SetActive(true);

        // Starte einen Timer, um die Benachrichtigung nach ein paar Sekunden auszublenden (optional)
        //StartCoroutine(HideNotificationCo());
    }

    // Methode, um die Benachrichtigung auszublenden
    public void HideNotification()
    {
        // Verstecke die Benachrichtigung
        notificationText.gameObject.SetActive(false);
    }

    // Coroutine, um die Benachrichtigung nach ein paar Sekunden auszublenden (optional)
    private IEnumerator HideNotificationCo()
    {
        yield return new WaitForSeconds(2f); // Wartezeit in Sekunden
        HideNotification(); // Verstecke die Benachrichtigung
    }
}
