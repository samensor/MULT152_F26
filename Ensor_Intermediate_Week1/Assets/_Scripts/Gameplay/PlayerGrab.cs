using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerGrab : MonoBehaviour
{
    public InputActionReference grabAction;
    public Transform heldPoint;

    [HideInInspector]
    public string carriedItemName = "Nothing";
    public float carriedWeight;

    private GameObject heldObject;

    public GameObject HeldObject
    {
        get { return heldObject; }
    }

    void Update()
    {
        if (grabAction != null && grabAction.action.triggered)
        {
            if (heldObject == null)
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
                heldObject = col.gameObject;

                carriedItemName = grabObject.itemName;
                carriedWeight = grabObject.weight;

                heldObject.transform.SetParent(heldPoint);
                heldObject.transform.localPosition = Vector3.zero;

                Rigidbody rb = heldObject.GetComponent<Rigidbody>();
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
        ReleaseHeldObject();
    }

    
    public void ReleaseHeldObject()
    {
        if (heldObject == null) return;

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        heldObject.transform.SetParent(null);

        if (rb != null)
        {
            rb.isKinematic = false;
        }

        heldObject = null;
        carriedItemName = "Nothing";
        carriedWeight = 0f;
    }
}
