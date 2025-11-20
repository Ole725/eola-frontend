using Mirror;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SimplePlayerMovement : NetworkBehaviour
{
    /// <summary>
    /// Singleton Instance of the SimplePlayerMovement.
    /// </summary>
    public static SimplePlayerMovement Instance;

    /// <summary>
    /// The prefab of the CameraRig.
    /// </summary>
    public GameObject CameraRigPrefab;

    /// <summary>
    /// The CameraController Reference of the Player.
    /// </summary>
    public CameraController CameraRig;

    /// <summary>
    /// The speed at which the Camera turns.
    /// </summary>
    [SerializeField]
    public float turnSpeed = 10;

    /// <summary>
    /// The speed at which the camera zooms.
    /// </summary>
    [SerializeField]
    public float zoomSpeed = 10;


    CharacterController characterController;
    [SerializeField] float moveSpeed = 5;
    Vector2 _moveInput;
    Vector2 _lookInput;
    Quaternion TargetRotation;
    Vector3 Velocity;
    bool rightMouseBtnPressed;
    bool zoomBlocked = false;
    bool moveBlocked = false;
    bool blockAllInput = false;
    bool RightMouseBtnPressed
    {
        get { return rightMouseBtnPressed; }
        set
        {
            rightMouseBtnPressed = value;
            Cursor.lockState = rightMouseBtnPressed ? CursorLockMode.Locked : CursorLockMode.None;
        }
    }
    bool runModifierPressed = false;
    ColabNetworkAnimator colabNetworkAnimator;
    SitOnChair sitOnChair;
    private Vector3 sitPosition;
    private float sitStartTime = 0f;
    private float sitTimeout = 3f;
    private bool isSittingInProgress = false;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        if (isLocalPlayer)
        {
            Debug.Log("Is Local Player");
        }
        else
        {
            Debug.Log("isnt Local Player");
            Destroy(gameObject.GetComponent<PlayerInput>());
        }

        colabNetworkAnimator = GetComponent<ColabNetworkAnimator>();
        sitOnChair = GetComponent<SitOnChair>();
        if (colabNetworkAnimator != null)
        {
            colabNetworkAnimator.SetCharacterControllerMovementSpeed(moveSpeed);
        }
    }
    private void Update()
    {
        // Exit if the character controller is blocked
        if (BlockCharacterController())
            return;

        // Handle sitting on a chair
        if (sitOnChair.chairClicked)
        {
            HandleSitting();
            return;
        }

        // Handle general movement
        HandleMovement();

        // Apply the final movement
        characterController.Move(Velocity);
    }

    private void HandleSitting()
    {
        if(!isSittingInProgress)
        {
            isSittingInProgress = true;
            sitStartTime = Time.time;
        }
        
        if (Time.time - sitStartTime > sitTimeout)
        {
            isSittingInProgress = false;
            sitOnChair.chairClicked = false;
            return;
        }
        // Stop movement input and velocity
        _moveInput = Vector2.zero;
        Velocity = Vector3.zero;

        // Move the character to the chair
        moveToChair();

    }

    private void HandleMovement()
    {
        // If movement is blocked by animation, stop horizontal movement but apply gravity
        if (colabNetworkAnimator != null && colabNetworkAnimator.MovementBlocked())
        {
            Velocity = new Vector3(0, Physics.gravity.y * Time.deltaTime, 0);
            return;
        }

        // If the character is moving (magnitude > 0), ensure they are not sitting
        if (_moveInput.magnitude > 0)
        {
            colabNetworkAnimator.issitting = false;

            // Rotate character smoothly towards movement direction
            transform.rotation = Quaternion.Slerp(transform.rotation, TargetRotation, Time.deltaTime * turnSpeed);

            // Calculate movement speed (running or walking)
            float speed = runModifierPressed ? moveSpeed : (moveSpeed / 2);

            // Set velocity based on input and speed
            Velocity = new Vector3(_moveInput.x, 0, _moveInput.y) * Time.deltaTime * speed;

            // Apply character's rotation to velocity to move in the correct direction
            Velocity = transform.rotation * Velocity;
        }
        else
        {
            // If no movement input, reset velocity to zero
            Velocity = Vector3.zero;
        }

        // Apply gravity if the character is not grounded
        if (!characterController.isGrounded)
        {
            Velocity.y = Physics.gravity.y * Time.deltaTime;
        }
    }


    public void moveToChair(float moveSpeed = 2f, float sitThreshold = 0.03f, float smoothSitSpeed = 5f)
    {
        // Ensure a chair has been clicked
        if (sitOnChair.clickedChair == null) return;

        // Try to find the "SitPosition" object on the clicked chair
        Transform sitPositionObject = sitOnChair.clickedChair.transform.Find("SitPosition");
        if (sitPositionObject == null)
        {
            Debug.LogError("SitPosition not found on the clicked chair.");
            return;
        }

        // Get the target sit position
        Vector3 targetSitPosition = sitPositionObject.position;
        Vector3 direction = targetSitPosition - transform.position;
        direction.y = 0f; // Ensure movement only happens horizontally

        // Check if we are far enough from the chair to keep moving
        if (direction.magnitude >= sitThreshold)
        {
            // Move towards the chair
            characterController.Move(direction.normalized * Time.deltaTime * moveSpeed);

            // Smoothly rotate to face the chair while moving
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * smoothSitSpeed);
        }
        else
        {
            // Smoothly sit on the chair
            SmoothSitOnChair(targetSitPosition);
        }
    }

    private void SmoothSitOnChair(Vector3 targetSitPosition)
    {
        Debug.Log(targetSitPosition);
        // Smoothly interpolate position to the chair's position
        transform.position = Vector3.Lerp(transform.position, targetSitPosition, Time.deltaTime * 5f);

        // Smoothly rotate to the chair's rotation
        Quaternion targetRotation = sitOnChair.clickedChair.transform.rotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);


        if (Vector3.Distance(transform.position, targetSitPosition) < 0.01f && Quaternion.Angle(transform.rotation, targetRotation) < 1f)
        {
            // Finalize the sitting action when close enough
            transform.position = targetSitPosition;
            transform.rotation = targetRotation;

            sitOnChair.chairClicked = false;
            colabNetworkAnimator.issitting = true;
            isSittingInProgress = false;
        }

    }


    #region Public Functions
    /// <summary>
    /// Sets the CameraRig and the CharacterController when the Player is spawned.
    /// </summary>
    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();
        characterController = GetComponent<CharacterController>();
        CameraRig = Instantiate(CameraRigPrefab).GetComponent<CameraController>();
        CameraRig.SetTarget(this.transform);
    }

    /// <summary>
    /// Destroys the CameraRig when the Player is destroyed.
    /// </summary>
    public override void OnStopLocalPlayer()
    {
        base.OnStopLocalPlayer();
        Destroy(CameraRig.gameObject);
    }

    /// <summary>
    /// Blocks the Zoom of the Camera.
    /// </summary>
    /// <param name="block"></param>
    public void BlockCameraZoom(bool block)
    {
        zoomBlocked = block;
    }

    /// <summary>
    /// Blocks the Movement of the Player.
    /// </summary>
    /// <param name="block"></param>
    public void BlockMovement(bool block)
    {
        moveBlocked = block;
        _moveInput = Vector2.Lerp(_moveInput, Vector2.zero, 0.5f);
    }

    /// <summary>
    /// Handels the Look Input for the Camera
    /// </summary>
    /// <param name="context"></param>
    public void LookInput(InputAction.CallbackContext context)
    {
        if (RightMouseBtnPressed && (UIPanelManager.Instance == null || !UIPanelManager.Instance.UIOpen))
        {
            _lookInput = context.ReadValue<Vector2>();
            if (CameraRig != null)
            {
                CameraRig.HandleLookInput(_lookInput);
                TargetRotation = CameraRig.transformTargetRot;
            }
        }

    }

    /// <summary>
    /// Handels the Right Click Input for the Player.
    /// </summary>
    /// <param name="context"></param>
    public void RightClick(InputAction.CallbackContext context)
    {
        RightMouseBtnPressed = context.ReadValueAsButton();
        //  Debug.Log("RightClick performed: " + RightMouseBtnPressed + " context.canceled " + RightMouseBtnPressed);


    }

    /// <summary>
    /// Handels the Run Modifier Input for the Player.
    /// </summary>
    /// <param name="context"></param>
    public void SetRunModifier(InputAction.CallbackContext context)
    {
        runModifierPressed = !runModifierPressed;
        //runModifierPressed = context.ReadValueAsButton();
    }

    /// <summary>
    /// Handels the Movement Input for the Player.
    /// </summary>
    /// <param name="context"></param>
    public void MovementInput(InputAction.CallbackContext context)
    {
        if (!moveBlocked)
        {
            _moveInput = context.ReadValue<Vector2>();
        }
    }

    /// <summary>
    /// Handels the Zoom Input for the Camera.
    /// </summary>
    /// <param name="context"></param>
    public void CameraZoomInput(InputAction.CallbackContext context)
    {
        if (zoomBlocked) return;
        if ((UIPanelManager.Instance != null && UIPanelManager.Instance.UIOpen)) return;
        if (CameraRig != null)
        {
            CameraRig.HandleZoomInput(context.ReadValue<Vector2>().y * zoomSpeed);
        }
    }

    public void BlockAllInput(bool block)
    {
        blockAllInput = block;
    }


    #endregion

    #region Private Functions


    private bool BlockCharacterController()
    {
        if ((!isLocalPlayer || characterController == null ||
             (UIPanelManager.Instance != null && UIPanelManager.Instance.UIOpen) || blockAllInput))
        {
            return true;
        }
        return false;
    }

    #endregion
}
