using UnityEngine;
using TMPro;

public class CarryUI : MonoBehaviour
{
    public PlayerGrab playerGrab;

    public TextMeshProUGUI carryInfoText;

    void Update()
    {
        carryInfoText.text = "Carrying: " + playerGrab.carriedItemName + "\nweight: " + playerGrab.carriedWeight;
    }
}
