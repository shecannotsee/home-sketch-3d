using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonHomeController : MonoBehaviour
{
    public Camera playerCamera;
    public float walkSpeed = 2.4f;
    public float lookSensitivity = 1.8f;
    public float gravity = -9.81f;
    public float interactDistance = 2.0f;
    public bool showHelp = true;

    private CharacterController controller;
    private float pitch;
    private float verticalVelocity;
    private bool menuOpen;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        HandleSystemKeys();

        if (menuOpen)
        {
            return;
        }

        Look();
        Move();
        Interact();
    }

    private void HandleSystemKeys()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetMenuOpen(!menuOpen);
        }

        if (Input.GetKeyDown(KeyCode.F11))
        {
            Screen.fullScreen = !Screen.fullScreen;
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            QuitApplication();
        }

        if (Input.GetMouseButtonDown(0))
        {
            SetMenuOpen(false);
        }
    }

    private void Look()
    {
        if (playerCamera == null || Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        pitch = Mathf.Clamp(pitch - mouseY, -78f, 78f);
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        if (move.sqrMagnitude > 1f)
        {
            move.Normalize();
        }

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -1f;
        }
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * walkSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    private void Interact()
    {
        if (!Input.GetKeyDown(KeyCode.F) || playerCamera == null)
        {
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            DoorInteractable door = hit.collider.GetComponentInParent<DoorInteractable>();
            if (door != null)
            {
                door.Toggle();
            }
        }
    }

    private void SetMenuOpen(bool open)
    {
        menuOpen = open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }

    private void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnGUI()
    {
        if (showHelp && !menuOpen)
        {
            GUI.Box(new Rect(12, 12, 370, 86), "WASD move | Mouse look | F open door\nEsc menu/unlock mouse | F11 fullscreen | Q quit");
        }

        if (!menuOpen)
        {
            return;
        }

        const int width = 360;
        const int height = 230;
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.Box(panel, "Home Simulator");

        GUILayout.BeginArea(new Rect(panel.x + 24, panel.y + 42, panel.width - 48, panel.height - 58));
        GUILayout.Label("WASD: move");
        GUILayout.Label("Mouse: look around");
        GUILayout.Label("F: open / close door");
        GUILayout.Label("F11: toggle fullscreen");
        GUILayout.Label("Q: quit application");
        GUILayout.Space(12);

        if (GUILayout.Button("Resume"))
        {
            SetMenuOpen(false);
        }

        if (GUILayout.Button(Screen.fullScreen ? "Exit Fullscreen" : "Enter Fullscreen"))
        {
            Screen.fullScreen = !Screen.fullScreen;
        }

        if (GUILayout.Button("Quit"))
        {
            QuitApplication();
        }
        GUILayout.EndArea();
    }
}
