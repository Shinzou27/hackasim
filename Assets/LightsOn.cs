using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class LightsOn : MonoBehaviour
{
    [SerializeField] private Transform wireLeft;
    [SerializeField] private Transform wireRight;
    [SerializeField] private float distanceThreshold;
    [SerializeField] private Light lightBulb;
    [SerializeField] private HingeJoint wireLeftLastJoint;
    [SerializeField] private HingeJoint wireRightLastJoint;
    [SerializeField] private float timeToLink;
    [SerializeField] private List<GameObject> wireParts;
    [SerializeField] private XRGrabInteractable leftInteractable;
    [SerializeField] private XRGrabInteractable rightInteractable;
    [SerializeField] private Transform rightLastMeshTransform;
    [SerializeField] private ParticleSystem particleSystem;
    private float elapsed;
    private bool particleShot;
    private bool linked = false;
    void Update()
    {
        if (!linked)
        {
            if (Vector3.Distance(wireLeft.position, wireRight.position) < distanceThreshold)
            {
                if (!particleShot)
                {
                    
                }
                lightBulb.intensity = 1;
                elapsed += Time.deltaTime;
                particleShot = true;
            }
            else
            {
                particleShot = false;
                lightBulb.intensity = 0;
                elapsed = 0f;
            }
            if (elapsed >= timeToLink)
            {
                linked = true;
                lightBulb.intensity = 3;
                // wireLeftLastJoint.connectedBody = wireRightLastJoint.gameObject.GetComponent<Rigidbody>();
                // wireRightLastJoint.connectedBody = wireLeftLastJoint.gameObject.GetComponent<Rigidbody>();
                Destroy(leftInteractable);
                Destroy(rightInteractable);
                foreach (GameObject left in wireParts)
                {
                    Rigidbody componentRB = left.GetComponent<Rigidbody>();
                    HingeJoint componentHJ = left.GetComponent<HingeJoint>();
                    Collider leftCollider = left.GetComponent<Collider>();
                    Destroy(componentHJ);
                    Destroy(componentRB);
                    Destroy(leftCollider);
                }
            }
        }
        if (linked)
        {
            rightLastMeshTransform.transform.position = wireLeft.transform.position;
        }
    }
}
