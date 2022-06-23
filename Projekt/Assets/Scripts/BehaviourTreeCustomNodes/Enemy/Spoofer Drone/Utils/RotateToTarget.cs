using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
public class RotateToTarget
{
    public static Quaternion RotateThisToTarget(Transform thisTransform, Vector3 targetPosition, float maxRotationDelta, float weight)
    {
        Vector3 thisPosition = thisTransform.position;
        Quaternion thisRotation = thisTransform.rotation;
        Vector3 spooferDirection = thisRotation * Vector3.forward;
        Vector3 targetDirection = targetPosition-thisPosition;
        Quaternion fullRotationFromToTarget = new Quaternion();
        fullRotationFromToTarget.SetFromToRotation(spooferDirection, targetDirection);
        Quaternion maxDegreeRotation = Quaternion.RotateTowards(thisRotation, fullRotationFromToTarget*thisRotation, maxRotationDelta);
        Quaternion weightedRotation = Quaternion.Slerp(new Quaternion(), maxDegreeRotation, weight);
        return weightedRotation;
    }
    public static Quaternion RotateThisToTargetDelta(Transform thisTransform, Vector3 targetPosition, float maxRotationDelta, float weight)
    {
        Vector3 thisPosition = thisTransform.position;
        Quaternion thisRotation = thisTransform.rotation;
        Vector3 spooferDirection = thisRotation * Vector3.forward;
        Vector3 targetDirection = targetPosition-thisPosition;
        Quaternion fullRotationFromToTarget = new Quaternion();
        fullRotationFromToTarget.SetFromToRotation(spooferDirection, targetDirection);
        Quaternion maxDegreeRotation = Quaternion.RotateTowards(new Quaternion(), fullRotationFromToTarget, maxRotationDelta);
        Quaternion weightedRotation = Quaternion.Slerp(new Quaternion(), maxDegreeRotation, weight);
        return weightedRotation;
    }
}
