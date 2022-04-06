using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Vector3 speed = new Vector3(0, 0, 0);
    public Vector3 pathLength = new Vector3(0, 0, 0);
    [Range(0.001f, 1.0f)]
    public float easeInOutRange = 0.1f;
    
    private Rigidbody rb;
    
    private Vector3 internalSpeedModifier = new Vector3(1.0f, 1.0f, 1.0f);
    private Vector3 internalSpeed;
    private Vector3 lowPos = new Vector3(0, 0, 0);
    private Vector3 highPos = new Vector3(0, 0, 0);


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        initLowPosHighPost();


    }

    void Update()
    {
        
    }
    void FixedUpdate()
    {
        Vector3 currentPosition = transform.position;
        Vector3 EaseModifier = new Vector3(1, 1, 1);
        // X
        // TODO: function for negative movement (endPos < OriginPos)
        if (currentPosition.x >= highPos.x)
        {
            // X Max
            internalSpeedModifier.x = -1.0f;
        }
        if (currentPosition.x <= lowPos.x)
        {
            //X Min
            internalSpeedModifier.x = 1.0f;
        }
        if (currentPosition.x <= lowPos.x +(easeInOutRange * pathLength.x * 0.5f))
        {
            EaseModifier.x = (currentPosition.x - lowPos.x) / (pathLength.x * easeInOutRange / 0.5f);
        }
        if (currentPosition.x >= highPos.x - (easeInOutRange * pathLength.x / 0.5f))
        {
            EaseModifier.x = (highPos.x - currentPosition.x) / (pathLength.x * easeInOutRange / 0.5f);
        }
        float test = (Mathf.Abs(0.5f * Mathf.Sin((0.5f) * Mathf.PI * EaseModifier.x))) +0.5f;
        internalSpeed.x = test * internalSpeedModifier.x * speed.x;
        Debug.Log(test);
        // TODO: Prevent it from going over the maximum and minimum
        rb.MovePosition(currentPosition + internalSpeed);
    }



    void initLowPosHighPost()
    {
        lowPos.x = pathLength.x > 0.0f ? transform.position.x : transform.position.x + pathLength.x;
        lowPos.y = pathLength.y > 0.0f ? transform.position.y : transform.position.y + pathLength.y;
        lowPos.z = pathLength.z > 0.0f ? transform.position.z : transform.position.z + pathLength.z;
        highPos.x = pathLength.x > 0.0f ? transform.position.x + pathLength.x : transform.position.x;
        highPos.y = pathLength.y > 0.0f ? transform.position.y + pathLength.y : transform.position.y;
        highPos.z = pathLength.z > 0.0f ? transform.position.z + pathLength.z : transform.position.z;
    }
}
