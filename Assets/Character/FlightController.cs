using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System;


public class FlightController : MonoBehaviour
{
    InputAction flyAction;
    public Transform model;
    CharacterController controller;

    //speed
    [Range(0.1f, 1000f)] //upper limit arbitrary, lower limit currently there to prevent division by 0
    [Tooltip("Determined by pitch angle, displayed for visualisation and debugging")] //this may change later
    public float speed = 25f;
    [Range(0.1f, 1000f)]//see above
    public float minSpeed = 25f;
    public float maxSpeed = 50f;
    [Tooltip("Speed decreases over time when no button is pressed - at this rate")]
    public float speedDecreaseRate = 5f;

    //up-down forces
    [Tooltip("Always applied to target height")]
    public float gravity = 3f;
    [Tooltip("Determined by pitch angle; determines target height at high speed")] //this may change later
    public float uplift = 0f;
    public float minUplift = 0f;
    public float maxUplift = 30f;
    [Tooltip("Uplift decreases over time when no button is pressed - at this rate")]
    public float upliftDecreaseRate = 2f;

    float currentYMovement;
    public float startHeight = 50f;
    [Tooltip("How fast does height adjust after a button hold? This much")]
    public float heightChangeRate = 40f;

    float zMovement;
    //to do: figure out if we want to keep this variable and if so, find a better name >.<
    //changes to this have not been tested so i'm just leaving it for now
    [Tooltip("Experimental variable - do we want W/S to move player forward/backward relative to speed?")]
    public float wSForwardsBackwardsImpact = 0.25f;
  
    public float maxPitch = 20f; //formerly maxXRotation
    public float maxTilt = 45f; //formerly maxZRotation

    [Tooltip("Influences both yaw (spiin) and tilt rate")]
    public float xAcceleration = 40f;
    float currentXSpeed;
    [Tooltip("How much spiiiin")]
    public float turnRate = 50f;
    public float rotationSharpness = 35f;

    float pitchAngle; //rotation in x direction, forward/backward
    float tiltAngle; //rotation in z direction, side/side
    float yaw; //rotation in y direction, turn around, spiiin

    // keeps the heading consistent when switching back from walking
    void OnEnable()
    {
        yaw = transform.eulerAngles.y;
        currentXSpeed = 0f;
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

        //pitch depends on W/S keys, instantaneous
        pitchAngle = movementVector.y * maxPitch;

        //to do: we may not want to keep pitchAngle and speed increase/decrease for W/S directly connected
        //don't like how the setup of this code currently necessitates pitch being separated from yaw and tilt
        //maybe find a solution checking movementVector.y instead?
        speed += pitchAngle * Time.deltaTime;
        if(pitchAngle <= 0f) { speed -= speedDecreaseRate * Time.deltaTime; }
        speed = Mathf.Clamp(speed, minSpeed, maxSpeed);

        //both yaw and tilt are connected to currentXSpeed
        float targetXSpeed = movementVector.x * speed;
        currentXSpeed = Mathf.MoveTowards(currentXSpeed, targetXSpeed, xAcceleration * Time.deltaTime);

        //heading: the root only ever holds yaw, so camera + movement can follow it
        yaw += (currentXSpeed / speed) * turnRate * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        
        tiltAngle = (currentXSpeed / speed) * -maxTilt;
        Quaternion targetRotation = Quaternion.Euler(pitchAngle, 0, tiltAngle);

        //tilt the model slightly towards target rotation
        //to do: explain this, have not had the brain juice to think myself into this
        if (model != null)
        {
            float t = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);
            model.localRotation = Quaternion.Slerp(model.localRotation, targetRotation, t);
        }


        //to do: we may not want to keep pitchAngle and speed increase/decrease for W/S directly connected
        uplift += pitchAngle * Time.deltaTime;
        if (pitchAngle == 0f) { uplift -= upliftDecreaseRate * Time.deltaTime; }
        uplift = Mathf.Clamp(uplift, minUplift, maxUplift);

        //to do: futz around with this more, test what's actually intuitive
        /*current state of affairs:
         *at high speeds, uplift determines the goal height (pushes up or down so uplift may be a misnomer)
         *gravity always takes effect - with default values, this only comes into play at the absence of uplift
        */
        //not happy yet with the role of the S key here
        //testing with relatives results: not quite intuitive but works okay once one knows how the controls work

        float targetYMovement = uplift;
        if (pitchAngle > 0f) { targetYMovement *= -1f; }
        targetYMovement -= gravity;

        currentYMovement = Mathf.MoveTowards(currentYMovement, targetYMovement, heightChangeRate * Time.deltaTime);

        zMovement = (movementVector.y*speed*wSForwardsBackwardsImpact) + speed; //currently W/S has limited impact on the forward/backward movement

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
