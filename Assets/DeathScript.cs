//Written by Ben Smith | 11/4/26 | 6PM
//This script is directly tied to the Player (as of 11/12/26)

using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScript : MonoBehaviour
{
    [SerializeField]
    GameObject DeathMenu;

    public static bool isDead;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DeathMenu.SetActive(false);
        isDead = false;
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider collision)
    {
        //NOTE: anything meant to kill the player, need to be equipped with the custom made tag 'Damage'
        if (collision.gameObject.tag == "Damage") //if player colides with object, kill player
        {
            Time.timeScale = 0f;
            isDead = true;
            DeathMenu.SetActive(true);
        }
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        DeathMenu.SetActive(false);
        SceneManager.LoadScene("tunnelrush");
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        DeathMenu.SetActive(false);
        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit(); //this only works for downloaded games, so not in unity.
    }

}
