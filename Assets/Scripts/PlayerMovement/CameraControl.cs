using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CameraControl : MonoBehaviour
{
    [Header("Camera Rotation")]
    private InputAction mouseLook;
    private Vector2 lookValue;
    private float rotX, rotY;
    public float MouseSensitivity = 0.3f;
    public Rigidbody PlayerRB;
    public Transform Camera;

    [Header("Camera Controls")]
    private InputAction pauseInput;

    [Header("UI")]
    public InputActionAsset inputActions;
    public bool isPaused = false;
    public RectTransform panel;
    public Vector3 defaultPos;
    public Vector3 pausePos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //assign input
        mouseLook = InputSystem.actions.FindAction("View");
        pauseInput = InputSystem.actions.FindAction("Pause");

        pauseInput.started += Pause;

        //sets cursor to be locked in center and invisible
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        isPaused = false;
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        isPaused = false;   
        Time.timeScale = 1;
        inputActions.FindActionMap("Player").Enable();
        Cursor.visible = false;

        pauseInput.started -= Pause;
    }

    // Update is called once per frame
    void Update()
    {
        panel.localPosition = Vector3.Lerp(panel.localPosition, isPaused ? pausePos : defaultPos, 0.1f);

        if(Time.timeScale == 0)
        {
            return; 
        }

        //if cursor is not locked, do not move camera
        if(Cursor.lockState == CursorLockMode.None)
        {
            return;
        }

        //read look value
        lookValue = mouseLook.ReadValue<Vector2>();
        
        //calculate the target rotation (x is up/down, y = left/right)
        rotX += -lookValue.y * MouseSensitivity;
        rotY += lookValue.x * MouseSensitivity;

        //clamp rotation to be just under 90 degrees up and down
        rotX = Mathf.Clamp(rotX, -89.5f, 89.5f);
        rotY %= 360f;

        //apply rotation
        PlayerRB.MoveRotation(Quaternion.Euler(0f, rotY, 0f));
        Camera.localRotation = Quaternion.Euler(rotX, 0f, 0f);
    }

    void Pause(InputAction.CallbackContext ctx)
    {
        if(Cursor.lockState == CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.Locked;
            isPaused = false;   
            Time.timeScale = 1;
            inputActions.FindActionMap("Player").Enable();
            Cursor.visible = false; 
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;   
            isPaused = true;
            Time.timeScale = 0;
            inputActions.FindActionMap("Player").Disable();
            Cursor.visible = true;
        }
    }

    public void Unpause()
    {
        Cursor.lockState = CursorLockMode.Locked;
        isPaused = false;   
        Time.timeScale = 1;
        inputActions.FindActionMap("Player").Enable();
        Cursor.visible = false;
    }
}
