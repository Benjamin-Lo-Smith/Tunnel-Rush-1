//Written by Ben Smith | 10/29/26 | 8PM

using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuPlayer : MonoBehaviour
{
    public float moveSpeed = 60f;
    public float jumpForce = 40f;
    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    
    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal"); //Allows the player to use a/d or leftArrow/rightArrow for moving left and right.
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) //For some reason I can't use the unity event system for this, because it's in a different scene. Weird.
        {
            Debug.Log("Jumped");
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            Debug.Log("Fast Fall Activate");
            Physics.gravity = new Vector3(0, -100f, 0);
        }
        if (Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.DownArrow))
        {
            Debug.Log("Fast Fall Deactivate");
            Physics.gravity = new Vector3(0, -9.81f, 0); //resets gravity
        }
    }
    
}
