using UnityEngine;
using System.IO;
using UnityEngine.InputSystem;

public class SaveSystem : MonoBehaviour
{
    public Health playerHealth;
    public Transform playerTransform;

    string savePath;
    bool savePressed;
    bool loadPressed;

    void Awake()
    {
        savePath = Application.persistentDataPath + "/save.json";
    }

    void Start()
    {
        LoadGame();
    }

    public void OnSave(InputAction.CallbackContext context)
    {
        if (context.performed)
            savePressed = true;
    }

    public void OnLoad(InputAction.CallbackContext context)
    {
        if (context.performed)
            loadPressed = true;
    }

    void Update()
    {
        if (savePressed)
        {
            SaveGame();
            savePressed = false;
        }

        if (loadPressed)
        {
            LoadGame();
            loadPressed = false;
        }
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();
        data.playerHealth = playerHealth.currentHealth;
        data.playerPosX = playerTransform.position.x;
        data.playerPosY = playerTransform.position.y;
        data.playerPosZ = playerTransform.position.z;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
        Debug.Log("Game saved to " + savePath);
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No save file found.");
            return;
        }

        string json = File.ReadAllText(savePath);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        playerHealth.currentHealth = data.playerHealth;
        playerTransform.position = new Vector3(
            data.playerPosX,
            data.playerPosY,
            data.playerPosZ
        );

        Debug.Log("Game loaded.");
    }

    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("Save deleted.");
        }
    }
}
