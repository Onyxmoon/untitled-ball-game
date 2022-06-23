using System;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.InputSystem;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class PlayerCameraControl : MonoBehaviour
{
    // Camera object prefab
    public Camera playerCameraPrefab;
    // Instantiated player camera 
    private Camera playerCamera;
    
    // Mode
    public Mode cameraMode = Mode.Static;
    
    [Header("Static camera settings")]
    // Orbit
    public Vector2 cameraOrbit = new Vector2(45, 45);
    private bool _canOrbit = false;
    
    [Header("Camera zoom")]
    // Radius
    public float cameraRadius = 7.5f;
    private float _cameraRadiusInitial;
    
    // Zoom
    private float _cameraZoomCurrent;
    private float _cameraZoomMax;
    public float cameraZoomSpeed = 2.0f;
    public float cameraZoomStep = 0.5f;
    public float cameraZoomMaxMagnification = 5;
    /// <summary>
    /// Player object size used to generate the minimum zoom level.
    /// </summary>
    public Vector3 playerSize = Vector3.one;


    private void Awake()
    {
        // Instantiate preconfigured player camera prefab 
        playerCamera = Instantiate(playerCameraPrefab,
            transform.position,
            Quaternion.identity);

        // Set current zoom to camera start radius
        _cameraRadiusInitial = cameraRadius;
        _cameraZoomCurrent = _cameraRadiusInitial;
        _cameraZoomMax = _cameraRadiusInitial + cameraZoomMaxMagnification;
        
        // Recover camera mode from player prefs
        if (PlayerPrefs.HasKey("Settings_Game_CameraMode"))
        {
            cameraMode = Enum.Parse<Mode>(PlayerPrefs.GetString("Settings_Game_CameraMode"));
        }
        
    }

    [SuppressMessage("ReSharper", "Unity.InefficientPropertyAccess")]
    private void LateUpdate()
    {
        #region Spherical Rotation

        // Ensure that camera cannot flip
        cameraOrbit.y = Mathf.Clamp(cameraOrbit.y, -90, 90);
        
        // The vertical rotation is the "steepness" of the camera angle looking down (or up) to the player. Its highest
        // point is directly above the player (90°), its lowest point is directly below the player (-90°). It is also
        // known as the polar angle, although it typically ranges between 0° and 180° where 0° points up and 180° 
        // points down.
        var verticalRotation = Quaternion.AngleAxis(cameraOrbit.y, Vector3.right);
        // The horizontal rotation is the angle on the Y axis, from which you look at the player object.
        var horizontalRotation = Quaternion.AngleAxis(cameraOrbit.x, Vector3.up);

        #endregion
        
        #region Zoom Smoothing
        // Recalculate the maximal zoom level based on the maximal magnification factor
        _cameraZoomMax = _cameraRadiusInitial + cameraZoomMaxMagnification;
        // Ensure the camera radius is within its set bounds.
        var minZoom = Mathf.Max(cameraZoomStep, playerSize.x, playerSize.y, playerSize.z);
        cameraRadius = Mathf.Clamp(cameraRadius, minZoom, _cameraZoomMax);
        // Smoothly zoom from the current zoom level to the desired zoom level.
        _cameraZoomCurrent = Mathf.Lerp(_cameraZoomCurrent, cameraRadius, cameraZoomSpeed * Time.deltaTime);
        
        #endregion

        // The camera position consists of the player's position and a delta vector that represents the relative
        // position difference between player and camera.
        
        // First, the vertical rotation needs to be applied so it can be rotated around the Y axis using the 
        // horizontal rotations. The zoom is applied to the whole delta vector.
        // Vector3.back is used as the base, because the camera should be behind the player, even though these are only
        // world coordinates.
        var positionDelta = horizontalRotation * verticalRotation * Vector3.back * _cameraZoomCurrent;
        playerCamera.transform.position = transform.position + positionDelta;
        playerCamera.transform.LookAt(transform);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="context"></param>
    public void OnZoom(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (context.ReadValue<float>() > 0)
            {
                cameraRadius -= cameraZoomStep;
            }
            else
            {
                cameraRadius += cameraZoomStep;
            }
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        if (context.performed && _canOrbit)
        {
            cameraOrbit += context.ReadValue<Vector2>();
        }
    }

    public void OnRightMouseClicked(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            _canOrbit = true;
        }
        else if (context.canceled)
        {
            _canOrbit = false;
        }
    }

    public void OnSwitchCameraMode(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            cameraMode = cameraMode.Next();
            PlayerPrefs.SetString("Settings_Game_CameraMode", cameraMode.ToString());
            PlayerPrefs.Save();
        }
    }
    
    public enum Mode
    {
        Static,
        FixedCameraDirection,
        DynamicCameraDirection
    }
}
