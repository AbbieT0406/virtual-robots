using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class MenuController : MonoBehaviour
{
    [Header("Menu References")]
    public GameObject menuCanvas;
    public Transform playerHead; // Reference to XR Origin/Camera

    [Header("Menu Settings")]
    public float spawnDistance = 2f;
    public Vector3 menuOffset = new Vector3(0f, -0.3f, 0f);

    [Header("Input Settings")]
    private InputDevice rightController;
    private bool isMenuOpen = false;
    private bool wasButtonPressed = false; // ADD THIS LINE - input debouncing

    void Start()
    {
        // Ensure menu starts closed
        if (menuCanvas != null)
            menuCanvas.SetActive(false);

        // Auto-find player head if not set
        if (playerHead == null)
        {
            GameObject xrOrigin = GameObject.Find("XR Origin");
            if (xrOrigin != null)
                playerHead = xrOrigin.transform.Find("Camera Offset/Main Camera");
        }

        // Initialize controller
        InitializeRightController();
    }

    void InitializeRightController()
    {
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller, devices);

        if (devices.Count > 0)
        {
            rightController = devices[0];
        }
        else
        {
            Debug.LogWarning("Right controller not found. Will retry...");
        }
    }

    void Update()
    {
        // Ensure we have a controller reference (ADD THIS)
        if (!rightController.isValid)
        {
            InitializeRightController();
            return; // Skip input check if no controller
        }

        CheckForMenuInput();
        UpdateMenuPosition();
    }

    void CheckForMenuInput()
    {
        // Check for A button press on right controller
        if (rightController != null && rightController.isValid)
        {
            bool aButtonPressed = false;

            // Try to get button input
            if (rightController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out aButtonPressed))
            {
                // Only trigger on button down, not while held (ADD THIS LOGIC)
                if (aButtonPressed && !wasButtonPressed)
                {
                    ToggleMenu();
                }
                wasButtonPressed = aButtonPressed; // UPDATE DEBOUNCE STATE
            }
        }
    }

    void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;

        if (menuCanvas != null)
        {
            menuCanvas.SetActive(isMenuOpen);

            if (isMenuOpen)
            {
                PositionMenuInFrontOfPlayer();
            }
        }

        Debug.Log($"Menu toggled: {(isMenuOpen ? "OPEN" : "CLOSED")}"); // ADD FOR DEBUGGING
    }

    void PositionMenuInFrontOfPlayer()
    {
        if (playerHead != null)
        {
            // Position menu in front of player
            Vector3 spawnPosition = playerHead.position +
                                   playerHead.forward * spawnDistance;

            // Make menu face player with slight downward tilt
            menuCanvas.transform.position = spawnPosition + menuOffset;
            menuCanvas.transform.LookAt(playerHead);
            menuCanvas.transform.Rotate(0, 180, 0); // Flip to face player correctly
        }
    }

    void UpdateMenuPosition()
    {
        // Optional: Make menu follow player when open
        if (isMenuOpen && playerHead != null)
        {
            Vector3 directionToMenu = menuCanvas.transform.position - playerHead.position;
            directionToMenu.y = 0; // Keep horizontal only

            menuCanvas.transform.position = playerHead.position + directionToMenu.normalized * spawnDistance + menuOffset;
            menuCanvas.transform.LookAt(playerHead);
            menuCanvas.transform.Rotate(0, 180, 0);
        }
    }

    // Public methods to control menu from other scripts
    public void OpenMenu()
    {
        if (!isMenuOpen)
            ToggleMenu();
    }

    public void CloseMenu()
    {
        if (isMenuOpen)
            ToggleMenu();
    }

    public bool IsMenuOpen()
    {
        return isMenuOpen;
    }
}

//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.XR;

//public class MenuController : MonoBehaviour
//{
//    [Header("Menu References")]
//    public GameObject menuCanvas;
//    public Transform playerHead; // Reference to XR Origin/Camera

//    [Header("Menu Settings")]
//    public float spawnDistance = 2f;
//    public Vector3 menuOffset = new Vector3(0f, -0.3f, 0f);

//    [Header("Input Settings")]
//    private InputDevice rightController;
//    private bool isMenuOpen = false;

//    void Start()
//    {
//        // Ensure menu starts closed
//        if (menuCanvas != null)
//            menuCanvas.SetActive(false);

//        // Auto-find player head if not set
//        if (playerHead == null)
//        {
//            GameObject xrOrigin = GameObject.Find("XR Origin");
//            if (xrOrigin != null)
//                playerHead = xrOrigin.transform.Find("Camera Offset/Main Camera");
//        }

//        // Initialize controller
//        InitializeRightController();
//    }

//    void InitializeRightController()
//    {
//        List<InputDevice> devices = new List<InputDevice>();
//        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller, devices);

//        if (devices.Count > 0)
//        {
//            rightController = devices[0];
//        }
//        else
//        {
//            Debug.LogWarning("Right controller not found. Will retry...");
//            // You might want to retry this periodically if controller isn't found immediately
//        }
//    }


//    void Update()
//    {
//        CheckForMenuInput();
//        UpdateMenuPosition();
//    }

//    void CheckForMenuInput()
//    {
//        // Check for A button press on right controller
//        if (rightController != null)
//        {
//            bool aButtonPressed = false;

//            // Try to get button input
//            if (rightController.TryGetFeatureValue(UnityEngine.XR.CommonUsages.primaryButton, out aButtonPressed))
//            {
//                if (aButtonPressed)
//                {
//                    ToggleMenu();
//                }
//            }
//        }
//    }

//    void ToggleMenu()
//    {
//        isMenuOpen = !isMenuOpen;

//        if (menuCanvas != null)
//        {
//            menuCanvas.SetActive(isMenuOpen);

//            if (isMenuOpen)
//            {
//                PositionMenuInFrontOfPlayer();
//            }
//        }
//    }

//    void PositionMenuInFrontOfPlayer()
//    {
//        if (playerHead != null)
//        {
//            // Position menu in front of player
//            Vector3 spawnPosition = playerHead.position +
//                                   playerHead.forward * spawnDistance;

//            // Make menu face player with slight downward tilt
//            menuCanvas.transform.position = spawnPosition + menuOffset;
//            menuCanvas.transform.LookAt(playerHead);
//            menuCanvas.transform.Rotate(0, 180, 0); // Flip to face player correctly
//        }
//    }

//    void UpdateMenuPosition()
//    {
//        // Optional: Make menu follow player when open
//        if (isMenuOpen && playerHead != null)
//        {
//            Vector3 directionToMenu = menuCanvas.transform.position - playerHead.position;
//            directionToMenu.y = 0; // Keep horizontal only

//            menuCanvas.transform.position = playerHead.position + directionToMenu.normalized * spawnDistance + menuOffset;
//            menuCanvas.transform.LookAt(playerHead);
//            menuCanvas.transform.Rotate(0, 180, 0);
//        }
//    }

//    // Public methods to control menu from other scripts
//    public void OpenMenu()
//    {
//        if (!isMenuOpen)
//            ToggleMenu();
//    }

//    public void CloseMenu()
//    {
//        if (isMenuOpen)
//            ToggleMenu();
//    }

//    public bool IsMenuOpen()
//    {
//        return isMenuOpen;
//    }
//}
