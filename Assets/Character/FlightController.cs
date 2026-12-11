using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public class FlightController : MonoBehaviour
{
    InputAction flyAction;
    public Transform model;
    public float speed = 10f;
    public float xAcceleration = 20f;
    float currentXSpeed;
    public float gravity = -3f;

    float yMovement;
    public float startHeight = 15f;
    float zMovement;

    public float turnRate = 70f;
    public float maxXRotation = 10f;
    public float maxZRotation = 45f;
    public float rotationSharpness = 35f;

    float xRotationAngle;
    float zRotationAngle;
    float yaw;

    // keeps the heading consistent when switching back from walking
    void OnEnable()
    {
        yaw = transform.eulerAngles.y;
        currentXSpeed = 0f;
    }

    // Start is called before the first frame update.
    void Start()
    {
        //you can find this action under Edit > Project Settings... > Input System Package
        flyAction = InputSystem.actions.FindAction("Fly");
        //starting position for the prototype scene
        transform.position = new Vector3(0f, startHeight, -30f);
    }

    // Update instead of FixedUpdate: the transform is moved directly (no Rigidbody),
    //so FixedUpdate would make the Cinemachine camera stutter, which is no good :(
    void Update()
    {
        //read current input from input device (for keyboard: A/D, W/S)
        Vector2 movementVector = flyAction.ReadValue<Vector2>();
        float targetXSpeed = movementVector.x * speed;
        currentXSpeed = Mathf.MoveTowards(currentXSpeed, targetXSpeed, xAcceleration * Time.deltaTime);

        //heading: the root only ever holds yaw, so camera + movement can follow it
        yaw += (currentXSpeed / speed) * turnRate * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        //rotate player based on input (may switch to something more intuitive later)
        //convert input to target angles
        xRotationAngle = movementVector.y * maxXRotation;
        zRotationAngle = (currentXSpeed / speed) * -maxZRotation;
        Quaternion targetRotation = Quaternion.Euler(xRotationAngle, 0, zRotationAngle);
        //tilt the model slightly towards target rotation (framerate independent, replaces the old fixed 0.5f)
        if (model != null)
        {
            float t = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            model.localRotation = Quaternion.Slerp(model.localRotation, targetRotation, t);
        }

        //move player along its heading
        //to do: figure out how to move in y direction (up/down)
        yMovement = gravity;
        zMovement = (movementVector.y*(speed/4f)) + speed; //currently W/S has limited impact on the forward/backward movement

        Vector3 movement = transform.TransformDirection(new Vector3(0f, yMovement, zMovement)) * Time.deltaTime;

        //specifically to loop for the gliding prototype
        if (transform.position.y <= 0f)
        {
            transform.position = new Vector3(0f, startHeight, -30f);
            yaw = 0f;
            currentXSpeed = 0f;
            transform.rotation = Quaternion.identity;
            if (model != null)
            {
                model.localRotation = Quaternion.identity;
            }
        }
        transform.position += movement;

        //to do: research ray casting
    }
}
