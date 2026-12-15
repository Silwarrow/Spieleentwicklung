using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

// Stays enabled at all times, because it has to read the toggle input in both modes.
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(FlightController))]
public class WalkController : MonoBehaviour
{
    enum State { Walking, Launching, Flying }
    State state = State.Walking;

    InputAction moveAction;
    InputAction jumpAction;
    InputAction toggleFlightAction;

    CharacterController controller;
    FlightController flightController;

    public float speed = 9f;
    public float acceleration = 20f;
    public float deceleration = 10f;
    Vector3 horizontalVelocity;
    public float turnSpeed = 95f; // degrees per second
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    public float launchSpeed = 25f;
    public float launchDrag = 12f; //How fast the upward burst gets slowed down by "air resistance"
    public float handoffSpeed = 3f; // the speedvalue where FlightController takes over from WalkControler
    public float launchSteering = 0.5f;
    float launchVelocity;
    float verticalVelocity;
    float yaw;
    public CinemachineCamera flyCam;
    public CinemachineCamera walkCam;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        flightController = GetComponent<FlightController>();
        flightController.enabled = false; // game starts in walk mode
    }

    void Start()
    {
        //you can find these actions under Edit > Project Settings... > Input System Package
        // throws a descriptive error if an action is missin
        moveAction = InputSystem.actions.FindAction("Move", true);
        jumpAction = InputSystem.actions.FindAction("Jump", true);
        toggleFlightAction = InputSystem.actions.FindAction("ToggleFlight", true);
        yaw = transform.eulerAngles.y;
        SetCameraPriority(false);
    }

    void Update()
    {
        //toggle is read in Update, since button presses can be missed in FixedUpdate
        if (toggleFlightAction.WasPressedThisFrame())
        {
            if (state == State.Walking && controller.isGrounded) StartLaunch();
            else if (state == State.Flying) Land();
        }

        switch (state)
        {
            case State.Walking:   Walk();   break;
            case State.Launching: Launch(); break;
        }
    }

    void Walk()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        yaw += input.x * turnSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        Vector3 direction = transform.forward * input.y;

        //small downward force keeps isGrounded stable
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (controller.isGrounded && jumpAction.WasPressedThisFrame())
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 targetVelocity = direction * speed;
        float rate = direction.sqrMagnitude > 0.01f ? acceleration : deceleration;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * Time.deltaTime);

        controller.Move((horizontalVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);
    }

    void StartLaunch()
    {
        state = State.Launching;
        launchVelocity = launchSpeed;
        verticalVelocity = 0f;
        SetCameraPriority(true);
    }

    void Launch()
    {
        // keep some horizontal momentum, allow slight steering (Illusion of control)
        Vector2 input = moveAction.ReadValue<Vector2>();
        Vector3 steer = transform.forward * input.y * speed * launchSteering;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, steer, deceleration * Time.deltaTime);

        controller.Move((horizontalVelocity + Vector3.up * launchVelocity) * Time.deltaTime);
        launchVelocity -= launchDrag * Time.deltaTime;

        if (launchVelocity <= handoffSpeed)
            StartFlying();
    }

    void StartFlying()
    {
        state = State.Flying;
        flightController.enabled = true;
        flightController.SetInitialVerticalSpeed(launchVelocity); // smooth handoff
    }

    void Land()
    {
        state = State.Walking;
        flightController.enabled = false;

        yaw = transform.eulerAngles.y; // keep heading
        horizontalVelocity = Vector3.zero;
        verticalVelocity = 0f;

            //so the model stands upright while walking
        if (flightController.model != null)
            {
            flightController.model.localRotation = Quaternion.identity;
            }

        SetCameraPriority(false);
    }

    void SetCameraPriority(bool flying)
    {
        if (flyCam == null || walkCam == null) return;
        flyCam.Priority.Value = flying ? 20 : 10;
        walkCam.Priority.Value = flying ? 10 : 20;
    }
}