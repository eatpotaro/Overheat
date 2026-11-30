using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("State")]
    public MoveState state = MoveState.Nothing;
    public enum MoveState
    {
        Nothing,
        Running,
        Sliding,
        Dashing,
        Wallrunning
    }
    public PlayerHeat heat;

    [Header("Running")]
    private InputAction moveInput;
    private Vector2 moveValue;
    private float maxSpeedBase = 20f;
    private float maxSpeed = 20f;
    private float Speed = 25f;
    private float decelFactor = 7f;
    public Rigidbody PlayerRB;
    public Transform PlayerCamParent;
    public Transform PlayerCam;

    [Header("Jump")]
    private InputAction jumpAction;
    private bool isReadyJump;
    private bool isGrounded;
    private float jumpForce = 750f;
    public Transform GroundedCastPos;
    public LayerMask GroundLayer;
    public const float GROUND_SPHERE_RANGE = 0.27f;

    [Header("Slide")]
    private InputAction slideAction;
    private bool isSliding;

    [Header("Dash")]
    private InputAction dashAction;
    private bool isDashing;
    private float dashMultiplier = 3.5f;

    [Header("Wallrun")]
    public bool leftWall;
    private RaycastHit leftWallHit;
    public bool rightWall;
    private RaycastHit rightWallHit;
    private float wallCheckDist = 0.6f;
    private bool isWallrunning = false;
    private bool canWallRun = true;
    private Vector3 wallForward;
    private Vector3 wallNormal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //assign inputs
        moveInput = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        slideAction = InputSystem.actions.FindAction("Slide");
        dashAction = InputSystem.actions.FindAction("Dash");
        
        jumpAction.started += StartJump;
        jumpAction.canceled += EndJump;

        slideAction.started += StartSlide;
        slideAction.canceled += EndSlide;

        dashAction.started += StartDash;
        dashAction.canceled += EndDash;
    }

    void OnDisable()
    {
        jumpAction.started -= StartJump;
        jumpAction.canceled -= EndJump;

        slideAction.started -= StartSlide;
        slideAction.canceled -= EndSlide;

        dashAction.started -= StartDash;
        dashAction.canceled -= EndDash;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        CheckFloor();
        CheckWall();
        
        Jump();

        ApplyPlayerMovement();
    }

    void CheckFloor()
    {
        //check if grounded
        bool tempOnGround = Physics.CheckSphere(GroundedCastPos.position, GROUND_SPHERE_RANGE, GroundLayer);
        if(tempOnGround)
        {
            isGrounded = true;
            CancelInvoke(nameof(NotGround));
            return;
        }
        Invoke(nameof(NotGround), 0.15f);
    }

    void NotGround()
    {
        isGrounded = false;
    }

    void CheckWall()
    {
        //if cannot wallrun, return
        if(!canWallRun)
        {
            return;
        }

        //check if touching a wall and that movement direction
        rightWall = Physics.Raycast(transform.position, PlayerCamParent.right, out rightWallHit, wallCheckDist, GroundLayer);
        leftWall = Physics.Raycast(transform.position, -PlayerCamParent.right, out leftWallHit, wallCheckDist, GroundLayer);

        //make sure to not wallrun on walls that are wrongly angled
        if(rightWall && ((Vector3.Angle(Vector2.up, rightWallHit.normal) % 180f) < 55f || (Vector3.Angle(Vector2.up, rightWallHit.normal) % 180f) > 125f))
        {
            rightWall = false;
        } 
        
        if(leftWall && ((Vector3.Angle(Vector2.up, leftWallHit.normal) % 180f) < 55f || (Vector3.Angle(Vector2.up, leftWallHit.normal) % 180f) > 125f))
        {
            leftWall = false;
        } 
    }

    void ApplyPlayerMovement()
    {
        Vector3 playerVel = Vector3.Scale(PlayerRB.linearVelocity, new Vector3(1f, 0f, 1f));
        float playerYVel = PlayerRB.linearVelocity.y;

        //if state is wallrunning, do wallrunning stuff
        if(state == MoveState.Wallrunning)
        {
            //store player speed
            float playerSpeed = playerVel.magnitude;

            //set wallrning to true 
            isWallrunning = true;

            //get vectors for direction of wall run
            if(rightWall)
            {
                wallNormal = rightWallHit.normal;
            }
            else if(leftWall)
            {
                wallNormal = leftWallHit.normal;
            }
            wallForward = Vector3.Cross(wallNormal, Vector3.up);

            //if player velocity magnitude is very low, use directino player facing instead
            if(playerVel.magnitude < 1f)
            {
                playerVel = PlayerCamParent.forward;
            }

            //if the wallforward vector and player veloicty are not in the same direction, flip wallforward
            if(Vector3.Dot(wallForward, playerVel) < 0)
            {
                wallForward = -wallForward;
            }

            playerVel = Vector3.Scale(PlayerRB.linearVelocity, new Vector3(1f, 0f, 1f));

            //if below max speed accelerate!
            if(playerSpeed < maxSpeed)
            {
                PlayerRB.AddForce(wallForward * Speed * 5f);
            }

            //add normal force and decel force
            PlayerRB.AddForce(wallForward * Speed);
            PlayerRB.AddForce(-wallForward * decelFactor);

            //make player "sticky" so can stay on convex curved walls
            PlayerRB.AddForce(-wallNormal * 150f);

            //if player is moving up, keep gravity. otherwiser remove it
            if(playerYVel > 0f)
            {
                playerYVel += Physics.gravity.y * Time.fixedDeltaTime;
                playerYVel = Mathf.Max(playerYVel, 0f);
            }
            else
            {
                playerYVel = 0f;
            }
            
            PlayerRB.linearVelocity = new Vector3(PlayerRB.linearVelocity.x, playerYVel, PlayerRB.linearVelocity.z);

            PlayerRB.useGravity = false;
            return;
        }
        else
        {
            //not wallrunning, so set wallrnuning false
            isWallrunning = false;
            PlayerRB.useGravity = true;
        }

        //state is nothing, so try to bring speed to zero
        if(state == MoveState.Nothing && !isGrounded)
        {
            PlayerRB.AddForce(-playerVel * decelFactor);
            return;
        }

        //calulate movement direction
        Vector3 moveVector = PlayerCamParent.forward * moveValue.y + PlayerCamParent.right * moveValue.x;
        moveVector = new Vector3(moveVector.x, 0f, moveVector.z).normalized; 

        float finalSpeed = Speed;

        //if dashing, change direction 
        if(state == MoveState.Dashing)
        {
            //if move vector is 0, 0, apply dash in forwardd direction instead
            if(moveVector == Vector3.zero)
            {
                moveVector = Vector3.Scale(PlayerCamParent.forward, new Vector3(1f, 0f, 1f)).normalized;
            }

            //if maxspeed == maxspeedbase, then this is first fixedframe when dashing start
            //add a little impulse and cancel  velocity
            if(maxSpeed == maxSpeedBase)
            {
                //change velocity into direction if not in the correct direction
                PlayerRB.linearVelocity = moveVector * playerVel.magnitude;

                PlayerRB.linearVelocity = new Vector3(PlayerRB.linearVelocity.x, Mathf.Max(playerYVel, 0f), PlayerRB.linearVelocity.z);

                PlayerRB.AddForce(moveVector * jumpForce / 2);
            }
            
            //change maxspeed
            maxSpeed = maxSpeedBase * dashMultiplier;
            finalSpeed *= dashMultiplier / 2f;
        }
        else
        {
            maxSpeed = maxSpeedBase;
        }

        //if state is sliding, dont change speed
        if(state == MoveState.Sliding)
        {
            return;
        }


        //add force. initially have fast accel, but then slow when at max speed
        if(Vector3.Scale(PlayerRB.linearVelocity, new Vector3(1f, 0f, 1f)).sqrMagnitude < maxSpeed*maxSpeed)
        {
            finalSpeed *= 5f;
        }

        //decelerate in movement direction and acceslsarte in movement vector direction
        if(isGrounded || moveVector != Vector3.zero)
        {
            PlayerRB.AddForce(-playerVel * decelFactor);
            PlayerRB.AddForce(moveVector * decelFactor);
        }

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

        if(isReadyJump && (leftWall || rightWall))
        {
            Vector3 jumpDir = wallNormal.normalized;  
            
            PlayerRB.AddForce(jumpDir * jumpForce * 2);
            PlayerRB.AddForce(PlayerRB.transform.up * jumpForce);

            isReadyJump = false;
            canWallRun = false;

            Invoke(nameof(ResetWallRun), 0.3f);
        }
    }

    void ResetWallRun()
    {
        canWallRun = true;
    }

    void StartJump(InputAction.CallbackContext ctx)
    {
        isReadyJump = true;
    }
    void EndJump(InputAction.CallbackContext ctx)
    {
        isReadyJump = false;
    }
    void StartSlide(InputAction.CallbackContext ctx)
    {
        isSliding = true;
    }
    void EndSlide(InputAction.CallbackContext ctx)
    {
        isSliding = false;
    }    

    void StartDash(InputAction.CallbackContext ctx)
    {
        isDashing = true;
    }
    void EndDash(InputAction.CallbackContext ctx)
    {
        isDashing = false;
    }    

    void Update()
    {
        if(Time.timeScale == 0)
        {
            return;
        }

        //read value of input
        moveValue = moveInput.ReadValue<Vector2>();
        
        bool touching = (rightWall && moveValue.x > 0.5f) || (leftWall && moveValue.x < -0.5f);

        //order of priority: Wallrunning > dashing > sliding > running > nothing
        if(touching && !isGrounded && canWallRun)
        {
            state = MoveState.Wallrunning;
        }
        else if(isDashing && heat.IsNinety())
        {
            state = MoveState.Dashing;
        }
        else if(isSliding)
        {
            state = MoveState.Sliding;
        }
        else if(moveValue != Vector2.zero)
        {
            state = MoveState.Running;
        }
        else
        {
            state = MoveState.Nothing;
        }
    }
}
