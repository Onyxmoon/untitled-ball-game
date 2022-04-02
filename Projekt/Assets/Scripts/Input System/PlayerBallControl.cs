using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBallControl : MonoBehaviour
{
    private Rigidbody rigidbody;
    private float movementX, movementY;
    [Range(0.0f,15.0f)]
    public float speedFactor = 1;
    
    // Start is called before the first frame update
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    /// <summary>
    /// Callback for basic player movement
    /// </summary>
    /// <param name="context">Information provided to action callbacks about what triggered an action.</param>
    public void OnMove(InputAction.CallbackContext context)
    {
        var movementVector = context.ReadValue<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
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
