using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class SpooferController : MonoBehaviour
{
    private float speed = 0f;
    private Quaternion rotationToUpadate;
    private Rigidbody _rigidbody;
    private Collider objectCollision;
    private string avoidCollisionTag;
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void OnTriggerEnter()
    {

    }
    public void OnTriggerStay(Collider collisionCollider)
    {
        if(avoidCollisionTag != null)
        {
            if (!collisionCollider.CompareTag(avoidCollisionTag))
            {
                objectCollision = collisionCollider;    
            }
        } else
        {
            objectCollision = collisionCollider;
        }
        
        
    }
    public void OnTriggerExit()
    {

    }
    public void RepelFromCollidingObject(float localRepelForce)
    {
        if (objectCollision != null)
        {
            _rigidbody
                .AddForce((transform.position - objectCollision.ClosestPointOnBounds(transform.position)).normalized * localRepelForce, ForceMode.Impulse);
            objectCollision = null;
        }
    }
    public void FixedUpdate()
    {

        transform.rotation = rotationToUpadate;
        Vector3 movement = transform.rotation*Vector3.forward;
        // If direction delta >= 25 degrees, else normal force
        if (Mathf.Abs(Vector3.Angle(movement, _rigidbody.velocity)) > 25)
        { 
            // increase force for smooth & fast direction change depending on the angle 
            float turnSpeedFactor = Mathf.Lerp(0.1f, speed, Mathf.InverseLerp(0.0f, 180f,
                Mathf.Abs(Vector3.Angle(movement, _rigidbody.velocity))));
            _rigidbody.AddForce(movement * speed * turnSpeedFactor, ForceMode.Force);
        }
        else
        {
            _rigidbody.AddForce(movement * speed);
        }

        _rigidbody.AddForce(speed * movement, ForceMode.Force);
        speed = 0;
    }
    public void SetSpeed(float speedValue)
    {
        speed = speedValue;
    }
    public void SetRotation(Quaternion rotation)
    {
        rotationToUpadate =  rotation;
    }
    public void SetAvoidCollisionTag(string tag)
    {
        avoidCollisionTag = tag;
    }
}
