using System.Collections;
using UnityEngine;

public class Alohomora : StationarySpell
{
    [Header("ALOHOMORA Settings")]
    public float sphereRadius = 0.5f;
    public float lifetime = 0.5f;
    public LayerMask doorLayer;

    protected override void OnSpellCasted()
    {
        SpawnOpeningSphere();
        StartCoroutine(StopVisual());
    }

    protected override void OnSpellDeCasted()
    {
        // nothing
    }

    private void SpawnOpeningSphere()
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);

        //sphere.transform.parent = transform;
        sphere.transform.position = this.spawn.transform.position;
        sphere.transform.rotation = this.spawn.transform.rotation;
        sphere.transform.localScale = Vector3.one * sphereRadius;

        Collider col = sphere.GetComponent<Collider>();
        col.isTrigger = true;

        sphere.layer = Mathf.RoundToInt(Mathf.Log(doorLayer.value, 2));

        Rigidbody rb = sphere.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.isKinematic = true;

        Renderer renderer = sphere.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.enabled = false;
        }

        Destroy(sphere, lifetime);
    }

    public IEnumerator StopVisual()
    {
        yield return new WaitForSeconds(1f);
        DeCast();
    }
}