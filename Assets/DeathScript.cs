//Written by Ben Smith | 11/2/26 | 10AM

using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider collision)
    {
        //NOTE: the object called TestPlayer needs to be equipped with the built-in tag called 'Player'
        if (collision.gameObject.tag == "Player") //if player colides with object, kill player
        {
            SceneManager.LoadScene("DeathScreen"); //not currently linked to anything. Alternitivly, we could make a UI screen appear or just send the player to the MainMenu.
        }
    }

}
