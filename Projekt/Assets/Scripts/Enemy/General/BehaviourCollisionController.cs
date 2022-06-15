using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviourCollisionController : MonoBehaviour
{
    private Collision _collision;
    private GameObject _collidingObject;
    private CollisionMode _collisionMode;

    public GameObject GetCurrentCollidingObject()
    {
        GameObject cache = _collidingObject;
        _collidingObject = null;
        return cache;
    }
    public void OnCollisionEnter(Collision collision)
    {
        if(_collisionMode == CollisionMode.CollisionEnter)
        {
            bool notSelf = !(collision.gameObject.Equals(gameObject));
            if(notSelf)
            {
                _collision = collision;
                _collidingObject = collision.gameObject;
            }
        }
    }
    public void OnCollisionStay(Collision collision)
    {
        if(_collisionMode == CollisionMode.CollisionStay)
        {
            bool notSelf = !(collision.gameObject.Equals(gameObject));
            if(notSelf)
            {
                _collision = collision;
                _collidingObject = collision.gameObject;
            }
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        bool isNonTrigger = _collisionMode == CollisionMode.CollisionEnter || _collisionMode == CollisionMode.CollisionStay;
        if(isNonTrigger)
        {
            _collision = null;
            _collidingObject = null;
        }
    }
    
    public void OnTriggerEnter(Collider collider)
    {
        if(_collisionMode == CollisionMode.TriggerEnter)
        {
            _collidingObject = collider.gameObject;
        }
    }
    public void OnTriggerStay(Collider collider)
    {
        if(_collisionMode == CollisionMode.TriggerStay)
        {
            _collidingObject = collider.gameObject;
        }
    }

    public void OnTriggerExit(Collider collider)
    {
        bool isTrigger = _collisionMode == CollisionMode.TriggerEnter || _collisionMode == CollisionMode.TriggerStay;
        if(isTrigger)
        {
            _collidingObject = null;
        }
    }
    
    public void RepelCollidingObject(float localRepelForce)
    {
        if (_collision != null)
        {
            bool correctCollision = _collision.rigidbody != null && _collision.contactCount > 0;
            if(correctCollision)
            {
                _collision.rigidbody
                    .AddForce(-_collision.GetContact(0).normal * localRepelForce, ForceMode.Impulse);
            }
            _collision = null;
            _collidingObject = null;
        }
    }
    public void SetCollisionMode(CollisionMode mode)
    {
        _collisionMode = mode;
    }
}
