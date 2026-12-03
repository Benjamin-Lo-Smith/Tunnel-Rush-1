//Written by Ben Smith, 10/29/26 | 1PM

using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{
    private bool bottomLeft = false;
    private bool bottomCenter = true;   //Default starting place
    private bool bottomRight = false;

    private bool farRight = false;
    private bool topRight = false;
    private bool topCenter = false;
    private bool topLeft = false;

    private bool farLeft = false;
    public float positionZ { get; private set; } = 11.34f;
    


    //if the player presses the Left Arrow Key / 'A'
    public void Left(InputAction.CallbackContext cntxLeft) //cntx means context
    {
        if (cntxLeft.started && !PauseMenuBehavior.isPaused && !DeathScript.isDead)
        {
            Debug.Log("LeftMove " + cntxLeft.phase); //reports if Left Key was inputed                                
            if (bottomCenter)
            {
                bottomCenter = false; //sets the last position to false
                bottomLeft = true; //sets the new position to true
                BottomLeft(); //exucutes the teleportion to the new position
            }
            else if (bottomLeft)
            {
                bottomLeft = false;
                farLeft = true;
                FarLeft();
            }
            else if (farLeft)
            {
                farLeft = false;
                topLeft = true;
                TopLeft();
            }
            else if (topLeft)
            {
                topLeft = false;
                topCenter = true;
                TopCenter();
            }
            else if (topCenter)
            {
                topCenter = false;
                topRight = true;
                TopRight();
            }
            else if (topRight)
            {
                topRight = false;
                farRight = true;
                FarRight();
            }
            else if (farRight)
            {
                farRight = false;
                bottomRight = true;
                BottomRight();
            }
            else if (bottomRight)
            {
                bottomRight = false;
                bottomCenter = true;
                BottomCenter();
            }
        }
    }

    //if the player presses the Right Arrow Key / 'D'
    public void Right(InputAction.CallbackContext cntxRight)
    {
        if (cntxRight.started && !PauseMenuBehavior.isPaused && !DeathScript.isDead)
        {
            Debug.Log("RightMove " + cntxRight.phase);
            if (bottomCenter)
            {
                bottomCenter = false;
                bottomRight = true;
                BottomRight();
            }
            else if (bottomRight)
            {
                bottomRight = false;
                farRight = true;
                FarRight();
            }
            else if (farRight)
            {
                farRight = false;
                topRight = true;
                TopRight();
            }
            else if (topRight)
            {
                topRight = false;
                topCenter = true;
                TopCenter();
            }
            else if (topCenter)
            {
                topCenter = false;
                topLeft = true;
                TopLeft();
            }
            else if (topLeft)
            {
                topLeft = false;
                farLeft = true;
                FarLeft();
            }
            else if (farLeft)
            {
                farLeft = false;
                bottomLeft = true;
                BottomLeft();
            }
            else if (bottomLeft)
            {
                bottomLeft = false;
                bottomCenter = true;
                BottomCenter();
            }
        }
    }

    //if the player presses the Up Arrow Key / 'W' / Spacebar
    public void Jump(InputAction.CallbackContext cntxJump) //I don't actually know if the cntx need different names, just playing it safe
    {
        if (cntxJump.started && !PauseMenuBehavior.isPaused && !DeathScript.isDead)
        {
            Debug.Log("Jump " + cntxJump.phase);
            if (bottomCenter)
            {
                bottomCenter = false;
                topCenter = true;
                TopCenter();
            }
            else if (bottomRight)
            {
                bottomRight = false;
                topLeft = true;
                TopLeft();
            }
            else if (farRight)
            {
                farRight = false;
                farLeft = true;
                FarLeft();
            }
            else if (topRight)
            {
                topRight = false;
                bottomLeft = true;
                BottomLeft();
            }
            else if (topCenter)
            {
                topCenter = false;
                bottomCenter = true;
                BottomCenter();
            }
            else if (topLeft)
            {
                topLeft = false;
                bottomRight = true;
                BottomRight();
            }
            else if (farLeft)
            {
                farLeft = false;
                farRight = true;
                FarRight();
            }
            else if (bottomLeft)
            {
                bottomLeft = false;
                topRight = true;
                TopRight();
            }
        }
    }








    public void BottomCenter() //used when the player wishes to teleport to the bottom-center section of the tunnel
    {
        Debug.Log("Moved to Bottom Center");
        positionZ = transform.position.z; //this bit of code is actually defunct, but I'm leaving it because I see no reason not to.
        transform.position = new Vector3 (8.35f, -18.16f, 11.34f); //note for this and all the other transform.positions: The cords are very rough. Might need to be changed later.
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }
    public void BottomRight() //used when the player wishes to teleport to the bottom-right section of the tunnel
    {
        Debug.Log("Moved to Bottom Right");
        positionZ = transform.position.z;
        transform.position = new Vector3(1.6759f, -15.34f, 11.34f);
        transform.rotation = Quaternion.Euler(0, 0, -45f);
    }
    public void BottomLeft() //used when the player wishes to teleport to the bottom-left section of the tunnel
    {
        Debug.Log("Moved to Bottom Left");
        positionZ = transform.position.z;
        transform.position = new Vector3(14.66f, -15.34f, 11.34f);
        transform.rotation = Quaternion.Euler(0, 0, 45f);

    }
    public void FarLeft() //used when the player wishes to teleport to the far-left section of the tunnel
    {
        Debug.Log("Moving to Far Left");
        positionZ = transform.position.z;
        transform.position = new Vector3(17.72f, -8.7f, 11.34f);
        transform.rotation = Quaternion.Euler(0, 0, 90f);
    }
    public void TopCenter() //used when the player wishes to teleport to the top-center section of the tunnel
    {
        Debug.Log("Moved to Top Center");
        positionZ = transform.position.z;
        transform.position = new Vector3(8.35f, 0.75f, 11.34f);
        transform.rotation = Quaternion.Euler(0, 0, 180f);
    }
    public void TopRight() //used when the player wishes to teleport to the top-right section of the tunnel
    {
        Debug.Log("Moved to Top Right");
        positionZ = transform.position.z;
        transform.position = new Vector3(1.86f, -2.2f, 11.34f);
        transform.rotation = Quaternion.Euler(0, 0, -135f);
    }
    public void TopLeft() //used when the player wishes to teleport to the top-left section of the tunnel
    {
        Debug.Log("Moved to Top Left");
        positionZ = transform.position.z;
        transform.position = new Vector3(15.29f, -2.2f, 11.34f);
        transform.rotation = Quaternion.Euler(0, 0, 135f);
    }
    public void FarRight() //used when the player wishes to teleport to the far-right section of the tunnel
    {
        Debug.Log("Moving to Far Right");
        positionZ = transform.position.z;
        transform.position = new Vector3(-0.71f, -8.7f, 11.34f);
        transform.rotation = Quaternion.Euler(0, 0, -90f);
    }
}
