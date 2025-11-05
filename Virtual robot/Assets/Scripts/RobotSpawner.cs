using UnityEngine;

public class RobotSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject robotPrefab; // Drag your robot prefab here
    public Transform spawnPoint; // Where to spawn the robot
    public float spawnHeight = 0f; // Height above spawn point

    [Header("VR UI Button")]
    public UnityEngine.UI.Button spawnButton; // Reference to your UI button

    void Start()
    {
        // Make sure we have a button reference
        if (spawnButton != null)
        {
            // Add listener for button click
            spawnButton.onClick.AddListener(SpawnRobot);
            Debug.Log("Spawn button listener added");
        }
        else
        {
            Debug.LogError("Spawn button not assigned!");
        }
    }

    public void SpawnRobot()
    {
        if (robotPrefab != null)
        {
            Vector3 spawnPosition = GetSpawnPosition();
            Instantiate(robotPrefab, spawnPosition, Quaternion.identity);
            Debug.Log("Robot spawned at: " + spawnPosition);
        }
        else
        {
            Debug.LogError("Robot prefab not assigned!");
        }
    }

    Vector3 GetSpawnPosition()
    {
        if (spawnPoint != null)
        {
            return spawnPoint.position + Vector3.up * spawnHeight;
        }
        else
        {
            // Fallback: spawn in front of camera
            Camera mainCamera = Camera.main;
            if (mainCamera != null)
            {
                return mainCamera.transform.position + mainCamera.transform.forward * 2f + Vector3.up * spawnHeight;
            }
            else
            {
                return Vector3.zero + Vector3.up * spawnHeight;
            }
        }
    }

    // Optional: Spawn at specific position
    public void SpawnRobotAtPosition(Vector3 position)
    {
        if (robotPrefab != null)
        {
            Instantiate(robotPrefab, position, Quaternion.identity);
        }
    }

    // Clean up
    void OnDestroy()
    {
        if (spawnButton != null)
        {
            spawnButton.onClick.RemoveListener(SpawnRobot);
        }
    }
}
