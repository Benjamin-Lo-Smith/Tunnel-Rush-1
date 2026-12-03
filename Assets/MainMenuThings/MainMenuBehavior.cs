//Written by Ben Smith | 10/29/26 | 8PM

using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void EnterGame()
    {
        SceneManager.LoadScene("tunnelrush");
    }

    public void QuitGame()
    {
        Application.Quit(); //this only works for downloaded games, so not in just unity.
    }
}
