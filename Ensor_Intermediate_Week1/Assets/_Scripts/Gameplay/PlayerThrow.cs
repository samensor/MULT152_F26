using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerThrow : MonoBehaviour
{
    [Header("Input Action References")]
    public InputActionReference throwAction;

    [Header("Attack Settings")]
    public float throwforce = 20f;

    private PlayerGrab playerGrab;

    void Start()
    {
        playerGrab = GetComponent<PlayerGrab>();
    }

    void Update()
    {
        if (throwAction.action.triggered)
        {
            ThrowObject();
        }
    }

    void ThrowObject()
    {
        /*if (PlayerGrab.HeldObject == null) return;

         GrabObject item = PlayerGrab.HeldObject.GetComponent<GrabObject>();

         if (item.canBeThrown) return;

         Rigidbody rb = PlayerGrab.HeldObject.GetComponent<Rigidbody>();

         playerGrab.ReleaseHeldObject();

         if (rb = null) return;

         rb.isKinematic = false;

         Vector3 throwDirection;

         throwDirection = transform.forward;

         rb.AddForce(throwDirection * throwforce, ForceMode.Impulse);*/

        if (playerGrab.HeldObject == null)
        {
            UnityEngine.Debug.Log("No Object Held!");
            return;
        }

        GrabObject item = playerGrab.HeldObject.GetComponent<GrabObject>();

        if (item.canBeThrown)
        {
            UnityEngine.Debug.Log("Help Object is missing Rigidbody!");
            return;

        }

        Rigidbody rb = playerGrab.HeldObject.GetComponent<Rigidbody>();

        playerGrab.ReleaseHeldObject();

        rb.isKinematic = false;
        rb.AddForce(transform.forward * throwforce, ForceMode.Impulse);

    }
}