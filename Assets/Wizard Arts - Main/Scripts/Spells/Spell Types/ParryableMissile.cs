using UnityEngine;

public class ParryableMissile : MonoBehaviour
{
    public enum ParryState
    {
        None,
        Deflected,
        ReturnToCaster
    }

    public ParryState State { get; private set; } = ParryState.None;

    public Transform OriginalCaster { get; private set; }
    public Vector3 DeflectDirection { get; private set; }
    public float SpeedMultiplier { get; private set; } = 1f;

    private float parryIgnoreUntil = 0f;

    public void Initialize(Transform originalCaster)
    {
        OriginalCaster = originalCaster;
    }

    public bool CanBeParried()
    {
        return Time.time >= parryIgnoreUntil;
    }

    public void Deflect(Vector3 direction, float speedMultiplier, float ignoreTime)
    {
        State = ParryState.Deflected;
        DeflectDirection = direction.normalized;
        SpeedMultiplier = speedMultiplier;
        parryIgnoreUntil = Time.time + ignoreTime;
    }

    public void ReturnToCaster(float speedMultiplier, float ignoreTime)
    {
        State = ParryState.ReturnToCaster;
        SpeedMultiplier = speedMultiplier;
        parryIgnoreUntil = Time.time + ignoreTime;
    }
}