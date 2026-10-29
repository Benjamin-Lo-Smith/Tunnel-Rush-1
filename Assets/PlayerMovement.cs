//Written by Ben Smith, 10/29/26 | 1PM

using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{
    private bool bottomLeft = false;
    private bool bottomCenter = true;   
    private bool bottomRight = false;
    private bool topLeft = false;
    private bool topCenter = false;
    private bool topRight = false;
    public double positionZ = 0.0;


    //if the player presses the Left Arrow Key
    public void Left(InputAction.CallbackContext cntxLeft) //cntx means context
    {
        if (cntxLeft.started)
        {
            Debug.Log("LeftMove " + cntxLeft.phase); //reports if Left was inputed                                
            if (bottomCenter)
            {
                bottomCenter = false;
                bottomLeft = true;
                //player teleports to bottom left cords
            }
            else if (bottomLeft)
            {
                bottomLeft = false;
                topRight = true;
                //player teleports to top right cords
            }
            else if (topRight)
            {
                topRight = false;
                topCenter = true;
                //player teleports to top center cords
            }
            else if (topCenter)
            {
                topCenter = false;
                topLeft = true;
                //player teleports to top left cords
            }
            else if (topLeft)
            {
                topLeft = false;
                bottomRight = true;
                //player teleports to bottom right cords
            }
            else if (bottomRight)
            {
                bottomRight = false;
                bottomCenter = true;
                //player teleports to bottom center cords
            }
        }
    }

    //if the player presses the Right Arrow Key
    public void Right(InputAction.CallbackContext cntxRight)
    {
        if (cntxRight.started)
        {
            Debug.Log("RightMove " + cntxRight.phase);
            if (bottomCenter)
            {
                bottomCenter = false;
                bottomRight = true;
                //player teleports to bottom left cords
            }
            else if (bottomRight)
            {
                bottomRight = false;
                topLeft = true;
                //player teleports to top left cords
            }
            else if (topLeft)
            {
                topLeft = false;
                topCenter = true;
                //player teleports to top center cords
            }
            else if (topCenter)
            {
                topCenter = false;
                topRight = true;
                //player teleports to top left cords
            }
            else if (topRight)
            {
                topRight = false;
                bottomLeft = true;
                //player teleports to bottom right cords
            }
        }
        
        
    }

    //public void TR()
    //{
        //positionZ = positionZ.
    //}

}
