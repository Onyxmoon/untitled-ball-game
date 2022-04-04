using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBallControl : MonoBehaviour
{
    private Rigidbody rigidbody;
    private float movementX, movementY;
    private float originalDrag;
    [Range(0.0f,15.0f)]
    public float speedFactor = 1;
    [Range(0.0f,1.0f)]
    public float breakFactor = 0.25f;
    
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

        // Check for context state
        if (context.started)
        {
            Debug.Log("START");
            rigidbody.drag = originalDrag;
            movementX = movementVector.x * 50;
            movementY = movementVector.y * 50;
        } else if (context.performed)
        {
            Debug.Log("PERFORM");
            movementX = movementVector.x;
            movementY = movementVector.y;
        } else if (context.canceled)
        {
            Debug.Log("CANCEL");
            movementX = movementVector.x * 0.1f;
            movementY = movementVector.y * 0.1f;
            rigidbody.drag = speedFactor < 2 ? 5 : 5 * (speedFactor * breakFactor);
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
