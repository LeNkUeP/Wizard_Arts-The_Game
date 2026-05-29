using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpellIndicator : MonoBehaviour
{
    [Header("INDICATOR SETTINGS")]
    public float intensity = 2f;
    public float range = 3f;
    public float fadeSpeed = 2f;

    public Light lightSource;
    public ParticleSystem particles;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void fadeIndicator()
    {
        particles.Clear();
        particles.Play();
    }

    IEnumerator FadeParticles()
    {
        particles.Play();
        yield return null;
    }

    IEnumerator FadeLight()
    {
        while (lightSource.intensity > 0)
        {
            lightSource.intensity = Mathf.Lerp(lightSource.intensity, intensity, Time.deltaTime * fadeSpeed);
            yield return null;
        }
    }
}
