//Written by Ben Smith | 10/8/26 | 4PM

using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    public float time;
    public TextMeshProUGUI timerText;

    void Update()
    {
        time += Time.deltaTime;
        timerText.text = Mathf.Floor(time).ToString(); //makes the time display only whole numbers
    }
}
