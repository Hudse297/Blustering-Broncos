using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.UI;

public class WinScript : MonoBehaviour
{
    public bool won;
    public Camera winCam;
    public GameObject winScreen;
    public RectTransform ScoreTab;
    public TextMeshProUGUI timeText;
    public RectTransform rankText;
    public TextMeshProUGUI rankActualText;
    public RectTransform resetButton;
    public float time;
    public string recordedTime;
    public bool counting;
    public TextMeshProUGUI inGameTimer;
    private string currentLetters;
    public AudioClip winSound;
    public AudioClip type;
    public AudioClip ding; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (counting)
        {
            time += Time.deltaTime;

            float timesMin = Mathf.FloorToInt(time / 60);
            string timeUsed = (time - (60 * timesMin)).ToString("0.00"); ;
            if (timesMin > 0) { timeUsed = (time - (60 * timesMin)).ToString("0.00"); }
            else { timeUsed = time.ToString("0.00"); }
            if (float.Parse(timeUsed) < 10)
            {
                timeUsed = ("0" + timeUsed.ToString());

            }
            print(timeUsed);
            recordedTime = (timesMin.ToString() + ":" + timeUsed);
        }
        inGameTimer.text = recordedTime;
    }
    public void startTimer()
    {
        counting = true;
    }
    public void checkWinOtherScript()
    {
        StartCoroutine(checkWin());
    }
    public IEnumerator checkWin()
    {
        if (won)
        {
            AudioHandler.instance.newSound(winSound, transform.position, 1, 1, false, false, 0);
            string usedTime = recordedTime;
            //Setup
            winCam.enabled = true;
            winScreen.SetActive(true);
            ScoreTab.localPosition = new Vector2(1000, 0);
            timeText.text = "";
            LeanTween.scale(rankText, Vector3.zero, 0.3f).setEase(LeanTweenType.easeOutBack);
            LeanTween.scale(resetButton, Vector3.zero, 0.1f);
            //Moving
            yield return new WaitForSecondsRealtime(0.5f);
            LeanTween.move(ScoreTab, new Vector2(-320, 0), 0.3f).setEase(LeanTweenType.easeOutBack);
            yield return new WaitForSecondsRealtime(2.5f);
            //Text
            char[] characters = usedTime.ToCharArray();
            currentLetters = "";
            for (int i = 0; i < characters.Length; i++)
            {
                currentLetters += characters[i];
                timeText.text = currentLetters;
                AudioHandler.instance.newSound(type, transform.position, 2, 1 + (0.1f * i), false, false, 0);
                yield return new WaitForSecondsRealtime(0.1f);
            }
            AudioHandler.instance.newSound(ding, transform.position, 2, 1, false, false, 0);
            yield return new WaitForSecondsRealtime(0.5f);
            //Rank
            string rank = "0";
            if (time < 220) { rank = "A+"; }
            if (time < 270 && time > 220) { rank = "B"; }
            if (time < 350 && time > 270) { rank = "C-"; }
            if (time > 350) { rank = "Super F"; }
            rankActualText.text = ("Rank\n" + rank);
            LeanTween.scale(rankText, Vector3.one, 0.3f).setEase(LeanTweenType.easeOutBack);
            AudioHandler.instance.newSound(ding, transform.position, 2, 1.5f, false, false, 0);
            yield return new WaitForSecondsRealtime(1);
            LeanTween.scale(resetButton, Vector3.one, 0.3f).setEase(LeanTweenType.easeOutBack);
        }
        else 
        { 
            winCam.enabled = false;
            winScreen.SetActive(false);
        }
    }
}
