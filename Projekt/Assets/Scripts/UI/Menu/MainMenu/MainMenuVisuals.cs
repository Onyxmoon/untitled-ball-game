using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class MainMenuVisuals : MonoBehaviour
{
    public GameObject playerCamera;
    public float moveSpeedFacor = 1, jumpForceFactor = 1, platformSpace = 1.5f;

    private readonly Queue<GameObject> _platforms = new();
    private Rigidbody _playerRigidbody;
    private Collider _playerCollider;
    private float _startXOffset;

    void Start()
    {
        _playerRigidbody = GetComponent<Rigidbody>();
        _playerCollider = GetComponent<Collider>();
        _startXOffset = playerCamera.transform.position.x;
    }

    void Update()
    {
        // Camera track
        var cameraPos = playerCamera.transform.position;
        cameraPos.x = transform.position.x + _startXOffset;
        playerCamera.transform.position = cameraPos;
        
    }

    private void FixedUpdate()
    {
        // Ball movement
        if (IsGrounded())
        {
            // Direction
            var movement = new Vector3(-1.0f, 0.0f, 0.0f);
            // If direction delta >= 25 degrees, else normal force
            _playerRigidbody.AddForce(movement * moveSpeedFacor);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Autopilot_Enter"))
        {
            // Get current platform
            var platform = other.gameObject.transform.parent;
            _platforms.Enqueue(platform.gameObject);
            
            // Setup following platform
            var newPosition = platform.position;
            newPosition.x = platform.transform.position.x - platform.GetComponent<Collider>().bounds.size.x - platformSpace;
            var newPlatform = Instantiate(platform, newPosition, Quaternion.identity);
            newPlatform.name = "Generated platform";
            
            // Clean up if necessary
            if (_platforms.Count >= 5)
            {
                Destroy(_platforms.Dequeue());
            }
        }
        else if (other.CompareTag("Autopilot_Jump"))
        {
            _playerRigidbody.AddForce(0, 1.0f * jumpForceFactor, 0, ForceMode.Impulse);
        }
    }

    #region Help methods

    private bool IsGrounded()
    {
        var distanceToFloor = _playerCollider.bounds.extents.y;
        var position = transform.position;
        return Physics.Raycast(position, -Vector3.up, distanceToFloor + 0.15f);
    }

    #endregion
}
