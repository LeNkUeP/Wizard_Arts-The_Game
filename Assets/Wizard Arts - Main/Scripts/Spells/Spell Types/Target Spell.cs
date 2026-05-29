using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using CustomAttributes;

public abstract class TargetSpell : Spell
{
    [Header("TARGET SPELL SETTINGS")]
    [SerializeField] 
    public LayerMask layerMask;
    public bool autoAim;
    [HideIfFalse("autoAim")]
    public float collisionRadius;
    public bool lookToAim;

    [Header("DEBUG SETTINGS")]
    public bool debugMode = false;
    [HideIfFalse("debugMode")]
    public GameObject debugSpell;
    [HideIfFalse("debugMode")]
    public GameObject debugOutline;
    [HideIfFalse("debugMode")]
    public float debugTimeToDestroy = 5f;
    [HideIfFalse("debugMode")]
    public float debugVisualCount = 30f;
    [HideIfFalse("debugMode")]
    public float debugVisualDistance = 1f;
    [HideIfFalse("debugMode")]
    public float debugSpellScale = 1f;
    private List<GameObject> debugSpheres = new List<GameObject>();

    private Transform aimOrigin;
    private Camera playerCamera;

    private void Start()
    {
        this.playerCamera = Camera.main;
        if (lookToAim)
        {
            aimOrigin = playerCamera.transform;
        }
        else
        {
            aimOrigin = this.spawn.transform;
        }
    }

    public override void Cast()
    {
        if (isLocked)
        {
            return;
        }

        Vector3 origin = aimOrigin.position;
        Vector3 direction = aimOrigin.TransformDirection(Vector3.forward);
        GameObject target = null;
        Vector3 hitPosition = Vector3.zero;

        // if aim help active, spherecast
        if (autoAim)
        {
            RaycastHit[] objectHits = Physics.SphereCastAll(origin, collisionRadius, direction, 100f, layerMask);
            Ray ray = new Ray(origin, direction);
            float distance = -1;
            if (objectHits.Length > 0)
            {
                foreach (RaycastHit hit in objectHits)
                {
                    float currentDistance = DistanceToRay(ray, hit.point);
                    if (currentDistance < distance || distance == -1)
                    {
                        target = hit.transform.gameObject;
                        hitPosition = hit.point;
                        distance = currentDistance;
                    }
                }
            }
        }
        // if aim help inactive, raycast
        else
        {
            RaycastHit raycastHit;
            if (Physics.Raycast(origin, direction, out raycastHit, Mathf.Infinity, layerMask))
            {
                target = raycastHit.transform.gameObject;
                hitPosition = raycastHit.point;
            }
        }

        if (debugMode)
        {
            drawDebugVisual();
        }

        OnTargetCompleted(target, hitPosition);
    }

    public float DistanceToRay(Ray ray, Vector3 point)
    {
        return Vector3.Cross(ray.direction, point - ray.origin).magnitude;
    }

    public override void DeCast()
    {
        // nothing
    }

    protected abstract void OnTargetCompleted(GameObject target, Vector3 point);
    
    public void shootAtTarget(GameObject target)
    {
        OnTargetCompleted(target, Vector3.zero);
    }

    public void drawDebugVisual()
    {
        removeDebugVisuals();

        // Create debug visuals in set distances
        for (int y = 1; y < debugVisualCount; y++)
        {
            GameObject sphere = Instantiate(this.debugOutline, this.aimOrigin.position + this.aimOrigin.TransformDirection(Vector3.forward) * y * debugVisualDistance, this.aimOrigin.rotation);
            float initialRadius = sphere.GetComponent<SphereCollider>().radius;
            float requiredScale = collisionRadius / initialRadius;
            if (!autoAim)
            {
                requiredScale = 0.1f;
            }
            sphere.transform.localScale = new Vector3(requiredScale, requiredScale, requiredScale);
            sphere.transform.parent = this.aimOrigin;
            debugSpheres.Add(sphere);
            Destroy(sphere, debugTimeToDestroy);
        }
    }

    public void removeDebugVisuals()
    {
        // destroy all current debug visuals
        foreach (GameObject sphere in debugSpheres)
        {
            Destroy(sphere);
        }
        debugSpheres.Clear();
    }
}
