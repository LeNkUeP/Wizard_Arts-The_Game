using System.Collections;
using UnityEngine;

public class WingardiumLeviosa : TargetSpell
{
    private bool active;
    private GameObject invisibleOrb;

    protected override void OnTargetCompleted(GameObject target, Vector3 point)
    {
        this.sound.Play();
        if (target != null)
        {
            invisibleOrb = Instantiate(this.visual, target.transform.position, target.transform.rotation);
            invisibleOrb.AddComponent<Rigidbody>();
            invisibleOrb.GetComponent<Rigidbody>().useGravity = false;
            invisibleOrb.transform.parent = spawn.transform;

            target.GetComponent<Rigidbody>().useGravity = false;
            StartCoroutine(TargetFollowInvisibleOrb(target));
        }
    }

    IEnumerator TargetFollowInvisibleOrb(GameObject target)
    {
        active = true;
        while (active)
        {
            //target.transform.position = Vector3.MoveTowards(target.transform.position, invisibleOrb.transform.position,5);
            //target.GetComponent<Rigidbody>().MovePosition(invisibleOrb.transform.position);
            //clone.MoveRotation(targetTransform.rotation);

            if (Vector3.Distance(invisibleOrb.transform.position, target.transform.position) > 0.01f)
            {
                target.transform.LookAt(invisibleOrb.transform);
                target.GetComponent<Rigidbody>().linearVelocity = target.transform.forward * Vector3.Distance(invisibleOrb.transform.position, target.transform.position)*3f;
            }
            else
            {
                target.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
            }

            ////Find direction
            //Vector3 dir = (invisibleOrb.transform.position - target.transform.position).normalized;
            ////Check if we need to follow object then do so 
            //if (Vector3.Distance(invisibleOrb.transform.position, target.transform.position) > 0.1)
            //{
            //    target.GetComponent<Rigidbody>().MovePosition(target.transform.position + dir * 3 * Time.fixedDeltaTime);
            //}

            yield return new WaitForFixedUpdate();
        }
        target.GetComponent<Rigidbody>().useGravity = true;
        Destroy(invisibleOrb);
    }

    public override void DeCast()
    {
        active = false;
    }
}
