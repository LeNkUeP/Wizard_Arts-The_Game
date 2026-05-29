using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class HealthVignette : MonoBehaviour
{
    [Header("VIGNETTE SETTINGS")]
    public float[] intensities = { 0.0f, 0.4f, 0.6f, 0.7f, 0.8f, 0.9f, 1f};
    public float[] smoothnesses = { 0.0f, 0.4f, 0.6f, 0.7f, 0.8f, 0.9f, 1f};
    public float lerpDuration = 2;
    public Volume volume = null;

    private int currentState = 0;
    private Vignette vignette;

    private void Start()
    {
        if (volume.profile.TryGet(out Vignette vignette))
        {
            this.vignette = vignette;
            vignette.intensity.Override(0);
            vignette.smoothness.Override(0);
        }
    }

    public void FadeToNextState()
    {
        if (currentState < intensities.Length-1)
        {
            currentState += 1;
            StopAllCoroutines();
            StartCoroutine(FadeVignette());
        }
    }

    public void FadeToLastState()
    {
        if (currentState > 0)
        {
            currentState -= 1;
            StopAllCoroutines();
            StartCoroutine(FadeVignette());
        }
    }

    public void FadeToStartState()
    {
        if (vignette != null)
        {
            currentState = 0;
            StopAllCoroutines();
            StartCoroutine(FadeVignette());
        }
    }

    IEnumerator FadeVignette()
    {
        if (vignette != null)
        {
            float timeElapsed = 0;
            while (timeElapsed < lerpDuration)
            {
                vignette.intensity.Override(Mathf.Lerp(vignette.intensity.value, intensities[currentState], timeElapsed / lerpDuration));
                vignette.smoothness.Override(Mathf.Lerp(vignette.smoothness.value, smoothnesses[currentState], timeElapsed / lerpDuration));
                timeElapsed += Time.deltaTime;
                yield return null;
            }
        }
    }
}
