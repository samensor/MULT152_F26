using UnityEngine;

public class GrabObject : MonoBehaviour
{
    [Header("Weight Settings")]
    public float objectWeight = 15f; 

    [HideInInspector]
    public bool playerInRange = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Near crate! Press grab key.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
