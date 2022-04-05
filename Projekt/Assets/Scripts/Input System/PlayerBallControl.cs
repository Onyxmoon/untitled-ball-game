using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBallControl : MonoBehaviour
{
    // Player properties
    private Rigidbody rigidbody;
    
    // Movement
    private float movementX, movementY;
    private float originalDrag;
    [Min(5)] 
    public float baseBreakDrag = 5;
    [Range(0.0f, 15.0f)] 
    public float speedFactor = 1;
    [Range(0.0f, 1.0f)] 
    float breakFactor = 0.25f;
    
    // Jumping
    [Range(0.0f,15.0f)]
    public float maxJumpingForce = 1;

    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        originalDrag = rigidbody.drag;
    }

    /// <summary>
    /// Callback for basic player movement
    /// </summary>
    /// <param name="context">Information provided to action callbacks about what triggered an action.</param>
    public void OnMove(InputAction.CallbackContext context)
    {
        // Get vector from input system
        var movementVector = context.ReadValue<Vector2>();

        Debug.Log(context);
        
        // Check for context state
        if (context.started)
        {
            rigidbody.drag = originalDrag;
            movementX = movementVector.x * 50;
            movementY = movementVector.y * 50;
        }
        else if (context.performed)
        {
            movementX = movementVector.x;
            movementY = movementVector.y;
        }
        else if (context.canceled)
        {
            movementX = movementVector.x * 0.1f;
            movementY = movementVector.y * 0.1f;
            rigidbody.drag = speedFactor < 2 ? baseBreakDrag : baseBreakDrag * (speedFactor * breakFactor);
        }
    }

    /// <summary>
    /// Callback for basic player jump
    /// </summary>
    /// <param name="context">Information provided to action callbacks about what triggered an action.</param>
    public void OnJump(InputAction.CallbackContext context)
    {
        Debug.Log(context);
        
        if (context.started)
        {
            rigidbody.AddForce(0, speedFactor, 0, ForceMode.Impulse);
        } else if (context.canceled)
        {
            var velocity = rigidbody.velocity;
            rigidbody.velocity = new Vector3(velocity.x, velocity.y * 0.25f, velocity.z);
        }
    }

    /// <summary>
    /// Callback for basic player view
    /// </summary>
    /// <param name="context">Information provided to action callbacks about what triggered an action.</param>
    public void OnView(InputAction.CallbackContext context)
    {
        Debug.Log(context);
    }

    private void FixedUpdate()
    {
        var movement = new Vector3(movementX, 0.0f, movementY);
        rigidbody.AddForce(movement * speedFactor);
    }
}