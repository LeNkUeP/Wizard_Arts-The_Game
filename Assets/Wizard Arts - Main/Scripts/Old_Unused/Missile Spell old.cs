using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public abstract class MissileSpellold : TargetSpell
{
    [Header("MISSILE SETTINGS")]
    public float spellLifetime = 6;
    public int damage = 1;
    [SerializeField]
    public LayerMask collisionLayerMask;
    public float spellColliderSize = 0.5f;

    [Header("movement")]
    public float speed = 15;
    public float rotateSpeed = 95;
    public float maximalRotation = 100;

    [Header("prediction")]
    public float maxDistancePredict = 100;
    public float minDistancePredict = 5;
    public float maxTimePrediction = 5;
    private Vector3 standardPrediction, deviatedPrediction;

    [Header("deviation")]
    public float deviationAmount = 50;
    public float deviationSpeed = 2;

    protected override void OnTargetCompleted(GameObject target, Vector3 point)
    {
        GameObject spell = Instantiate(this.visual, this.spawn.transform.position, this.spawn.transform.rotation);

        Rigidbody rb = spell.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        ParryableMissile parryableMissile = spell.AddComponent<ParryableMissile>();
        parryableMissile.Initialize(this.spawn.transform.root);

        if (debugMode)
        {
            DrawDebugSpellVisual(spell);
        }

        this.sound.Play();

        if (target == null)
        {
            Coroutine coroutine = StartCoroutine(MoveSpell(spell, parryableMissile));
            DestroySpell(spell, coroutine, spellLifetime);
        }
        else
        {
            Coroutine coroutine = StartCoroutine(FollowTarget(spell, target, parryableMissile));
            DestroySpell(spell, coroutine, spellLifetime);
        }
    }

    public void CreateSpellInstance()
    {

    }

    IEnumerator FollowTarget(GameObject spell, GameObject target, ParryableMissile parryableMissile)
    {
        bool missed = false;
        Rigidbody rb = spell.GetComponent<Rigidbody>();

        while (spell != null)
        {
            if (parryableMissile != null)
            {
                if (parryableMissile.State == ParryableMissile.ParryState.Deflected)
                {
                    rb.linearVelocity = parryableMissile.DeflectDirection * speed * parryableMissile.SpeedMultiplier;
                }
                else if (parryableMissile.State == ParryableMissile.ParryState.ReturnToCaster)
                {
                    if (parryableMissile.OriginalCaster != null)
                    {
                        rb.linearVelocity = spell.transform.forward * speed * parryableMissile.SpeedMultiplier;

                        standardPrediction = parryableMissile.OriginalCaster.position;
                        deviatedPrediction = standardPrediction;
                        RotateRocket(spell);
                    }
                    else
                    {
                        rb.linearVelocity = spell.transform.forward * speed;
                    }
                }
                else
                {
                    rb.linearVelocity = spell.transform.forward * speed;

                    if (!missed)
                    {
                        float leadTimePercentage = 0f;

                        if (target != null)
                        {
                            leadTimePercentage = Mathf.InverseLerp(
                                minDistancePredict,
                                maxDistancePredict,
                                Vector3.Distance(spell.transform.position, target.transform.position));
                        }

                        PredictMovement(leadTimePercentage, target);
                        AddDeviation(leadTimePercentage, spell);
                        RotateRocket(spell);

                        Vector3 spellToTarget = Vector3.zero;
                        float angle = 0f;

                        if (target != null)
                        {
                            spellToTarget = spell.transform.position - target.transform.position;
                            angle = 180 - Vector3.Angle(spell.transform.forward, spellToTarget);
                        }

                        if (angle > maximalRotation)
                        {
                            missed = true;
                        }
                    }
                }
            }
            else
            {
                rb.linearVelocity = spell.transform.forward * speed;
            }

            Collider hit = FindValidCollision(spell, parryableMissile);
            if (hit != null)
            {
                Destroy(spell);
                OnCollision(hit.gameObject);
                yield break;
            }

            yield return new WaitForFixedUpdate();
        }
    }

    IEnumerator MoveSpell(GameObject spell, ParryableMissile parryableMissile)
    {
        Rigidbody rb = spell.GetComponent<Rigidbody>();

        while (spell != null)
        {
            if (parryableMissile != null && parryableMissile.State == ParryableMissile.ParryState.Deflected)
            {
                rb.linearVelocity = parryableMissile.DeflectDirection * speed * parryableMissile.SpeedMultiplier;
            }
            else if (parryableMissile != null && parryableMissile.State == ParryableMissile.ParryState.ReturnToCaster)
            {
                if (parryableMissile.OriginalCaster != null)
                {
                    rb.linearVelocity = spell.transform.forward * speed * parryableMissile.SpeedMultiplier;

                    standardPrediction = parryableMissile.OriginalCaster.position;
                    deviatedPrediction = standardPrediction;
                    RotateRocket(spell);
                }
                else
                {
                    rb.linearVelocity = spell.transform.forward * speed;
                }
            }
            else
            {
                rb.linearVelocity = spell.transform.forward * speed;
            }

            Collider hit = FindValidCollision(spell, parryableMissile);
            if (hit != null)
            {
                Destroy(spell);
                OnCollision(hit.gameObject);
                yield break;
            }

            yield return new WaitForFixedUpdate();
        }
    }

    private Collider FindValidCollision(GameObject spell, ParryableMissile parryableMissile)
    {
        Collider[] hitColliders = Physics.OverlapSphere(
            spell.transform.position,
            spellColliderSize,
            collisionLayerMask);

        foreach (Collider collider in hitColliders)
        {
            if (collider == null)
                continue;

            if (collider.transform == spell.transform || collider.transform.IsChildOf(spell.transform))
                continue;

            Parry parry = collider.GetComponentInParent<Parry>();
            if (parry != null && parryableMissile != null)
            {
                bool parried = parry.TryParry(parryableMissile, spell.transform.position);
                if (parried)
                {
                    return null;
                }

                continue;
            }

            return collider;
        }

        return null;
    }

    private void PredictMovement(float leadTimePercentage, GameObject target)
    {
        float predictionTime = Mathf.Lerp(0, maxTimePrediction, leadTimePercentage);

        if (target != null)
        {
            Rigidbody targetRb = target.GetComponent<Rigidbody>();
            if (targetRb != null)
            {
                standardPrediction = targetRb.position + targetRb.linearVelocity * predictionTime;
            }
            else
            {
                standardPrediction = target.transform.position;
            }
        }
    }

    private void AddDeviation(float leadTimePercentage, GameObject spell)
    {
        Vector3 deviation = new Vector3(Mathf.Cos(Time.time * deviationSpeed), 0, 0);
        Vector3 predictionOffset = spell.transform.TransformDirection(deviation) * deviationAmount * leadTimePercentage;
        deviatedPrediction = standardPrediction + predictionOffset;
    }

    private void RotateRocket(GameObject spell)
    {
        Vector3 heading = deviatedPrediction - spell.transform.position;

        if (heading.sqrMagnitude <= 0.0001f)
            return;

        Quaternion rotation = Quaternion.LookRotation(heading);
        spell.GetComponent<Rigidbody>().MoveRotation(
            Quaternion.RotateTowards(spell.transform.rotation, rotation, rotateSpeed * Time.deltaTime));
    }

    private void DestroySpell(GameObject spell, Coroutine coroutine, float timeToDestroy)
    {
        StartCoroutine(DestroySpellCoroutine(spell, coroutine, timeToDestroy));
    }

    IEnumerator DestroySpellCoroutine(GameObject spell, Coroutine coroutine, float timeToDestroy)
    {
        yield return new WaitForSeconds(timeToDestroy);

        if (spell != null)
        {
            Destroy(spell);
        }

        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }
    }

    protected abstract void OnCollision(GameObject hit);

    public void DrawDebugSpellVisual(GameObject spell)
    {
        GameObject spellSphere = Instantiate(this.debugSpell, spell.transform.position, spell.transform.rotation);
        spellSphere.transform.parent = spell.transform;
        spellSphere.transform.localScale = new Vector3(debugSpellScale, debugSpellScale, debugSpellScale);
        Destroy(spellSphere, debugTimeToDestroy);
    }
}