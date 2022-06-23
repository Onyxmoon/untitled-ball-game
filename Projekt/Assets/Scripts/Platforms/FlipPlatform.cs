using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class FlipPlatform : MonoBehaviour
{
    public float maxAngle = 45;
    
    private void Update()
    {
        var localEulerAngles = transform.localEulerAngles;
        localEulerAngles.Set(ClampAngle(localEulerAngles.x, -maxAngle, maxAngle), 
            localEulerAngles.y, 
            localEulerAngles.z);
        
        transform.localRotation = Quaternion.Euler(localEulerAngles);
    }
    
    private static float ClampAngle(float angle, float from, float to)
    {
        if (angle < 0f) angle = 360 + angle;
        return angle > 180f ? Mathf.Max(angle, 360+from) : Mathf.Min(angle, to);
    }
}
