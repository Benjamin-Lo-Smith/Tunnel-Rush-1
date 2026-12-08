//Written by Ben Smith | 10/8/26 | 4PM
//This script is directly tied to the canvas-text 'TimeScoreText', which is under the canvas 'GameHUD' (as of 11/12/26)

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
    public void ResetHighScore() //this is tied to button in the pause menu 'ResetScoreButton'
    {
        //there is currently a bug where if you pause the game, reset the score, then quit without unpausing, the next time you open the game the score will be set to 1 instead of 0.
        //(cont.) I don't know why this happens, but I also don't feel it's that big a deal as the lowest score you can actually get is 7.
        PlayerPrefs.DeleteKey("HighScore");
        highScoreNumber = 0f;
        UpdateHighScore();
    }
}