using System.Collections;
using TMPro;
using Unity.Hierarchy;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuHandler : MonoBehaviour
{
    public RectTransform currentHand;
    public bool flipped;
    public bool holdingHand;
    public bool reachedMax;
    public float maxDistance;
    public Vector2 currentFingerStart;
    public Vector2 grabPosition;
    public RectTransform tutorial;
    public DrivingTester drivingTester;
    public bool inMainMenu;
    public RawImage loadingScreen;
    public float currentOpacity;
    public RectTransform horse;
    public bool loadingScreenOn;
    public Color loadingScreenColor;
    private bool flippedHorse;
    public RectTransform loadingCircle;
    public RawImage loadingCircleImage;
    public Camera menuCamera;
    public RawImage menuImage;
    public Camera normalCam;
    public WinScript winScript;
    private Camera currentCamera;
    private AudioSource songSources;
    public AudioClip songClip;
    public float currentVolume;
    private bool loading;
    public AudioClip tap;
    public RawImage noAI;
    public TextMeshProUGUI noAIText1;
    public TextMeshProUGUI noAIText2;
    public Color text1Color;
    public Color text2Color;
    private float currentAlpha;
    private bool inNOAIscreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inMainMenu = true;
        StartCoroutine(horseWalk());
        normalCam.enabled = false;

        AudioHandler.instance.newSound(songClip, drivingTester.actualDrivingCam.transform.position, 1, 1, true, true, 0);
        inNOAIscreen = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (AudioHandler.instance.songSource != null && songSources == null) { songSources = AudioHandler.instance.songSource; }
        if (songSources != null) { songSources.transform.position = drivingTester.actualDrivingCam.transform.position; songSources.volume = currentVolume; }
        print (songSources.pitch);
        if (inMainMenu)
        {
            currentCamera = menuCamera;
            if (holdingHand)
            {
                if (!flipped) { currentHand.localPosition = new Vector2(currentFingerStart.x, Mathf.Clamp(Input.mousePosition.y - grabPosition.y, currentFingerStart.y - maxDistance, currentFingerStart.y + 20)); if (currentHand.localPosition.y <= currentFingerStart.y - (maxDistance - 15)) { reachedMax = true; } else { reachedMax = false; } }
                else { currentHand.localPosition = new Vector2(currentFingerStart.x, Mathf.Clamp(Input.mousePosition.y - grabPosition.y, currentFingerStart.y - 20, currentFingerStart.y + maxDistance)); if (currentHand.localPosition.y >= currentFingerStart.y + (maxDistance - 15)) { reachedMax = true; } else { reachedMax = false; } }
            }
            if (Input.GetKeyUp(KeyCode.Mouse0) && holdingHand)
            {
                holdingHand = false;
                LeanTween.cancel(currentHand);
                LeanTween.move(currentHand, currentFingerStart, 0.2f).setEase(LeanTweenType.easeOutBack);
            }

            if (reachedMax && flipped && holdingHand && currentHand != null)
            {
                holdingHand = false;
                reachedMax = false;
                LeanTween.cancel(currentHand);
                LeanTween.move(currentHand, currentFingerStart, 0.2f).setEase(LeanTweenType.easeOutBack);
                currentHand = null;
                AudioHandler.instance.newSound(tap, drivingTester.actualDrivingCam.transform.position, 1, 1, false, false, 0);
                StartCoroutine(openTutorial());
            }

            if (reachedMax && !flipped && holdingHand && currentHand != null)
            {
                holdingHand = false;
                reachedMax = false;
                LeanTween.cancel(currentHand);
                LeanTween.move(currentHand, currentFingerStart, 0.2f).setEase(LeanTweenType.easeOutBack);
                currentHand = null;
                AudioHandler.instance.newSound(tap, drivingTester.actualDrivingCam.transform.position, 1, 1, false, false, 0);
                StartCoroutine(loadingScreenStart());
            }

            drivingTester.currentGear = 1;
            drivingTester.gear = 1;
            drivingTester.canMove = true;
        }
        else
        {
            currentCamera = drivingTester.actualDrivingCam;
        }

        if (loadingScreenOn) { currentOpacity = Mathf.Lerp(currentOpacity, 1, 10 * Time.deltaTime); }
        else { currentOpacity = Mathf.Lerp(currentOpacity, 0, 10 * Time.deltaTime); }
        loadingScreen.color = new Color(loadingScreenColor.r, loadingScreenColor.g, loadingScreenColor.b, currentOpacity);
        loadingCircle.rotation = Quaternion.Euler(0, 0, loadingCircle.rotation.eulerAngles.z + (100 * Time.deltaTime));
        loadingCircleImage.color = new Color(255, 255, 255, currentOpacity);


        if (!inNOAIscreen)
        {
            if (loading) { currentVolume = Mathf.Lerp(currentVolume, 0.1f, 10 * Time.deltaTime); }
            else
            {
                if (drivingTester.canMove) { currentVolume = Mathf.Lerp(currentVolume, 0.5f, 10 * Time.deltaTime); }
                else { currentVolume = Mathf.Lerp(currentVolume, 0.2f, 10 * Time.deltaTime); }
            }
        }
        else { currentVolume = 0; }
        

        if (inNOAIscreen) { currentAlpha = 1; if (Input.GetKeyDown(KeyCode.Space)) { inNOAIscreen = false; } }
        else { currentAlpha = Mathf.Lerp(currentAlpha, 0, 10 * Time.deltaTime); }
        noAI.color = new Color(255, 255, 255, currentAlpha);
        noAIText2.color = new Color(text2Color.r, text2Color.g, text2Color.b, currentAlpha);
        noAIText1.color = new Color(text1Color.r, text1Color.g, text1Color.b, currentAlpha);

    }
    IEnumerator loadingScreenStart()
    {
        loadingScreenOn = true;
        loading = true;
        yield return new WaitForSecondsRealtime(0.5f);
        horse.localPosition = new Vector2(804, 0);
        LeanTween.move(horse, new Vector2(-804, 0), 2);
        yield return new WaitForSecondsRealtime(2);
        loading = false;
        loadingScreenOn = false;
        menuImage.gameObject.SetActive(false);
        menuCamera.enabled = false;
        normalCam.enabled = true;
        inMainMenu = false;
        drivingTester.resetHorse();
        winScript.won = false;
        winScript.checkWinOtherScript();
    }
    public void restartGame()
    {
        StartCoroutine(loadingScreenReset());
    }
    IEnumerator loadingScreenReset()
    {
        winScript.counting = false;
        winScript.time = 0;
        loadingScreenOn = true;
        loading = true;
        yield return new WaitForSecondsRealtime(0.5f);
        horse.localPosition = new Vector2(804, 0);
        LeanTween.move(horse, new Vector2(-804, 0), 2);
        yield return new WaitForSecondsRealtime(2);
        loading = false;
        loadingScreenOn = false;
        menuImage.gameObject.SetActive(true);
        menuCamera.enabled = true;
        normalCam.enabled = false;
        inMainMenu = true;
        drivingTester.resetHorse();
        winScript.won = false;
        winScript.checkWinOtherScript();
        winScript.winCam.enabled = true;
        drivingTester.StartScreen.localPosition = new Vector2(344, 258);
        winScript.recordedTime = "";
    }
    IEnumerator horseWalk()
    {
        while (true)
        {
            flippedHorse = !flippedHorse;
            horse.localRotation = Quaternion.Euler(0, 0, 12 * (flippedHorse ? 1 : -1));
            yield return new WaitForSecondsRealtime(0.1f);
        }
    }
    IEnumerator openTutorial()
    {
        tutorial.localPosition = new Vector2(0, 715);
        LeanTween.moveLocal(tutorial.gameObject, Vector2.zero, 0.4f).setEase(LeanTweenType.easeOutBack);
        yield return new WaitForSecondsRealtime(0.2f);
        //tutorial.localScale = Vector3.one;
        //LeanTween.scale(tutorial, new Vector3(1.38f, 1.38f, 1.38f), 0.4f).setEase(LeanTweenType.easeOutBack);
    }
    public void closeTutorial()
    {
        tutorial.localPosition = Vector2.zero;
        LeanTween.moveLocal(tutorial.gameObject, new Vector2(0, 715), 0.4f).setEase(LeanTweenType.easeOutBack);
    }
    public void newHand(FingerVariableHandler fingers)
    {
        if (!holdingHand)
        {
            currentHand = fingers.finger;
            flipped = fingers.flipped;
            maxDistance = fingers.maxdistanceTravelled;
            currentFingerStart = fingers.startPoss;
            grabPosition = Input.mousePosition - currentHand.localPosition;
            holdingHand = true;
        }
    }
}
