using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerTargeting : MonoBehaviour
{
    public InputActionReference cycleTargetAction;

    private List<EnemyHealth> enemies = new List<EnemyHealth>();

    private int currentIndex = 0;

    public EnemyHealth currentTarget
    {
        get
        {
            if (currentIndex < 0 || currentIndex >= enemies.Count)
            {
                return null;
            }

            return enemies[currentIndex];
        }
    }

    void Start()
    {
        RefreshTarget();
    }

    void Update()
    {
        if (cycleTargetAction.action.triggered)
        {
            CycleTarget();
        }
    }

    public void RefreshTarget()
    {
        enemies.Clear();

        EnemyHealth[] FoundEnemies = FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include);

        enemies.AddRange(FoundEnemies);
    }

    public void CycleTarget()
    {
        if (enemies.Count == 0)
        {
            return;
        }
        UnityEngine.Debug.Log("Target Selected: " + currentTarget.name);
    }
}
