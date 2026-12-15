using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

// Stays enabled at all times, because it has to read the toggle input in both modes.
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(FlightController))]
public class WalkController : MonoBehaviour
{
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

    float verticalVelocity;
    float yaw;
    public CinemachineCamera flyCam;
    public CinemachineCamera walkCam;
    bool isFlying = true; // changed to true for next prototype, since you start in the air TODO: change to false or just declarate

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        flightController = GetComponent<FlightController>();

        //game starts in walk mode (changed to true for next prototype, since you start in the air + added controller.enabled = false;) TODO: Change back
        flightController.enabled = true;
        //controller.enabled = false; //commented out for possibly being unnecessary?
    }

    void Start()
    {
        //you can find these actions under Edit > Project Settings... > Input System Package
        // throws a descriptive error if an action is missin
        moveAction = InputSystem.actions.FindAction("Move", true);
        jumpAction = InputSystem.actions.FindAction("Jump", true);
        toggleFlightAction = InputSystem.actions.FindAction("ToggleFlight", true);
        SetCameraPriority(isFlying);
    }

    void Update()
    {
        //toggle is read in Update, since button presses can be missed in FixedUpdate
        if (toggleFlightAction.WasPressedThisFrame())
        {
            SetFlying(!isFlying);
        }

        if (!isFlying)
        {
            Walk();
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
        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    void SetFlying(bool flying)
    {
        isFlying = flying;

        if (flying)
        {
            //CharacterController would fight FlightController's direct transform.position writes
            //to do: check if the above is true, following line commented out for gliding prototype
            //controller.enabled = false;
            flightController.enabled = true;
        }
        else
        {
            flightController.enabled = false;

            //keep the heading when landing
            yaw = transform.eulerAngles.y;

            //so the model stands upright while walking
            if (flightController.model != null)
            {
                flightController.model.localRotation = Quaternion.identity;
            }

            verticalVelocity = 0f;
            //controller.enabled = true;
        }
        SetCameraPriority(flying);
    }
    // so that camera knows, when it is active
    void SetCameraPriority(bool flying)
    {
        if (flyCam == null || walkCam == null) return;
        if (flying)
        {
            flyCam.Priority.Value = 20;
        }
        else
        {
            flyCam.Priority.Value = 10;
        }
        if (flying)
        {
            walkCam.Priority.Value = 10;
        }
        else
        {
            walkCam.Priority.Value = 20;
        }
    }
}
