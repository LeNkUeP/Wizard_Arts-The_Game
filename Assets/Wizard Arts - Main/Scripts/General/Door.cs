using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Animator animator;
    public AudioClip openSound;
    public AudioClip closeSound;

    [Header("Settings")]
    public LayerMask triggerLayers;
    public bool stayOpen = false;
    public float timeToClose = 5f;

    private AudioSource audioSource;
    private bool isOpen = false;

    private void Start()
    {
        audioSource = GetComponentInChildren<AudioSource>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((triggerLayers.value & (1 << other.gameObject.layer)) != 0)
        {
            OpenDoor();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!stayOpen)
        {
            if ((triggerLayers.value & (1 << other.gameObject.layer)) != 0)
            {
                CloseDoor();
            }
        }
    }

    public void OpenDoor()
    {
        if (!isOpen)
        {
            animator.SetBool("isOpen", true);
            isOpen = true;

            if (audioSource && openSound)
            {
                audioSource.clip = openSound;
                audioSource.Play();
            }

            if (stayOpen)
            {
                StartCoroutine(CloseAfterDelay());
            }
        }
    }

    public void CloseDoor()
    {
        if (isOpen)
        {
            animator.SetBool("isOpen", false);
            isOpen = false;

            if (audioSource && closeSound)
            {
                audioSource.clip = closeSound;
                audioSource.Play();
            }
        }
    }

    public IEnumerator CloseAfterDelay()
    {
        yield return new WaitForSeconds(timeToClose);
        CloseDoor();
    }
}