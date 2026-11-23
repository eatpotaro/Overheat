using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("State")]
    private MoveState state;
    private enum MoveState
    {
        Nothing,
        Running,
        Sliding,
        Wallrun,
        Dashing
    }

    [Header("Running")]
    private InputAction moveInput;
    private Vector2 moveValue;
    public float Speed;
    public Rigidbody PlayerRB;
    public Transform PlayerCam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //assign inputs
        moveInput = InputSystem.actions.FindAction("Move");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //calulate movement direction
        Vector3 moveVector = (PlayerCam.forward * moveValue.y + PlayerCam.right * moveValue.x);
        moveVector = new Vector3(moveVector.x, 0f, moveVector.z); 

        //add force
        PlayerRB.AddForce(moveVector * Speed);
    }

    void Update()
    {
        //read value of input
        moveValue = moveInput.ReadValue<Vector2>();
    }
}
