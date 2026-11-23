using Unity.Mathematics;
using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraControl : MonoBehaviour
{
    [Header("Camera Rotation")]
    private InputAction mouseLook;
    private Vector2 lookValue;
    private float rotX, rotY;
    public float MouseSensitivity = 0.3f;
    public Rigidbody PlayerRB;
    public Camera Camera;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //assign input
        mouseLook = InputSystem.actions.FindAction("View");

        //sets cursor to be locked in center and invisible
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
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
        Camera.transform.localRotation = Quaternion.Euler(rotX, 0f, 0f);
    }
}
