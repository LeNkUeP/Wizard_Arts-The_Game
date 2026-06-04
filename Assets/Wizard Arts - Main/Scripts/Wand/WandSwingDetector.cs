using System;
using UnityEngine;

public class WandSwingDetector
{
    public event Action OnSwingDetected;

    private readonly float startThreshold;
    private readonly float peakThreshold;
    private readonly float releaseDrop;
    private readonly float resetThreshold;
    private readonly float smoothing;

    private bool swingArmed = true;
    private bool trackingSwing;

    private float currentPeak;
    private float smoothedVelocity;

    public WandSwingDetector(float startThreshold, float peakThreshold, float releaseDrop,
        float resetThreshold, float smoothing)
    {
        this.startThreshold = startThreshold;
        this.peakThreshold = peakThreshold;
        this.releaseDrop = releaseDrop;
        this.resetThreshold = resetThreshold;
        this.smoothing = smoothing;
    }

    public void Update(float rawVelocity)
    {
        smoothedVelocity = Mathf.Lerp(
            smoothedVelocity,
            rawVelocity,
            1f - smoothing);

        Handle(smoothedVelocity);
    }

    public void Reset()
    {
        swingArmed = true;
        trackingSwing = false;
        currentPeak = 0f;
        smoothedVelocity = 0f;
    }

    private void Handle(float velocity)
    {
        if (!trackingSwing)
        {
            if (swingArmed && velocity >= startThreshold)
            {
                trackingSwing = true;
                currentPeak = velocity;
            }
        }
        else
        {
            if (velocity > currentPeak)
            {
                currentPeak = velocity;
            }

            bool peakStrongEnough =
                currentPeak >= peakThreshold;

            bool droppedEnough =
                velocity <= currentPeak - releaseDrop;

            if (peakStrongEnough && droppedEnough)
            {
                swingArmed = false;
                trackingSwing = false;
                currentPeak = 0f;

                OnSwingDetected?.Invoke();
                return;
            }

            if (velocity <= resetThreshold)
            {
                trackingSwing = false;
                currentPeak = 0f;
            }
        }

        if (!swingArmed && velocity <= resetThreshold)
        {
            swingArmed = true;
        }
    }
}