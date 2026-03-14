using UnityEngine;

public class CameraPathMover : MonoBehaviour
{
    [Header("Camera Path Points (Waypoints)")]
    public Transform[] waypoints;

    [Header("Settings")]
    public float moveSpeed = 2f;
    public float rotationSpeed = 5f;
    public float returnSpeedMultiplier = 2f;
    public bool loop = false;

    [Header("UI References")]
    public GameObject mainMenu;  // Drag your Canvas here

    private CanvasGroup menuCanvasGroup;  // 🟢 new
    private int currentIndex = 0;
    private bool isMoving = false;
    private bool isReturning = false;
    private bool isAtMenu = true;

    public bool hasPlayedOnce { get; private set; } = false;


    void Start()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogError("No waypoints assigned to CameraPathMover.");
            return;
        }

        // Start camera at first waypoint
        transform.position = waypoints[0].position;
        transform.rotation = waypoints[0].rotation;

        // 🟢 Get CanvasGroup
        if (mainMenu != null)
            menuCanvasGroup = mainMenu.GetComponent<CanvasGroup>();

        // Show menu and make it interactable
        Time.timeScale = 0f;
        SetMenuActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isAtMenu)
        {
            StartReturnToMenu();
        }

        if (!isMoving || waypoints.Length == 0)
            return;

        Transform target = waypoints[currentIndex];
        float speed = isReturning ? moveSpeed * returnSpeedMultiplier : moveSpeed;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.unscaledDeltaTime
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            target.rotation,
            rotationSpeed * Time.unscaledDeltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            if (isReturning)
            {
                ArriveAtMenu();
            }
            else
            {
                currentIndex++;
                if (currentIndex >= waypoints.Length)
                {
                    if (loop) currentIndex = 0;
                    else isMoving = false;
                }
            }
        }
    }

    public void StartMoving()
{
    if (waypoints.Length < 2)
    {
        Debug.LogWarning("Not enough waypoints for camera movement.");
        return;
    }

    isMoving = true;
    isReturning = false;
    isAtMenu = false;
    currentIndex = 1;
    Time.timeScale = 1f;

    hasPlayedOnce = true; // 🟢 mark that player has played at least once

    SetMenuActive(false);
}


    private void StartReturnToMenu()
    {
        isMoving = true;
        isReturning = true;
        currentIndex = 0;
        Time.timeScale = 0f;

        // 🟢 Make sure UI is visible and clickable again
        SetMenuActive(true);
    }

    private void ArriveAtMenu()
    {
        isMoving = false;
        isReturning = false;
        isAtMenu = true;

        transform.position = waypoints[0].position;
        transform.rotation = waypoints[0].rotation;

        SetMenuActive(true);
    }

    // 🟢 Helper method for controlling CanvasGroup state
    private void SetMenuActive(bool active)
    {
        if (menuCanvasGroup == null) return;

        menuCanvasGroup.alpha = 1f; // stays visible
        menuCanvasGroup.interactable = active;
        menuCanvasGroup.blocksRaycasts = active;
    }
}
