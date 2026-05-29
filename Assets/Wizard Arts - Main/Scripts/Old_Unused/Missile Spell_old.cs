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

public abstract class MissileSpellOld : TargetSpell
{
    [Header("MISSILE SETTINGS")]
    public float speed;
    public float damage;

    protected override void OnTargetCompleted(GameObject target, Vector3 point)
    {
        GameObject spell = Instantiate(this.visual, this.spawn.transform.position, this.spawn.transform.rotation);

        if (debugMode)
        {
            drawDebugSpellVisual(spell);
        }

        this.sound.Play();
        StartCoroutine(MoveSpell(spell, target));
    }

    IEnumerator MoveSpell(GameObject spell, GameObject target)
    {

        while (spell != null)
        {
            if (target != null)
            {
                float distance = Vector3.Distance(target.transform.position, spell.transform.position);
                Quaternion rotation = spell.transform.rotation;
                spell.transform.LookAt(target.transform);
                float rotationDifference = Math.Abs(spell.transform.rotation.eulerAngles.y - rotation.eulerAngles.y);

                // Normal Range
                if (distance > 2f)
                {
                    spell.transform.position += (target.transform.position - spell.transform.position).normalized * speed * Time.deltaTime;
                }
                // Lock On Range
                else if (distance > 0.5f)
                {
                    if (rotationDifference > 3)
                    {
                        spell.transform.rotation = rotation;
                        StartCoroutine(SelfDestruct(spell, 2f));
                        target = null;
                    }
                    else
                    {
                        spell.transform.position += (target.transform.position - spell.transform.position).normalized * speed * Time.deltaTime;
                    }
                }
                // Collision Range
                else
                {
                    // hit
                    StartCoroutine(SelfDestruct(spell, 0f));
                    OnCollision(target);
                    yield break;
                }
            }
            else
            {
                spell.transform.position += spell.transform.forward * speed * Time.deltaTime;
                StartCoroutine(SelfDestruct(spell, 5f));
            }
        yield return null;
        }
    }

    IEnumerator SelfDestruct(GameObject spell, float duration)
    {
        yield return new WaitForSeconds(duration);
        if (spell != null)
        {
            Destroy(spell);
        }
    }

    protected abstract void OnCollision(GameObject hit);
    
    public void drawDebugSpellVisual(GameObject spell)
    {
        // Clear Debug Sphere visualizing spell
        GameObject spellSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(spellSphere.GetComponent<SphereCollider>());
        spellSphere.transform.position = spell.transform.position;
        spellSphere.transform.parent = spell.transform;
        spellSphere.transform.localScale = new Vector3(debugSpellScale, debugSpellScale, debugSpellScale);
        //spellSphere.GetComponent<MeshRenderer>().material = debugMaterial;
        Destroy(spellSphere, debugTimeToDestroy);
    }
}
