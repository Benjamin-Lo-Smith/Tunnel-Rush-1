//Written by Ben Smith | 10/8/26 | 4PM
//This script is directly tied to the canvas-text 'TimerScoreText', which is under the canvas 'GameHUD' (as of 11/12/26)

using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    public float time;
    public TextMeshProUGUI timerText;
    public float highScoreNumber = 0.0f;
    public TextMeshProUGUI highScoreTextPause;
    public TextMeshProUGUI highScoreTextDead;

    private void Start()
    {
        if (PlayerPrefs.HasKey("HighScore"))
        {
            highScoreNumber = PlayerPrefs.GetFloat("HighScore");
        }
        UpdateHighScore();
    }

    void Update()
    {
        if (!DeathScript.isDead)
        {
            time += Time.deltaTime; //only increases score if player has not died
        }
        
        timerText.text = "Score: " + Mathf.Floor(time).ToString(); //makes the time display only whole numbers

        if(DeathScript.isDead && time > highScoreNumber)
        {
            highScoreNumber = time;
            PlayerPrefs.SetFloat("HighScore", highScoreNumber);
            UpdateHighScore();
        }
    }
    void UpdateHighScore()
    {
        highScoreTextPause.text = Mathf.Floor(highScoreNumber).ToString(); //for the pause menu
        highScoreTextDead.text = Mathf.Floor(highScoreNumber).ToString(); //for the death menu
    }
}