using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VelocityInteractable : UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable
{
    private ControllerVelocity controllerVelocity = null;

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        controllerVelocity = args.interactorObject.transform.GetComponentInParent<ControllerVelocity>();
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        controllerVelocity = null;
    }

    public float getVelocityValue()
    {
        if (controllerVelocity != null)
        {
            return controllerVelocity.Velocity.magnitude;
        }
        else
        {
            return 0f;
        }
    }

    public Vector3 GetVelocityVector()
    {
        if (controllerVelocity != null)
        {
            return controllerVelocity.Velocity;
        }

        return Vector3.zero;
    }

    public bool HasActiveController()
    {
        return controllerVelocity != null;
    }
}