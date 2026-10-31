//Written by Ben Smith | 10/29/26 | 10PM

using TMPro;
using UnityEngine;

public class MenuScore : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    private int score = 0;
    private int counter = 0;

    private void Start()
    {
        //NOTE: MenuScoreText (the canvas object) needs to be equipped with the tag called 'MenuScoreText'
        scoreText = GameObject.FindWithTag("MenuScoreText").GetComponent<TextMeshProUGUI>(); //sends the score amount to the textmesh.
    }

    private void OnTriggerEnter(Collider collision)
    {
        //NOTE: the object called MenuPlayer needs to be equipped with the built-in tag called 'Player'
        if(collision.gameObject.tag == "Player") //if player colides with object, increase score.
        {
            Debug.Log("Score go up");
            score += 1;
            scoreText.text = score.ToString(); //converts the int to a string
            if (counter == 0)
            {
                transform.position = new Vector3(645f, 385f, 35f);
                counter += 1;
            }
            else if (counter == 1)
            {
                transform.position = new Vector3(396f, 34f, 35f);
                counter += 1;
            }
            else if (counter == 2)
            {
                transform.position = new Vector3(659f, 225f, 35f);
                counter += 1;
            }
            else if (counter == 3)
            {
                transform.position = new Vector3(847f, 140f, 35f);
                counter += 1;
            }
            else if (counter == 4)
            {
                transform.position = new Vector3(90f, 275f, 35f);
                counter = 0; //this is the last position, so it resets.
            }
        }
    }
}
