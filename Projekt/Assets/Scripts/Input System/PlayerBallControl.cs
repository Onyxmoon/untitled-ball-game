using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBallControl : MonoBehaviour
{
    // Player metric properties
    private Rigidbody _rigidbody;
    private Collider _collider;
    private float currentJumpForce;
    
    // Movement metrics
    private bool _isMoving = false;
    private float _movementX, _movementY;
    // Movement parameter properties
    [Range(0.0f, 15.0f)] 
    public float speedFactor = 1;
    [Range(0.0f, 1.0f)] 
    public float breakFactor = 0.25f;
    
    // Jumping metrics
    private bool _isJumping = false;
    private float _elapsedJumpActionTime = 0;
    private bool _canWallJump = false;
    // Jumping parameter properties
    [Range(0.0f,15.0f)]
    public float maxJumpingForce = 12;
    [Range(0.0f,2.0f)]
    public float maxJumpingTime = 0.2f;
    
    // Start is called before the first frame update
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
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
        if (context.started && IsGrounded())
        {
            _isMoving = true;
            _movementX = movementVector.x * 50;
            _movementY = movementVector.y * 50;
        }
        else if (context.performed && IsGrounded())
        {
            _movementX = movementVector.x;
            _movementY = movementVector.y;
        }
        else if (context.canceled && IsGrounded())
        {
            _movementX = 0;
            _movementY = 0;
        }
        
        if (!context.action.inProgress)
        {
            _isMoving = false;
        }
    }

    /// <summary>
    /// Callback for basic player jump
    /// </summary>
    /// <param name="context">Information provided to action callbacks about what triggered an action.</param>
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started && IsGrounded())
        {
            currentJumpForce = maxJumpingForce * 0.2f;
            _isJumping = true;
            _elapsedJumpActionTime = 0;
        } else if (context.performed && _isJumping)
        {
            currentJumpForce = maxJumpingForce * 0.05f;
        } else if (context.canceled)
        {
            _isJumping = false;
            currentJumpForce = 0;
            _movementX = 0;
            _movementY = 0;
        }

        if (context.started && !IsGrounded() && _canWallJump)
        {
            Debug.Log("WALL JUMP POSSIBLE");
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other);
        if (other.tag == "Allowed Walljump")
        {
            _canWallJump = true;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Allowed Walljump")
        {
            _canWallJump = false;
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

    private void Update()
    {
        
        
    }

    private void FixedUpdate()
    {
        var movement = new Vector3(_movementX, 0.0f, _movementY);
        _rigidbody.AddForce(movement * speedFactor);
        
        if (!_isMoving && !_isJumping && IsGrounded() && _rigidbody.velocity.magnitude > 0)
        {
            _rigidbody.velocity *= 0.90f;
        }
        
        if (_isJumping == true)
        {
            _rigidbody.AddForce(0, currentJumpForce, 0, ForceMode.Impulse);
            _elapsedJumpActionTime += Time.deltaTime;
        }
        if (_elapsedJumpActionTime > maxJumpingTime)
        {
            _isJumping = false;
            _elapsedJumpActionTime = 0;
        }
    }

    #region Utilities

    private bool IsGrounded()
    {
        var distanceToFloor = _collider.bounds.extents.y;
        var position = transform.position;
        Debug.DrawRay(position, -Vector3.up * (distanceToFloor + 0.1f));
        return Physics.Raycast(position, -Vector3.up, distanceToFloor + 0.1f);
    }

    #endregion
    
}