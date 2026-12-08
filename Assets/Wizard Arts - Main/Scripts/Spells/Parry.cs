using System.Collections.Generic;
using UnityEngine;

public class Parry : MonoBehaviour
{
    public enum ParryMode
    {
        SwingDirection,
        ReturnToCaster
    }

    [Header("REFERENCES")]
    [SerializeField] private Transform wandTip;

    [Header("PARRY MODE")]
    [SerializeField] private ParryMode parryMode = ParryMode.SwingDirection;

    [Header("SWING REQUIREMENTS")]
    [SerializeField] private float minimumSwingSpeed = 2.5f;
    [SerializeField] private float parryWindowDuration = 0.18f;
    [SerializeField] private float parryCooldown = 0.08f;
    [SerializeField] private float directionSampleTime = 0.12f;
    [SerializeField] private float minimumAverageSwingStrength = 2.0f;

    [Header("PROJECTILE RESPONSE")]
    [SerializeField] private float parrySpeedMultiplier = 1.25f;
    [SerializeField] private float projectileIgnoreParryTime = 0.12f;

    [Header("AIM ASSIST")]
    [SerializeField] private bool useDirectionalAssist = true;
    [SerializeField, Range(0f, 1f)] private float directionalAssist = 0.35f;

    private VelocityInteractable velocityInteractable;

    private float parryWindowUntil = -1f;
    private float parryCooldownUntil = -1f;

    private readonly Queue<VelocitySample> samples = new();

    private struct VelocitySample
    {
        public Vector3 velocity;
        public float time;
    }

    private void Awake()
    {
        velocityInteractable = GetComponentInParent<VelocityInteractable>();

        if (wandTip == null)
        {
            wandTip = transform;
        }
    }

    private void Update()
    {
        if (velocityInteractable == null || !velocityInteractable.HasActiveController())
            return;

        Vector3 currentVelocity = velocityInteractable.GetVelocityVector();
        float now = Time.time;

        samples.Enqueue(new VelocitySample
        {
            velocity = currentVelocity,
            time = now
        });

        while (samples.Count > 0 && now - samples.Peek().time > directionSampleTime)
        {
            samples.Dequeue();
        }

        if (currentVelocity.magnitude >= minimumSwingSpeed)
        {
            parryWindowUntil = now + parryWindowDuration;
        }
    }

    public bool TryParry(ParryableMissile missile, Vector3 missilePosition)
    {
        if (missile == null || !missile.CanBeParried())
            return false;

        if (Time.time > parryWindowUntil)
            return false;

        if (Time.time < parryCooldownUntil)
            return false;

        Vector3 swingDirection = GetSmoothedSwingDirection();
        if (swingDirection.sqrMagnitude <= 0.0001f)
            return false;

        if (GetAverageSwingStrength() < minimumAverageSwingStrength)
            return false;

        if (useDirectionalAssist && wandTip != null)
        {
            Vector3 fromWandToMissile = (missilePosition - wandTip.position).normalized;
            swingDirection = Vector3.Slerp(swingDirection, fromWandToMissile, directionalAssist).normalized;
        }

        switch (parryMode)
        {
            case ParryMode.SwingDirection:
                missile.Deflect(swingDirection, parrySpeedMultiplier, projectileIgnoreParryTime);
                Debug.Log("DEFLECTED -> Swing direction");
                break;

            case ParryMode.ReturnToCaster:
                if (missile.OriginalCaster == null)
                    return false;

                Debug.Log("DEFLECTED -> Return to caster");
                missile.ReturnToCaster(parrySpeedMultiplier, projectileIgnoreParryTime);
                break;
        }

        parryCooldownUntil = Time.time + parryCooldown;
        return true;
    }

    private Vector3 GetSmoothedSwingDirection()
    {
        if (samples.Count == 0)
            return Vector3.zero;

        Vector3 sum = Vector3.zero;

        foreach (VelocitySample sample in samples)
        {
            sum += sample.velocity;
        }

        if (sum.sqrMagnitude <= 0.0001f)
            return Vector3.zero;

        return sum.normalized;
    }

    private float GetAverageSwingStrength()
    {
        if (samples.Count == 0)
            return 0f;

        float sum = 0f;

        foreach (VelocitySample sample in samples)
        {
            sum += sample.velocity.magnitude;
        }

        return sum / samples.Count;
    }
}