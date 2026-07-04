using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public AudioSource theMusic;

    public bool startPlaying;

    public float speed;

    public bool hasStarted;


    public int currentScore;

    public int scorePerNote;

    public int scorePerGoodNote;

    public int scorePerPerfectNote;

    public int currentMultiplier;

    public int multiplierTracker;

    public int[] multiplierThreshold;


    public Text scoreText;

    public Text multiText;

    public float totalNotes;

    public float normalHits;

    public float goodHits;

    public float perfectHits;

    public float missedHits;


    public GameObject resultsScreen;

    public Text percentHitText, normalsText, goodsText, perfectsText, missesText, rankText, finalScoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    void Start()
    { 
        scorePerNote = 100;
        scorePerGoodNote = 125;
        scorePerPerfectNote = 150;
        currentMultiplier = 1;
        currentScore = 0;
        
        scoreText.text = "Score: 0";
        multiText.text = "Multiplier: x1";

        totalNotes = MasterLoader.Instance.noteLoader.beatmap.notes.Count;
        theMusic = MasterLoader.Instance.musicLoader.musicSource;

    }

    // Update is called once per frame
    void Update()
    {
        if (!startPlaying)
        {
            if (MasterLoader.Instance.finishLoading)
            {
                startPlaying = true;
                hasStarted = true;


                theMusic.Play();
            }

        }
        else
        {
            if (!theMusic.isPlaying && !resultsScreen.activeInHierarchy)
            {
                resultsScreen.SetActive(true);

                normalsText.text = normalHits.ToString();
                goodsText.text = goodHits.ToString();
                perfectsText.text = perfectHits.ToString();
                missesText.text = missedHits.ToString();

                float totalHit = normalHits + goodHits + perfectHits;
                float percentHit = (totalHit / totalNotes) * 100f;

                percentHitText.text = percentHit.ToString("F1") + "%";

                string rankVal = "F";

                if (percentHit > 40)
                {
                    rankVal = "D";
                    if(percentHit > 55)
                    {
                        rankVal = "C";
                        if (percentHit > 70)
                        {
                            rankVal = "B";
                            if (percentHit > 85)
                            {
                                rankVal = "A";
                                if (percentHit > 95)
                                {
                                    rankVal = "S";
                                }
                            }
                        }
                    }
                }

                rankText.text = rankVal;
                finalScoreText.text = currentScore.ToString();


            }
        }
    }

    public void NoteHit()
    {
        Debug.Log("Note Hit at "+instance.theMusic.time);  


        if (currentMultiplier - 1 < multiplierThreshold.Length)
        {
            multiplierTracker++;

            if (multiplierThreshold[currentMultiplier - 1] <= multiplierTracker)
            {
                multiplierTracker = 0;
                currentMultiplier++;
            }

            multiText.text = "Multiplier: x" + currentMultiplier;

            //currentScore += scorePerNote * currentMultiplier; 
            scoreText.text = "Score: " + currentScore;
            //Debug.Log("Note Hit add "+ currentScore);

        }
    }

    public void NormalHit()
    {
        currentScore += scorePerNote * currentMultiplier;
        NoteHit();

        normalHits++;
    }

    public void GoodHit()
    {
        currentScore += scorePerGoodNote * currentMultiplier;
        NoteHit();

        goodHits++;
    }
    public void PerfectHit()
    {
        currentScore += scorePerPerfectNote * currentMultiplier;
        NoteHit();

        perfectHits++;
    }

    public void NoteMiss()
    {
        Debug.Log("Note Miss");

        //multiplierTracker = 0;
        //currentMultiplier = 1;w
        multiText.text = "Multiplier: x" + currentMultiplier;

        missedHits++;
    }
}
