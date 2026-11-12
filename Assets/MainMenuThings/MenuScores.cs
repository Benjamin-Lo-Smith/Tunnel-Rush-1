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
            scoreText.text = "Score: " + score.ToString(); //converts the int to a string
            if (counter == 0) //goes to second placement
            {
                transform.position = new Vector3(226f, 109f, 35f);
                counter += 1;
            }
            else if (counter == 1) //goes to third placement
            {
                transform.position = new Vector3(396f, 29f, 35f);
                counter += 1;
            }
            else if (counter == 2) //goes to fourth placement
            {
                transform.position = new Vector3(747f, 68f, 35f);
                counter += 1;
            }
            else if (counter == 3) //goes to fifth placement
            {
                transform.position = new Vector3(847f, 140f, 35f);
                counter += 1;
            }
            else if (counter == 4) //goes to goes to sixth placement
            {
                transform.position = new Vector3(721f, 237f, 35f);
                counter += 1;
            }
            else if (counter == 5) //goes to seventh placement
            {
                transform.position = new Vector3(417f, 303f, 35f);
                counter += 1;
            }
            else if (counter == 6) //goes to first & eighth placement
            {
                transform.position = new Vector3(90f, 275f, 35f);
                counter = 0; //because this is the starting position, it makes a looping cycle.
            }
        }
    }
}
