using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("State")]
    private MoveState state = MoveState.Nothing;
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
    public float maxSpeed;
    public float decelFactor;
    public float Speed;
    public Rigidbody PlayerRB;
    public Transform PlayerCam;

    [Header("Jump")]
    private InputAction jumpAction;
    private bool isReadyJump;
    private bool isGrounded;
    public float jumpForce;
    public Transform GroundedCastPos;
    public LayerMask GroundLayer;
    public const float GROUND_SPHERE_RANGE = 0.25f;

    [Header("DEBUG")]
    public bool DEBUGTESTFLAG;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //assign inputs
        moveInput = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        jumpAction.started += StartJump;
        jumpAction.canceled += EndJump;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        CheckFloor();
        Jump();
        ApplyPlayerMovement();
    }

    void CheckFloor()
    {
        //check if grounded
        isGrounded = Physics.CheckSphere(GroundedCastPos.position, GROUND_SPHERE_RANGE, GroundLayer);
    }

    void ApplyPlayerMovement()
    {
        Vector3 playerVel = Vector3.Scale(PlayerRB.linearVelocity, new Vector3(1f, 0f, 1f));
        //state is nothing, so try to bring speed to zero
        if(state == MoveState.Nothing)
        {
            PlayerRB.AddForce(-playerVel * decelFactor);
            return;
        }

        //calulate movement direction
        Vector3 moveVector = (PlayerCam.forward * moveValue.y + PlayerCam.right * moveValue.x);
        moveVector = new Vector3(moveVector.x, 0f, moveVector.z).normalized; 

        //add force. initially have fast accel, but then slow when at max speed
        float finalSpeed = Speed;
        if(Vector3.Scale(PlayerRB.linearVelocity, new Vector3(1f, 0f, 1f)).sqrMagnitude < maxSpeed*maxSpeed)
        {
            finalSpeed *= 5;
        }
        
        //decelerate in movement direction and acceslsarte in movement vector direction
        PlayerRB.AddForce(-playerVel * decelFactor);
        PlayerRB.AddForce(moveVector * decelFactor);

        //add force to accelerate normally
        PlayerRB.AddForce(moveVector * finalSpeed);
    }

    void Jump()
    {
        //if buffered jump and grounded, jump
        if(isReadyJump && isGrounded)
        {
            PlayerRB.AddForce(PlayerRB.transform.up * jumpForce);

            //to prevent being bouncy when holding jump
            isReadyJump = false;
        }
    }

    void StartJump(InputAction.CallbackContext ctx)
    {
        isReadyJump = true;
    }
    void EndJump(InputAction.CallbackContext ctx)
    {
        isReadyJump = false;
    }

    void Update()
    {
        //read value of input
        moveValue = moveInput.ReadValue<Vector2>();
        
        //if not moving, then must be stationary
        if(moveValue == Vector2.zero)
        {
            state = MoveState.Nothing;
        }
        else
        {
            state = MoveState.Running;
        }
    }
}
