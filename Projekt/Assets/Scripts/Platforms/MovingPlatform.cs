using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    public Vector3 startPosPath = new Vector3(0, 0, 0);
    public Vector3 endPosPath = new Vector3(0, 0, 0);
    public Vector3 movementTime = new Vector3(0, 0, 0);

    public bool easeInOut;
    public bool easeInMiddle;


    [Range(0.0f, 1.0f)]
    public float platformStartingPosition = 0.0f;
    
    private Rigidbody rb;
    
    private Vector3 lowPos = new Vector3(0, 0, 0);
    private Vector3 highPos = new Vector3(0, 0, 0);
    private Vector3 distances = new Vector3(0, 0, 0);

    private AnimationCurve positionCurve;
    private Vector3 elapsedTime = new Vector3(0, 0, 0);
    private Vector3 evaluatedSpeed = new Vector3(0, 0, 0);
    private Vector3 internalMovement;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        initLowPosHighPost();
        distances.x = Mathf.Abs(highPos.x - lowPos.x);
        distances.y = Mathf.Abs(highPos.y - lowPos.y);
        distances.z = Mathf.Abs(highPos.z - lowPos.z);

        // Setting the Position the platform will start in by adjusting the time it is starting with
        elapsedTime = new Vector3(platformStartingPosition * movementTime.x, platformStartingPosition * movementTime.y, platformStartingPosition * movementTime.z);
        
        if(easeInOut) {
            if(easeInMiddle)
            {   
                
                float middleTangent = 0.5f;
                float middleWeight = 1.0f/3.0f;
                Keyframe[] keyframes = new Keyframe[3];
                keyframes[0] = new Keyframe(0.0f, 0.0f);
                keyframes[1] = new Keyframe(0.5f, 0.5f);
                keyframes[2] = new Keyframe(1.0f, 1.0f);
                keyframes[0].weightedMode = WeightedMode.Both;
                keyframes[1].weightedMode = WeightedMode.Both;
                keyframes[2].weightedMode = WeightedMode.Both;
                keyframes[1].inTangent = middleTangent;
                keyframes[1].outTangent = middleTangent;
                keyframes[1].inWeight = middleWeight;
                keyframes[1].outWeight = middleWeight;

                positionCurve = new AnimationCurve(keyframes);
            } else if (!easeInMiddle){
                positionCurve = AnimationCurve.EaseInOut(0.0f, 0.0f, 1.0f, 1.0f);
            }
            
        }
        else if(!easeInOut) {
            positionCurve = AnimationCurve.Linear(0.0f, 0.0f, 1.0f, 1.0f);
        }
        positionCurve.preWrapMode = WrapMode.PingPong;
        positionCurve.postWrapMode = WrapMode.PingPong;


    }

    void Update()
    {
        
    }
    void FixedUpdate()
    {
        // Preventing the platform to evaluate Movement with the Speed 0 even if the movement is 0 itself.
        if(movementTime.x != 0) {
        evaluatedSpeed.x = Mathf.Abs(elapsedTime.x/movementTime.x);
        }
        if(movementTime.y != 0) {
        evaluatedSpeed.y = Mathf.Abs(elapsedTime.y/movementTime.y);
        }
        if(movementTime.z != 0) {
        evaluatedSpeed.z = Mathf.Abs(elapsedTime.z/movementTime.z);
        }

        // Resetting elapsed Times after a full loop to prevent them to go to infinity
        if(evaluatedSpeed.x >= 2.0f){
            elapsedTime.x = elapsedTime.x - (2.0f * Mathf.Abs(movementTime.x));
        }
        if(evaluatedSpeed.y >= 2.0f){
            elapsedTime.y = elapsedTime.y - (2.0f * Mathf.Abs(movementTime.y));
        }
        if(evaluatedSpeed.z >= 2.0f){
            elapsedTime.z = elapsedTime.z - (2.0f * Mathf.Abs(movementTime.z));
        }
        
        
        internalMovement.x = positionCurve.Evaluate(evaluatedSpeed.x) * distances.x;
        internalMovement.y = positionCurve.Evaluate(evaluatedSpeed.y) * distances.y;
        internalMovement.z = positionCurve.Evaluate(evaluatedSpeed.z) * distances.z;
        rb.MovePosition(lowPos + internalMovement);
        elapsedTime.x += Time.deltaTime;
        elapsedTime.y += Time.deltaTime;
        elapsedTime.z += Time.deltaTime;
        
    }



    void initLowPosHighPost()
    {   
        Vector3 currentPos = transform.position;
        lowPos.x = startPosPath.x < endPosPath.x ? startPosPath.x : endPosPath.x;
        lowPos.y = startPosPath.y < endPosPath.y ? startPosPath.y : endPosPath.y;
        lowPos.z = startPosPath.z < endPosPath.z ? startPosPath.z : endPosPath.z;
        lowPos = lowPos + currentPos;
        highPos.x = startPosPath.x < endPosPath.x ? endPosPath.x : startPosPath.x;
        highPos.y = startPosPath.y < endPosPath.y ? endPosPath.y : startPosPath.y;
        highPos.z = startPosPath.z < endPosPath.z ? endPosPath.z : startPosPath.z;
        highPos = highPos + currentPos;
    }
    public Vector3 getLowPos()
    {
        initLowPosHighPost();
        return lowPos;
    }
    public Vector3 getHighPos()
    {
        initLowPosHighPost();
        return highPos;
    }
}
