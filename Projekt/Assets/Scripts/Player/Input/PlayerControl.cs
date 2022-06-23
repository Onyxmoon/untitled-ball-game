using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class PlayerControl : MonoBehaviour
{
    // Player metrics
    private Rigidbody _rigidbody;
    private Collider _collider;
    private float _currentJumpForce;

    // Player properties
    [Range(0.0f, 1.0f)] public float colliderContactOffset = 0.01f;

    // Camera metrics
    private PlayerCameraControl _playerCameraControl;

    // Movement metrics
    private bool _isMoving = false;
    private float _movementX, _movementY;

    // Movement parameter properties
    [Range(0.0f, 15.0f)] public float speedFactor = 5;
    [Range(0.0f, 1.0f)] public float breakFactor = 0.25f;
    [Range(0.0f, 2.0f)] public float dynamicCameraRotationSpeed = 2f;

    // Jumping metrics
    private bool _isJumping = false;
    private float _elapsedJumpActionTime = 0;

    // Jumping parameter properties
    [Range(0.0f, 15.0f)] public float maxJumpingForce = 12;
    [Range(0.0f, 2.0f)] public float maxJumpingTime = 0.2f;

    // Wall jump metrics
    private bool _canWallJump = false;
    private Collision _lastCollision = null;
    

    // Start is called before the first frame update
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
        _collider.contactOffset = colliderContactOffset;
        
        if (TryGetComponent(out PlayerCameraControl cameraControl))
        {
            _playerCameraControl = cameraControl;
        }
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
            _isMoving = true;
            _movementX = movementVector.x * 50;
            _movementY = movementVector.y * 50;
        }
        else if (context.performed)
        {
            _movementX = movementVector.x;
            _movementY = movementVector.y;
        }
        else if (context.canceled)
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
            _currentJumpForce = maxJumpingForce * 0.2f;
            _isJumping = true;
            _elapsedJumpActionTime = 0;
        }
        else if (context.performed && _isJumping)
        {
            _currentJumpForce = maxJumpingForce * 0.05f;
        }
        else if (context.canceled)
        {
            _isJumping = false;
            _currentJumpForce = 0;
            _movementX = 0;
            _movementY = 0;
        }

        // Wall jump
        if (context.started && !IsGrounded() && _canWallJump)
        {
            if (_lastCollision.GetContacts(new ContactPoint[1]) > 0)
            {
                _rigidbody.AddForce(_lastCollision.GetContact(0).normal 
                                    * Mathf.Min(_rigidbody.velocity.magnitude, 2)
                                    * (maxJumpingForce * 0.4f), ForceMode.Impulse);
            }

        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (GameManager.Instance.IsLevelPaused)
            {
                GameManager.Instance.LevelUnpaused();
            }
            else
            {
                GameManager.Instance.LevelPaused();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Allow Walljump"))
        {
            _canWallJump = true;
            _lastCollision = collision;
        }
    }

    private void OnCollisionExit(Collision other)
    {
        if (other.collider.CompareTag("Allow Walljump"))
        {
            _canWallJump = false;
            _lastCollision = null;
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
        #region Move the ball

        // Move the ball when it is grounded
        if (IsGrounded())
        {
            // Direction
            Vector3 movement;
            switch (_playerCameraControl.cameraMode)
            {
                case PlayerCameraControl.Mode.Static:
                    movement = new Vector3(_movementX, 0.0f, _movementY);
                    break;
                case PlayerCameraControl.Mode.FixedCameraDirection:
                    movement = Quaternion.Euler(0, _playerCameraControl.cameraOrbit.x, 0) *
                               new Vector3(_movementX, 0.0f, _movementY);
                    break;
                case PlayerCameraControl.Mode.DynamicCameraDirection:
                    _playerCameraControl.cameraOrbit.x += _movementX * dynamicCameraRotationSpeed;
                    _rigidbody.velocity = Quaternion.Euler(0, _movementX * dynamicCameraRotationSpeed, 0) * 
                                          _rigidbody.velocity;
                    movement = Quaternion.Euler(0, _playerCameraControl.cameraOrbit.x, 0) *
                               new Vector3(0.0f, 0.0f, _movementY);
                    break;
                default:
                    movement = new Vector3(_movementX, 0.0f, _movementY);
                    break;
            }

            // If direction delta >= 25 degrees, else normal force
            if (Mathf.Abs(Vector3.Angle(movement, _rigidbody.velocity)) > 25)
            { 
                // increase force for smooth & fast direction change depending on the angle 
                float turnSpeedFactor = Mathf.Lerp(0.1f, speedFactor, Mathf.InverseLerp(0.0f, 180f,
                    Mathf.Abs(Vector3.Angle(movement, _rigidbody.velocity))));
                _rigidbody.AddForce(movement * speedFactor * turnSpeedFactor);
            }
            else
            {
                _rigidbody.AddForce(movement * speedFactor);
            }
        }

        #endregion


        #region More abrupt slow down

        // Slow down ball when no key is pressed
        if (!_isMoving && !_isJumping && IsGrounded() && _rigidbody.velocity.magnitude > 0)
        {
            _rigidbody.velocity *= 0.90f;
            _rigidbody.angularVelocity *= 0.90f;
        }

        #endregion


        #region Jumping

        if (_isJumping == true)
        {
            _rigidbody.AddForce(0, _currentJumpForce, 0, ForceMode.Impulse);
            _elapsedJumpActionTime += Time.deltaTime;
        }

        if (_elapsedJumpActionTime > maxJumpingTime)
        {
            _isJumping = false;
            _elapsedJumpActionTime = 0;
        }

        #endregion
    }

    #region Utilities

    private bool IsGrounded()
    {
        var distanceToFloor = _collider.bounds.extents.y;
        var position = transform.position;
        Debug.DrawRay(position, -Vector3.up * (distanceToFloor + 0.15f));
        return Physics.Raycast(position, -Vector3.up, distanceToFloor + 0.15f);
    }

    #endregion
}