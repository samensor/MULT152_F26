using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrab : MonoBehaviour
{
    public InputActionReference grabAction;

    public Transform holdPoint;

    public float carriedweight = 0f;

    private GameObject holdObject;

    void Update()
    {
        if (grabAction != null && grabAction.action.triggered)
        {
            if (holdObject == null)
            {
                TryGrab();
            }
            else
            {
                DropObject();
            }
        }
    }

    void TryGrab()
    {
        Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, 2f);

        foreach (Collider col in nearbyObjects)
        {
            GrabObject grabObject = col.GetComponent<GrabObject>();

            if (grabObject != null && grabObject.playerInRange)
            {
                holdObject = col.gameObject;

                holdObject.transform.SetParent(holdPoint);
                holdObject.transform.localPosition = Vector3.zero;


                Rigidbody rb = holdObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                }

                return;
            }
        }
    }

    void DropObject()
    {
        Rigidbody rb = holdObject.GetComponent<Rigidbody>();

        holdObject.transform.SetParent(null);


        if (rb != null)
        {
            rb.isKinematic = false;
        }

        holdObject = null;
    }
}