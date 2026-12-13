using NUnit.Framework;
using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Accessibility;
using UnityEngine.UIElements;
using System.Diagnostics.Tracing;
using UnityEngine.UI;

public class DrivingTester : MonoBehaviour
{
    [Header("Movement")]
    public Rigidbody rb;
    public int currentGear;
    private int lastGear;
    public float addedSpeedPerGear;
    public float currentTopSpeed;
    public float driveSpeed;
    public float pushBackMult;
    public TextMeshProUGUI speedUI;
    //This will be -1 0 and 1
    public float leftRightSpeed;
    public float turnSpeed;
    public float maxTurnSpeed;
    public float turnPushbackMult;
    public Camera shiftingCamera;
    public bool shifting;
    public GameObject shifter;
    public GameObject visualShifter;
    public float shifterMultiplier;
    private float startGrabPos;
    public List<float> shifterPositions = new List<float>();
    public List<RectTransform> shifterVisuals = new List<RectTransform>();
    public RectTransform shifterVisualsParent;
    private int onCurrentGear;
    public int gear;
    public float distanceBetweenGears;
    public int currentNumberOfGears;
    private Vector2 startPos;
    public float topOfShifter;
    public float bottomOfShifter;
    public float spaceTaken;
    public bool canMove;


    //Fingers
    [Header("Fingers")]
    private RectTransform currentFinger;
    public bool holdingFinger;
    private Vector2 grabPosition;
    private bool xLock;
    private bool yLock;
    private bool flipped;
    private float maxDistance;
    private Vector2 currentFingerStart;

    public bool reachedMax;
    private bool lastReachedMax;
    public float jumpForce;
    public bool grounded;
    private bool canGround;
    private bool jumping;
    private float amountExtra;
    private bool diaganol;
    private bool bottom;
    public List<Color> fingerColors = new List<Color>();
    public List<RawImage> currentFingers = new List<RawImage>();
    public List<RectTransform> fingersDialed = new List<RectTransform>();

    //Camera
    [Header("Camera")]
    public float camDirection;
    private float currentDirection;
    public float camSpeed;
    public GameObject drivingCam;
    public Camera actualDrivingCam;
    private float followingY;
    public float camHeight;
    public GameObject target;
    private float currentFOV;
    public float targetFOV;
    public float cameraFOVresetSpeed;
    public float cameraPivotSpeed;
    private float targetCameraPivot;
    private float currentCameraPivot;
    //Auto Correction
    [Header("Auto Correct")]
    public float autoCorrectAmount;
    public float checkpointCheckSize;
    private GameObject currentCheckpoint;
    private GameObject nextCheckpoint;
    private bool leftRight;
    public TextMeshProUGUI nextTurnText;
    public RectTransform arrow;
    private bool hideArrow;
    public RectTransform textbubbleParent;
    public RectTransform textBubble;
    public RectTransform textBubbleTarget;

    //Dial
    [Header("Dial")]
    public float currentlevel;
    public List<TextMeshProUGUI> numbersDial = new List<TextMeshProUGUI>();
    public Color defaultColor;
    public Color darkColor;
    public RectTransform dialRect;
    public RectTransform slider;
    private int pastTime;
    public int currentTime;
    public float topOfChart;
    public float lengthChart;
    public TextMeshProUGUI textSlider;
    //Feet
    [Header("Horse")]
    public GameObject newStepTarget;
    public GameObject rightFoot;
    public GameObject leftFoot;
    private Vector3 rightPos;
    private Vector3 leftPos;
    public GameObject shadow;
    public GameObject tail;
    public ParticleSystem dirtParticle;
    public GameObject neck;
    //Flipping
    [Header("Flipping")]
    public GameObject FlippingHorseModel;
    public Vector3 flipSpeed;
    public float searchSizeCheckpoint;
    private GameObject pickedObject;
    private float maxDistanceCurrent;
    public GameObject checkpointsParent;
    private Collider[] allCrashSpots;
    public bool crashing;
    public BoxCollider horseCollider;

    [Header("Speedometer")]
    public Animator babyAnimator;
    private float shifterStartX;
    public LineRenderer shifterRender;
    private float currentSize;
    private float targetSize;

    [Header("Laps")]
    public List<RawImage> lapList = new List<RawImage>();
    public Color finishedColor;
    public Color notDoneColor;
    public int currentLap;
    public RectTransform startingLightMain;
    public RawImage RedLight1;
    public RawImage RedLight2;
    public RawImage RedLight3;
    public RawImage RedLight4;
    public RawImage GreenLight;
    public RectTransform StartScreen;
    public ParticleSystem explosion;
    public LayerMask normalMask;
    public LayerMask crouchMask;
    public bool ducking;
    public ObstacleScript obstacleScript;
    public WinScript winScript;
    public RectTransform lastLap;
    public MainMenuHandler menuHandler;
    public Vector3 horseStartPos;
    public GameObject leftEye;
    public GameObject rightEye;
    [Header("sounds")]
    public AudioClip gearClip;
    public AudioClip fingerTap;
    public AudioClip explosionClip;
    public AudioClip beepRed;
    public AudioClip beepGreen;
    public AudioClip ding;
    public AudioClip neigh;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LeanTween.scale(lastLap, Vector3.zero, 0.01f);
        hideArrow = true;
        LeanTween.scale(textbubbleParent, Vector3.zero, 0.1f).setEase(LeanTweenType.easeOutSine);
        shifterStartX = visualShifter.transform.position.x;
        allCrashSpots = checkpointsParent.GetComponentsInChildren<Collider>();
        startPos = shifterVisuals[0].localPosition;
        canGround = true;
        targetFOV = 60;
        foreach (RawImage img in currentFingers)
        {
            img.color = fingerColors[Random.Range(0, fingerColors.Count)];
        }
        canMove = false;
        StartCoroutine(NewStep());
        StartCoroutine(TailChange());
        StartCoroutine(leftRightBubble());
        StartCoroutine(eyeTurn());
        updateDial();
    }

    // Update is called once per frame
    void Update()
    {
        if (ducking) { rb.excludeLayers = crouchMask; } else { rb.excludeLayers = normalMask; }


        Vector2 dir = textBubble.position - textBubbleTarget.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        textBubble.rotation = Quaternion.Euler(0, 0, angle + 90);
        //Slider
        float amountDown = (lengthChart / 15) * currentTime;
        //slider.localPosition = new Vector3(slider.localPosition.x, topOfChart - amountDown, slider.localPosition.z);

        if (currentTime != pastTime) { LeanTween.cancel(slider); LeanTween.moveLocal(slider.gameObject, new Vector3(slider.localPosition.x, topOfChart - amountDown, slider.localPosition.z), 0.1f).setEase(LeanTweenType.easeOutBack); }
        pastTime = currentTime;
        //Forward/backward
        if (currentGear != 0 && canMove)
        {
            rb.AddForce(rb.transform.forward * driveSpeed * Time.deltaTime, ForceMode.Acceleration);
        }
        if (rb.linearVelocity.magnitude > currentTopSpeed)
        {
            float amount = Mathf.Clamp(rb.linearVelocity.magnitude - currentTopSpeed, -20, 20);
            rb.AddForce(new Vector3(-rb.linearVelocity.x, 0, -rb.linearVelocity.z) * amount * pushBackMult * Time.deltaTime, ForceMode.Acceleration);
        }
        if (canMove) { currentTopSpeed = addedSpeedPerGear * currentGear; }
        else { currentTopSpeed = 0; }
        //Turning
        //print(Input.mousePosition);
        rb.AddTorque(rb.transform.up * leftRightSpeed * turnSpeed * Time.deltaTime, ForceMode.Acceleration);
        if (rb.angularVelocity.magnitude > maxTurnSpeed)
        {
            float amount = Mathf.Clamp((rb.angularVelocity.magnitude) - maxTurnSpeed, -20, 20);
            if (amount != 0) { rb.AddTorque(rb.transform.up * amount * turnPushbackMult * Time.deltaTime, ForceMode.Force); }
        }
        speedUI.text = (Mathf.FloorToInt(rb.linearVelocity.magnitude)).ToString();
        //Shifter
        //tunring off cam
        if (Input.mousePosition.x > 640)
        {
            //shiftingCamera.enabled = false;
        }
        


        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (Input.mousePosition.x < 640 && !shifting)
            {
                Ray shifterRay = shiftingCamera.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(shifterRay, out hit))
                {
                    if (hit.transform.tag == "Shifter")
                    {
                        shifting = true;
                        //startGrabPos = hit.transform.position.y - ((Input.mousePosition.y / 720) * shifterMultiplier);
                        startGrabPos = 0;
                    }
                    else { shifting = false; }
                }
                else { shifting = false; }
            }
        }
        
        if (Input.GetKeyUp(KeyCode.Mouse0) && shifting) { shifting = false; shifter.transform.position = visualShifter.transform.position; }
        if (shifting)
        {
            shifter.transform.position = new Vector3(shifter.transform.position.x, ((Input.mousePosition.y / 720) * shifterMultiplier) + startGrabPos, shifter.transform.position.z);
            if (!(Input.mousePosition.y > shifterPositions[11]))
            {
                if (Input.mousePosition.y > shifterPositions[onCurrentGear] && Input.mousePosition.y < shifterPositions[onCurrentGear + 1])
                {
                    if (gear != onCurrentGear) { if (onCurrentGear > gear) { addFOV(3); } else { addFOV(-3); }
                        float pitch = 1 + (0.1f * currentGear);
                        AudioHandler.instance.newSound(gearClip, actualDrivingCam.transform.position, 1, pitch, false, false, 0);
                    }
                    gear = onCurrentGear;

                }
                else { onCurrentGear += 1; }
            }
            else
            {
                onCurrentGear = 11;
                gear = 11;
            }
            currentGear = gear;
            if (onCurrentGear >= 12) { onCurrentGear = 0; }
        }

        if (lastGear != currentGear) { newGear(currentGear); }
        lastGear = currentGear;


        //Fingers
        if (holdingFinger && currentFinger != null)
        {
            if (!diaganol)
            {
                float neededTemp = Vector3.Distance(rb.rotation.eulerAngles, drivingCam.transform.rotation.eulerAngles);
                if (neededTemp > 180) { amountExtra = -(360 - neededTemp); } else { amountExtra = neededTemp; }
                float usedAmountExtra = 0;
                if (reachedMax) { usedAmountExtra = amountExtra; }
                else { usedAmountExtra = 0; }
                if (xLock)
                {
                    if (!flipped) { currentFinger.localPosition = new Vector2(Mathf.Clamp(Input.mousePosition.x - grabPosition.x, currentFingerStart.x - 20, currentFingerStart.x + maxDistance), 0); if (currentFinger.localPosition.x >= currentFingerStart.x + (maxDistance - 15)) { reachedMax = true; } else { reachedMax = false; targetCameraPivot = 2; } }
                    else { currentFinger.localPosition = new Vector2(Mathf.Clamp(Input.mousePosition.x - grabPosition.x, currentFingerStart.x - maxDistance, currentFingerStart.x + 20), 0); if (currentFinger.localPosition.x <= currentFingerStart.x - (maxDistance - 15)) { reachedMax = true; } else { reachedMax = false; targetCameraPivot = -2; } }
                    if (reachedMax)
                    {
                        currentFinger.localPosition = new Vector3(currentFinger.localPosition.x - (usedAmountExtra * (flipped ? 1 : 1)), currentFinger.localPosition.y);
                    }
                }
                else { targetCameraPivot = 0; }
                if (yLock)
                {
                    if (!flipped) { currentFinger.localPosition = new Vector2(currentFingerStart.x, Mathf.Clamp(Input.mousePosition.y - grabPosition.y, currentFingerStart.y - maxDistance, currentFingerStart.y + 20)); if (currentFinger.localPosition.y <= currentFingerStart.y - (maxDistance - 15)) { reachedMax = true; } else { reachedMax = false; } }
                    else { currentFinger.localPosition = new Vector2(currentFingerStart.x, Mathf.Clamp(Input.mousePosition.y - grabPosition.y, currentFingerStart.y - 20, currentFingerStart.y + maxDistance)); if (currentFinger.localPosition.y >= currentFingerStart.y + (maxDistance - 15)) { reachedMax = true; } else { reachedMax = false; } addFOV(10); }
                    if (reachedMax && !flipped)
                    {
                        horseCollider.size = new Vector3(1, 0.1f, 1);
                        camHeight = Mathf.Lerp(camHeight, -2, 7 * Time.deltaTime);

                    }
                    else { horseCollider.size = Vector3.one; }
                }
            }
            else
            {
                //DiaganolOnes
                if (!flipped)
                {
                    float calculatedX = Mathf.Clamp(Input.mousePosition.x - grabPosition.x, currentFingerStart.x - 20, currentFingerStart.x + maxDistance);
                    currentFinger.localPosition = new Vector2(calculatedX, (calculatedX - (currentFingerStart.x - currentFingerStart.y)) * (bottom ? 1 : -1) + (currentFingerStart.y * (bottom ? 0 : 1) * 2));
                    if (currentFinger.localPosition.x >= currentFingerStart.x + (maxDistance - 15)) { reachedMax = true; }
                }
                else
                {
                    float calculatedX = Mathf.Clamp(Input.mousePosition.x - grabPosition.x, currentFingerStart.x - maxDistance, currentFingerStart.x + 20);
                    currentFinger.localPosition = new Vector2(calculatedX, (-calculatedX + (currentFingerStart.x + currentFingerStart.y)) * (bottom ? 1 : -1) + (currentFingerStart.y * (bottom ? 0 : 1) * 2));
                    if (currentFinger.localPosition.x <= currentFingerStart.x - (maxDistance - 15)) { reachedMax = true; }
                }
            }
            
        }
        else { reachedMax = false; targetCameraPivot = 0; horseCollider.size = Vector3.one; camHeight = Mathf.Lerp(camHeight, 0, 7 * Time.deltaTime); }
        if (Input.GetKeyUp(KeyCode.Mouse0) && holdingFinger)
        {
            holdingFinger = false;
            LeanTween.cancel(currentFinger);
            LeanTween.move(currentFinger, currentFingerStart, 0.2f).setEase(LeanTweenType.easeOutBack);
        }
        //if (lastReachedMax != reachedMax && reachedMax) { ParticleSystem currentDirt = Instantiate(dirtParticle, rb.transform.position, Quaternion.identity, rb.transform);Destroy(currentDirt.gameObject, 1); }
        if (lastReachedMax != reachedMax && holdingFinger) { AudioHandler.instance.newSound(fingerTap, actualDrivingCam.transform.position, 0.5f, 1, false, false, 0.15f); if (yLock && flipped) { AudioHandler.instance.newSound(neigh, actualDrivingCam.transform.position, 0.3f, 1, false, false, 0.15f); } }
        lastReachedMax = reachedMax;

        //Grounded
        Ray groundRay = new Ray(rb.position, Vector3.down);
        RaycastHit hitGround;
        if (canGround)
        {
            if (Physics.Raycast(groundRay, out hitGround, 0.6f))
            {
                if (grounded == false) { grounded = true; addFOV(-10); rightPos = newStepTarget.transform.position; leftPos = newStepTarget.transform.position; }
                jumping = false;
                rb.rotation = Quaternion.Euler(0, rb.rotation.eulerAngles.y, 0);
                FlippingHorseModel.transform.localRotation = Quaternion.Slerp(FlippingHorseModel.transform.localRotation, Quaternion.identity, 7 * Time.deltaTime);
            }
            else
            {
                FlippingHorseModel.transform.localRotation = Quaternion.Euler(FlippingHorseModel.transform.localRotation.eulerAngles.x + (flipSpeed.x * Time.deltaTime), FlippingHorseModel.transform.localRotation.eulerAngles.y + (flipSpeed.y * Time.deltaTime), FlippingHorseModel.transform.localRotation.eulerAngles.z + (flipSpeed.z * Time.deltaTime));
            }
        }
        if (Physics.Raycast(groundRay, out hitGround))
        {
            shadow.transform.position = new Vector3(hitGround.point.x, hitGround.point.y + 0.1f, hitGround.point.z);
            float neededSize = Mathf.Clamp(3 - (hitGround.distance - 0.5f), 0, 3);
            shadow.transform.localScale = new Vector3(neededSize, neededSize, neededSize);
        }
        //Actual concequinces (not spelled right)
        if (reachedMax)
        {
            if (!diaganol)
            {
                if (xLock) { leftRightSpeed = flipped ? -1f : 1f; } else { leftRightSpeed = 0f; }
                if (yLock && flipped && !jumping && grounded)
                {
                    jumping = true;
                    rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                    grounded = false;
                    canGround = false;
                    StartCoroutine(JumpCooldown());
                }
                if (yLock && !flipped)
                {
                    ducking = true;
                }
            }
            else
            {
                if(bottom && grounded && !jumping)
                {
                    jumping = true;
                    rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                    grounded = false;
                    canGround = false;
                    StartCoroutine(JumpCooldown());
                }
                if (true) { rb.AddForce(drivingCam.transform.right * (flipped ? -1 : 1f) * 3000 * Time.deltaTime, ForceMode.Acceleration); }
                if (!bottom)
                {
                    horseCollider.size = new Vector3(1, 0.1f, 1);
                    camHeight = Mathf.Lerp(camHeight, -2, 7 * Time.deltaTime);
                    ducking = true;
                }
            }
        }
        else { leftRightSpeed = 0f; ducking = false; }

        //Camera
        drivingCam.transform.position = new Vector3(rb.transform.position.x, camHeight, rb.transform.position.z);
        currentDirection = Mathf.Lerp(currentDirection, camDirection, Time.deltaTime * camSpeed);
        drivingCam.transform.localEulerAngles = new Vector3(0, currentDirection, 0);
        followingY = Mathf.Lerp(followingY, rb.transform.position.y, 6 * Time.deltaTime);
        actualDrivingCam.transform.LookAt(new Vector3(rb.transform.position.x, followingY, rb.transform.position.z));

        camSpeed = Mathf.Clamp(4 - ( 6 * (rb.linearVelocity.magnitude / 100)), 1.5f, 4);

        actualDrivingCam.fieldOfView = currentFOV;
        currentFOV = Mathf.Lerp(currentFOV, targetFOV, cameraFOVresetSpeed * Time.deltaTime);
        targetFOV = Mathf.Clamp(60 + (rb.linearVelocity.magnitude * 0.2f), 60, 80);
        shiftingCamera.fieldOfView = currentFOV - targetFOV + 60;
        float scale = 1 - ((shiftingCamera.fieldOfView - 60) / 50);
        shifterVisualsParent.localScale = new Vector3(scale, scale, scale);

        currentCameraPivot = Mathf.Lerp(currentCameraPivot, targetCameraPivot, cameraPivotSpeed * Time.deltaTime);
        actualDrivingCam.transform.localPosition = new Vector3(currentCameraPivot, actualDrivingCam.transform.localPosition.y, actualDrivingCam.transform.localPosition.z);

        //Limiting rot
        Vector3 delta = (target.transform.position - rb.transform.position).normalized;
        Vector3 cross = Vector3.Cross(delta, rb.transform.forward);
        if (cross.y > 0)
        {
            rb.AddTorque(new Vector3(0, 1, 0) * Mathf.Abs(cross.y) * autoCorrectAmount * Time.deltaTime, ForceMode.Acceleration);
        }
        if (cross.y < 0)
        {
            rb.AddTorque(new Vector3(0, -1, 0) * Mathf.Abs(cross.y) * autoCorrectAmount * Time.deltaTime, ForceMode.Acceleration);
        }
        //Checkpoint
        Collider[] objectsInRange = Physics.OverlapSphere(rb.position, checkpointCheckSize);
        foreach (Collider obj in objectsInRange)
        {
            if (obj.gameObject.layer == 6)
            {
                if (obj.gameObject != currentCheckpoint)
                {
                    currentCheckpoint = obj.gameObject;
                    CheckpointScript currentScript = currentCheckpoint.transform.GetComponent<CheckpointScript>();
                    camDirection = currentScript.checkpointDirection + camDirection;
                    nextCheckpoint = currentScript.nextTurn;
                    leftRight = currentScript.leftRight;
                    if (currentScript.finishingLap && !menuHandler.inMainMenu) { currentLap += 1; updateLaps(); }
                    StartCoroutine(arrowDissapear());
                }
            }
        }
        if (nextCheckpoint != null) { nextTurnText.text = Mathf.FloorToInt(Vector3.Distance(nextCheckpoint.transform.position, rb.position)).ToString(); arrow.localScale = new Vector3(leftRight ? -0.8f : 0.8f, 0.8f, 0.8f); }
        else { arrow.localScale = Vector3.zero; }
        if (hideArrow) { arrow.localScale = Vector3.zero; }
        //Feet
        if (grounded)
        {
            leftFoot.transform.position = leftPos;
            rightFoot.transform.position = rightPos;
        }
        else
        {
            leftFoot.transform.position = newStepTarget.transform.position;
            rightFoot.transform.position = newStepTarget.transform.position;
        }
        //Baby
        babyAnimator.speed = (rb.linearVelocity.magnitude / 50);

        //Crashing
        if (crashing) {  } else {  }

        shifterRender.textureScale = new Vector2(currentSize, 1);
        currentSize = Mathf.Lerp(currentSize, targetSize, 2 * Time.deltaTime);
        targetSize = currentNumberOfGears / 2;
        if (!crashing)
        {
            if (!canMove) { rb.linearVelocity = Vector3.zero; } else { rb.linearVelocity = rb.linearVelocity; }
        }
        if (Input.GetKeyDown(KeyCode.Space) && !canMove && !menuHandler.inMainMenu) { StartCoroutine(startingLight()); }
    }

    public void resetHorse()
    {
        canMove = false;
        gear = 0;
        currentGear = 0;
        rb.position = horseStartPos;
        camDirection = 270;
        currentCheckpoint = null;
        currentLap = 0;
        currentlevel = 1;
        currentTime = 0;
        updateDial();
    }
    IEnumerator startingLight()
    {
        StartScreen.localPosition = new Vector2(344, 258);
        LeanTween.moveLocal(StartScreen.gameObject, new Vector3(344, 464, 0), 0.2f).setEase(LeanTweenType.easeInSine);
        yield return new WaitForSecondsRealtime(0.3f);
        startingLightMain.localPosition = new Vector3(327, 431);
        LeanTween.moveLocal(startingLightMain.gameObject, new Vector3(327, 298, 0), 0.3f).setEase(LeanTweenType.easeOutBack);
        RedLight1.enabled = false;RedLight2.enabled = false;RedLight3.enabled = false;RedLight4.enabled = false;GreenLight.enabled = false;
        yield return new WaitForSecondsRealtime(0.5f);
        AudioHandler.instance.newSound(beepRed, actualDrivingCam.transform.position, 1, 1, false, false, 0);
        RedLight1.enabled = true;
        yield return new WaitForSecondsRealtime(0.4f);
        AudioHandler.instance.newSound(beepRed, actualDrivingCam.transform.position, 1, 1, false, false, 0);
        RedLight2.enabled = true;
        yield return new WaitForSecondsRealtime(0.4f);
        AudioHandler.instance.newSound(beepRed, actualDrivingCam.transform.position, 1, 1, false, false, 0);
        RedLight3.enabled = true;
        yield return new WaitForSecondsRealtime(0.4f);
        AudioHandler.instance.newSound(beepRed, actualDrivingCam.transform.position, 1, 1, false, false, 0);
        RedLight4.enabled = true;
        yield return new WaitForSecondsRealtime(0.4f);
        AudioHandler.instance.newSound(beepGreen, actualDrivingCam.transform.position, 1, 1, false, false, 0);
        GreenLight.enabled = true;
        canMove = true;
        currentGear = 1;
        gear = 1;
        winScript.startTimer();
        yield return new WaitForSecondsRealtime(0.4f);
        LeanTween.moveLocal(startingLightMain.gameObject, new Vector3(327, 431), 0.3f).setEase(LeanTweenType.easeOutBack);
        StartCoroutine(countingDown());
    }


    void updateLaps()
    {
        if (!winScript.won && !menuHandler.inMainMenu)
        {
            for (int i = 0; i < currentLap; i++)
            {
                lapList[i].color = finishedColor;
                lapList[i].transform.localScale = Vector3.zero;
                LeanTween.scale(lapList[i].gameObject, new Vector3(0.4f, 0.4f, 0.4f), 0.3f).setEase(LeanTweenType.easeOutBack);
            }
            for (int i = currentLap; i < lapList.Count; i++)
            {
                lapList[i].color = notDoneColor;
            }
            if (currentLap >= 6) { winScript.won = true; StartCoroutine(winScript.checkWin()); }
            if (currentLap == 5) { StartCoroutine(lastLapThing()); }
        }
    }
    IEnumerator lastLapThing()
    {
        LeanTween.scale(lastLap, Vector3.one, 0.2f).setEase(LeanTweenType.easeOutBack);
        yield return new WaitForSecondsRealtime(2f);
        LeanTween.scale(lastLap, Vector3.zero, 0.2f).setEase(LeanTweenType.easeInBack);
    }

    IEnumerator eyeTurn()
    {
        while (true)
        {
            LeanTween.rotateLocal(leftEye, new Vector3(leftEye.transform.rotation.eulerAngles.x, leftEye.transform.rotation.eulerAngles.y, -20), 0.5f).setEase(LeanTweenType.easeOutBack);
            LeanTween.rotateLocal(rightEye, new Vector3(leftEye.transform.rotation.eulerAngles.x, leftEye.transform.rotation.eulerAngles.y, -20), 0.5f).setEase(LeanTweenType.easeOutBack);
            yield return new WaitForSecondsRealtime(0.6f);
            LeanTween.rotateLocal(leftEye, new Vector3(leftEye.transform.rotation.eulerAngles.x, leftEye.transform.rotation.eulerAngles.y, 20), 0.5f).setEase(LeanTweenType.easeOutBack);
            LeanTween.rotateLocal(rightEye, new Vector3(leftEye.transform.rotation.eulerAngles.x, leftEye.transform.rotation.eulerAngles.y, 20), 0.5f).setEase(LeanTweenType.easeOutBack);
            yield return new WaitForSecondsRealtime(0.6f);
        }
    }


    IEnumerator countingDown()
    {
        while(true)
        {
            yield return new WaitForSecondsRealtime(1);
            if (!menuHandler.inMainMenu)
            currentTime += 1;
            if (currentTime >= 15)
            {
                currentTime = 0;
                currentlevel = Mathf.Clamp(currentlevel + 1, 0, 11);
                updateDial();
            }
            textSlider.text = (15 - currentTime).ToString();
        }
    }
    IEnumerator leftRightBubble()
    {
        while (true)
        {
            LeanTween.moveLocalX(textbubbleParent.gameObject, 86, 2).setEase(LeanTweenType.easeInOutSine);
            yield return new WaitForSecondsRealtime(2.2f);
            LeanTween.moveLocalX(textbubbleParent.gameObject, -86, 2).setEase(LeanTweenType.easeInOutSine);
            yield return new WaitForSecondsRealtime(2.2f);
        }
    }
    public void newCrash()
    {
        maxDistanceCurrent = 1000;
        pickedObject = null;
        foreach (Collider point in allCrashSpots)
        {
            float distances = Vector3.Distance(rb.transform.position, point.transform.position);
            if (distances < maxDistanceCurrent)
            {
                maxDistanceCurrent = distances;
                pickedObject = point.gameObject;
            }
        }
        print(pickedObject);
        //rb.position = pickedObject.transform.position;
        crashing = true;
        StartCoroutine(crashCooldown(pickedObject.transform.position));
    }
    private void OnCollisionEnter(Collision collision)
    {
        
        if (collision.gameObject.CompareTag("Wall") && !crashing)
        {
            newCrash();
            print(collision);
            AudioHandler.instance.newSound(explosionClip, actualDrivingCam.transform.position, 1, 1, false, false, 0.15f);
        }
        if(collision.gameObject.CompareTag("Obstacle") && !crashing)
        {
            newCrash();
            ParticleSystem newExplo = Instantiate(explosion, collision.transform.position, Quaternion.identity);
            AudioHandler.instance.newSound(explosionClip, actualDrivingCam.transform.position, 1, 1, false, false, 0.15f);
            newExplo.Play();
            Destroy(newExplo.gameObject, 0.6f);
            LeanTween.moveY(collision.transform.parent.gameObject, -20, 0.4f).setEase(LeanTweenType.easeInSine);
            Destroy(collision.transform.parent.gameObject, 0.6f);
        }
    }
    IEnumerator arrowDissapear()
    {
        hideArrow = true;
        LeanTween.scale(textbubbleParent, Vector3.zero, 0.1f).setEase(LeanTweenType.easeOutSine);
        yield return new WaitForSecondsRealtime(0.5f);
        LeanTween.scale(textbubbleParent, Vector3.one, 0.1f).setEase(LeanTweenType.easeOutBack);
        hideArrow = false;
    }
    IEnumerator crashCooldown(Vector3 pos)
    {
        rb.transform.position = rb.position;
        rb.isKinematic = true;
        gear = 1;
        currentGear = gear;
        shifter.transform.position = new Vector3(shifter.transform.position.x, ((shifterPositions[currentGear] / 720) * shifterMultiplier) + startGrabPos, shifter.transform.position.z);
        newGear(gear);
        LeanTween.moveX(rb.gameObject, pos.x, 1);
        LeanTween.moveZ(rb.gameObject, pos.z, 1);
        LeanTween.moveY(rb.gameObject, pos.y + 3, 0.5f).setEase(LeanTweenType.easeInOutSine);
        yield return new WaitForSecondsRealtime(0.6f);
        LeanTween.moveY(rb.gameObject, pos.y, 0.4f).setEase(LeanTweenType.easeOutSine);
        yield return new WaitForSecondsRealtime(0.4f);
        rb.isKinematic = false;
        crashing = false;
    }
    IEnumerator JumpCooldown()
    {
        yield return new WaitForSecondsRealtime(0.1f);
        canGround = true;
    }
    IEnumerator NewStep()
    {
        while (true)
        {
            rightPos = newStepTarget.transform.position;
            yield return new WaitForSecondsRealtime(Mathf.Clamp(0.3f - (1 * (rb.linearVelocity.magnitude / 100)), 0.05f, 3));
            leftPos = newStepTarget.transform.position;
            yield return new WaitForSecondsRealtime(Mathf.Clamp(0.3f - (1 * (rb.linearVelocity.magnitude / 100)), 0.05f, 3));
        }
    }
    IEnumerator TailChange()
    {
        while (true)
        {
            tail.transform.localRotation = Quaternion.Euler(Mathf.Clamp((1 / (-rb.linearVelocity.magnitude * 1.5f) * 10000), -170, -90), Random.Range(-rb.linearVelocity.magnitude/10, rb.linearVelocity.magnitude/10), 0);
            yield return new WaitForSecondsRealtime(0.05f);
        }
    }
    
    public void addFOV(float amount)
    {
        currentFOV = Mathf.Clamp(currentFOV + amount, 40, 80);
    }
    public void updateDial()
    {
        for (int i = 0; i < numbersDial.Count; i++)
        {
            if (Mathf.Abs(currentlevel - i) > 4 || i + 1 < currentlevel) { numbersDial[i].color = darkColor; } else { numbersDial[i].color = defaultColor; }
        }
        LeanTween.cancel(dialRect);
        LeanTween.rotateLocal(dialRect.gameObject, new Vector3(0, 0, (currentlevel * -32) + 32), 0.3f).setEase(LeanTweenType.easeOutBack);
        currentNumberOfGears = Mathf.FloorToInt(currentlevel + 1);
        obstacleScript.newObstacles(10);
        updateShifter();
        if (currentlevel < 11)
        {
            AudioHandler.instance.newSound(ding, actualDrivingCam.transform.position, 1, 1, false, false, 0);
        }


        //Fingers
        for (int i = 0; i < currentlevel + 1; i++)
        {
            if (!fingersDialed[i].gameObject.activeSelf)
            {
                fingersDialed[i].gameObject.SetActive(true);
                FingerVariableHandler scri = fingersDialed[i].GetComponent<FingerVariableHandler>();
                newFinger(fingersDialed[i], new Vector2(500, 0) * (2 * (scri.flipped ? 1 : -1)), scri.startPoss);
                print(scri.startPoss * (2 * (scri.flipped ? -1 : 1)));
            }
        }
        for (int i = Mathf.FloorToInt(currentlevel + 1); i < fingersDialed.Count; i++)
        {
            fingersDialed[i].gameObject.SetActive(false);
        }
    }
    public void newFinger(RectTransform finger, Vector2 startPos, Vector2 endPos)
    {
        finger.localPosition = startPos;
        LeanTween.cancel(finger);
        LeanTween.move(finger, endPos, 0.3f).setEase(LeanTweenType.easeOutBack);
    }


    void newGear(int gears)
    {
        LeanTween.cancel(visualShifter);
        LeanTween.move(visualShifter, new Vector3(shifterStartX + (0.1f * Mathf.Pow(-1, gears)), ((shifterPositions[gears] / 720) * shifterMultiplier) + startGrabPos, shifter.transform.position.z), 0.1f).setEase(LeanTweenType.easeOutBack);
    }
    void updateShifter()
    {
        for (int i = 0; i < shifterPositions.Count; i++)
        {
            shifterPositions[i] = 0;
        }
        foreach (RectTransform r in shifterVisuals)
        {
            r.localPosition = startPos;
            r.GetComponent<RawImage>().color = fingerColors[Random.Range(0, fingerColors.Count)];
        }

        for (int i = 0; i < currentNumberOfGears; i++)
        {
            float amount = (spaceTaken) / currentNumberOfGears;
            if (i + 1 > 0) { shifterPositions[i] = (720 + bottomOfShifter) - ((currentNumberOfGears - i) * amount); }
            else { shifterPositions[i] = 0 + bottomOfShifter; }
        }

        int index = 0;
        foreach (var shifter in shifterPositions)
        {
            RectTransform currentVisual = shifterVisuals[index];
            currentVisual.transform.position = new Vector3(currentVisual.transform.position.x + (Mathf.Pow(-1, index) * distanceBetweenGears), shifter, currentVisual.transform.position.z);
            currentVisual.localPosition = new Vector3(currentVisual.localPosition.x, currentVisual.localPosition.y, 0);
            index++;
        }
        for(int i = 0; i < shifterPositions.Count; i++)
        {
            if (shifterPositions[i] == 0 && i != 0) { shifterPositions[i] = 10000; shifterVisuals[i].localPosition = new Vector3(0, shifterPositions[i], 0); }
        }
        if (currentGear > currentNumberOfGears - 1) { currentGear = currentNumberOfGears - 1; }
        LeanTween.cancel(visualShifter);
        LeanTween.move(visualShifter, new Vector3(shifter.transform.position.x, ((shifterPositions[currentGear] / 720) * shifterMultiplier) + startGrabPos, shifter.transform.position.z), 0.1f).setEase(LeanTweenType.easeOutBack);
        shifter.transform.position = new Vector3(shifter.transform.position.x, ((shifterPositions[currentGear] / 720) * shifterMultiplier) + startGrabPos, shifter.transform.position.z);
    }

    public void newFingerGrabbed(FingerVariableHandler fingerHandler)
    {
        if (!holdingFinger)
        {
            currentFinger = fingerHandler.finger;
            xLock = fingerHandler.X; yLock = fingerHandler.Y;
            maxDistance = fingerHandler.maxdistanceTravelled;
            currentFingerStart = fingerHandler.startPoss;
            flipped = fingerHandler.flipped;
            holdingFinger = true;
            grabPosition = Input.mousePosition - currentFinger.localPosition;
            bottom = fingerHandler.bottom;
            diaganol = fingerHandler.diaganol;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(rb.position, checkpointCheckSize);
    }
}
