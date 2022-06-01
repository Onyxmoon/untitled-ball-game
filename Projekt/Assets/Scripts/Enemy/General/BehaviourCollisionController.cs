using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviourCollisionController : MonoBehaviour
{
    private Collider _collider;
    private Collision objectCollision;
    // Start is called before the first frame update
    void Start()
    {
        _collider = GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public Collision GetCurrentCollision()
    {
        return objectCollision;
    }
    public void OnCollisionEnter(Collision collision)
    {
        objectCollision = collision;
    }

    public void OnCollisionExit(Collision other)
    {
        objectCollision = null;
    }
    public void RepelCollidingObject(float localRepelForce)
    {
        if (objectCollision != null)
        {
            objectCollision.rigidbody
                .AddForce(-objectCollision.GetContact(0).normal * localRepelForce, ForceMode.Impulse);
            objectCollision = null;
        }
    }
}
