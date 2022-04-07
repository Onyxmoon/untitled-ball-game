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
    
    private Vector3 speedOrientationModifier = new Vector3(1.0f, 1.0f, 1.0f);
    private Vector3 internalSpeed;
    private Vector3 lowPos = new Vector3(0, 0, 0);
    private Vector3 highPos = new Vector3(0, 0, 0);
    private Vector3 stepsWithMax = new Vector3(0, 0, 0);
    private Vector3 easePath = new Vector3(0, 0, 0);
    private Vector3 easeSteps = new Vector3(0, 0, 0);
    private Vector3 restEase = new Vector3(0, 0, 0);
    private float[] internalPositions;
    private int currentStep = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        initLowPosHighPost();
        stepsWithMax.x = (Mathf.Abs(pathLength.x) * (1 - easeInOutRange)) / Mathf.Abs(speed.x);
        easePath.x = Mathf.Abs(pathLength.x) - (stepsWithMax.x * Mathf.Abs(speed.x));
        easeSteps.x = Mathf.Floor((easePath.x / Mathf.Abs(speed.x)) + 0.5f * (stepsWithMax.x - (easePath.x / Mathf.Abs(speed.x))));
        easeSteps.x = easeSteps.x + (easeSteps.x % 2);
        internalPositions = new float[(int)(easeSteps.x + stepsWithMax.x)];
        restEase.x = easePath.x;
        // TODO fix line 37 IndexOutOfBounds
        for(int i = (int)(easeSteps.x/2)-1; i < 1; i--)
        {
            internalPositions[i] = restEase.x * (2.0f / 3.0f);
            restEase.x = restEase.x - internalPositions[i];
        }
        internalPositions[0] = restEase.x;
        for(int i = (int)(easeSteps.x/2); i < (internalPositions.Length - (easeSteps.x / 2)); i++)
        {
            internalPositions[i] = Mathf.Abs(speed.x);
        }
        for(int i = (int)(internalPositions.Length - (easeSteps.x / 2)); i < internalPositions.Length; i++)
        {
            internalPositions[i] = internalPositions[internalPositions.Length - i];
        }
        Debug.Log("Max Steps: " + stepsWithMax.x);
        Debug.Log("Ease Steps: " + easeSteps.x);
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
            speedOrientationModifier.x = -1.0f;
        }
        if (currentPosition.x <= lowPos.x)
        {
            //X Min
            speedOrientationModifier.x = 1.0f;
        }
        
        internalSpeed.x = internalPositions[currentStep] * speedOrientationModifier.x;
        //Debug.Log(internalSpeed.x);
        // TODO: Prevent it from going over the maximum and minimum
        rb.MovePosition(currentPosition + internalSpeed);
        currentStep++;
        if(currentStep <= internalPositions.Length)
        {
            currentStep = 0;
        }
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
