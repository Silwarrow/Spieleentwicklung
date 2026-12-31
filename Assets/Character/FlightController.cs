using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System;


public class FlightController : MonoBehaviour
{
    InputAction flyAction;
    public Transform model;
    CharacterController controller;

    //to do:
    /* refactor so much :]]]]]]
     */
    [Tooltip("Invert W/S controls with this!")]
    public bool wIsDownwards = false;

    public float currentForwardSpeed = 35f;
    //will probably be removed in a future version but there is no version with this in yet so have it for now
    //public float minForwardSpeed = 35f;
    //public float maxForwardSpeed = 100f;
    [Tooltip("Increases Current Forward Speed when no wasd/arrow key is pressed")]
    public float speedIncreaseWhileIdle = 8f;
    [Tooltip("Decreases Current Forward Speed when any wasd/arrow key is pressed")]
    public float speedDecreaseOnMove = 30f;
    [Tooltip("maximum forward speed")]
    public float racingSpeed = 80f;
    [Tooltip("minimum forward speed")]
    public float controlledSpeed = 35f;

    //up-down forces
    [Tooltip("Always applied to target height")]
    public float gravity = 4f;
    [Tooltip("Determined by pitch angle; determines target height at high speed")] //this may change later
    public float uplift = 0f;
    public float minUplift = 0f;
    public float maxUplift = 0f;
    [Tooltip("Uplift decreases over time when no button is pressed - at this rate")]
    public float upliftDecreaseRate = 2f;

    float currentYMovement;
    public float startHeight = 15f;
    [Tooltip("Invisible ceiling at this height")]
    public float maxHeight = 400f;
    [Tooltip("How fast does height adjust after a button hold? This much")]
    public float heightChangeRate = 2f;

    float zMovement;
    public float wSHeightImpact = 60f;
  
    public float maxPitch = 45f; //formerly maxXRotation
    public float maxTilt = 45f; //formerly maxZRotation

    [Tooltip("Influences both yaw (spiin) and tilt rate")]
    public float xAcceleration = 400f;
    float currentXSpeed;
    [Tooltip("How much spiiiin")]
    public float turnRate = 70f;
    public float rotationSharpness = 35f;

    //previously speed, name currently somewhat misleading, currently influences too many other variables, to be refactored
    [Range(0.1f, 1000f)] //upper limit arbitrary, lower limit currently there to prevent division by 0
    [Tooltip("Determined by pitch angle, displayed for visualisation and debugging")] //this may change later
    public float drag = 50f;
    [Range(0.1f, 1000f)]//see above
    public float minDrag = 50f;
    [Range(0.1f, 1000f)]//technically unnecessary
    public float maxDrag = 100f;
    [Tooltip("Drag decreases over time when no button is pressed - at this rate")]
    public float dragDecreaseRate = 10f;

    float pitchAngle; //rotation in x direction, forward/backward
    float tiltAngle; //rotation in z direction, side/side
    float yaw; //rotation in y direction, turn around, spiiin

    // keeps the heading consistent when switching back from walking
    void OnEnable()
    {
        yaw = transform.eulerAngles.y;
        currentXSpeed = 0f;
        uplift = minUplift;
        drag = minDrag;
    }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    // start is called before the first frame update
    void Start()
    {
        //you can find this action under Edit > Project Settings... > Input System Package
        flyAction = InputSystem.actions.FindAction("Fly");
    }

    public void SetInitialVerticalSpeed(float v)
    {
        currentYMovement = v;
    }

    private void ResetPosition()
    {
        controller.enabled = false;
        transform.position = new Vector3(0f, startHeight, -30f);
        controller.enabled = true;
    }

    // Update instead of FixedUpdate: the transform is moved directly (no Rigidbody),
    //so FixedUpdate would make the Cinemachine camera stutter, which is no good :(
    void Update()
    {
        //to do: refactor a bunch, possibly more adjustments first after testing :}}}}}}}}}

        //read current input from input device (for keyboard: A/D, W/S)
        Vector2 movementVector = flyAction.ReadValue<Vector2>();
        //to test inverted controls
        if (wIsDownwards) { movementVector.y *= -1; }

        //pitch depends on W/S keys, instantaneous
        pitchAngle = -movementVector.y * maxPitch;

        //to do: we may not want to keep pitchAngle and speed increase/decrease for W/S directly connected
        //don't like how the setup of this code currently necessitates pitch being separated from yaw and tilt
        //maybe find a solution checking movementVector.y instead?
        drag += pitchAngle * Time.deltaTime;
        if(pitchAngle <= 0f) { drag -= dragDecreaseRate * Time.deltaTime; }
        drag = Mathf.Clamp(drag, minDrag, maxDrag);

        //both yaw and tilt are connected to currentXSpeed
        float targetXSpeed = movementVector.x * drag;
        currentXSpeed = Mathf.MoveTowards(currentXSpeed, targetXSpeed, xAcceleration * Time.deltaTime);

        //heading: the root only ever holds yaw, so camera + movement can follow it
        yaw += (currentXSpeed / drag) * turnRate * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        
        tiltAngle = (currentXSpeed / drag) * -maxTilt;
        Quaternion targetRotation = Quaternion.Euler(pitchAngle, 0, tiltAngle);

        //tilt the model slightly towards target rotation
        //to do: explain this, have not had the brain juice to think myself into this
        if (model != null)
        {
            float t = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            model.localRotation = Quaternion.Slerp(model.localRotation, targetRotation, t);
        }


        //to do: we may not want to keep pitchAngle and uplift increase/decrease for W/S directly connected
        uplift += Math.Abs(pitchAngle) * Time.deltaTime;
        if (pitchAngle == 0f) { uplift -= upliftDecreaseRate * Time.deltaTime; }
        uplift = Mathf.Clamp(uplift, minUplift, maxUplift);

        //to do if tests without uplift return positive feedback: remove uplift
        float targetYMovement = uplift;
        if (pitchAngle > 0f) { targetYMovement *= -1f; }
        targetYMovement += movementVector.y * wSHeightImpact;
        targetYMovement -= gravity;

        currentYMovement = Mathf.Lerp(currentYMovement, targetYMovement, heightChangeRate * Time.deltaTime);
        float ceilingPushDown = 1f;
        if(transform.position.y >= maxHeight) { currentYMovement = Mathf.Min(currentYMovement, -ceilingPushDown); }

        if (movementVector.x == 0 && movementVector.y == 0)
        {
            //currentForwardSpeed += speedIncreaseWhileIdle * Time.deltaTime;
            //if (currentForwardSpeed > maxForwardSpeed){ currentForwardSpeed = maxForwardSpeed; }
            currentForwardSpeed = Mathf.MoveTowards(currentForwardSpeed, racingSpeed, speedIncreaseWhileIdle * Time.deltaTime);
        }
        else
        {
            //currentForwardSpeed -= speedDecreaseOnMove * Time.deltaTime;
            //if (currentForwardSpeed < minForwardSpeed){currentForwardSpeed = minForwardSpeed;}
            currentForwardSpeed = Mathf.MoveTowards(currentForwardSpeed, controlledSpeed, speedDecreaseOnMove * Time.deltaTime);
        }
        zMovement = currentForwardSpeed;

        //to do: Sina is not yet sure if they understand this change, is below correct?
        //this makes player move forward/backward and up/down based on the direction they're turned towards (yaw only?)
        Vector3 movement = transform.TransformDirection(new Vector3(0f, currentYMovement, zMovement)) * Time.deltaTime;
        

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
            ResetPosition();
        }
        controller.Move(movement);

        //to do: research ray casting
    }
}
