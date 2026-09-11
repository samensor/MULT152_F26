using UnityEngine;

public class Pickup : MonoBehaviour
{
    // PLACE IT RIGHT HERE (Replacing Start and Update completely):
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            UnityEngine.Debug.Log("You collected a Sphere!");
            Destroy(gameObject);
        }
    }
}
