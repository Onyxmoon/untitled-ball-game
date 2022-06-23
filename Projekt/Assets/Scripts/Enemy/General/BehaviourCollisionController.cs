using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki, refactored into a generic verion and additional collision modes by Markus Huth
/// </summary>
public class BehaviourCollisionController : MonoBehaviour
{
    private Extensions.CollisionInformation _collision;
    private GameObject _collidingObject;
    private CollisionMode _collisionMode;

    public GameObject GetCurrentCollidingObject()
    {
        return _collidingObject;
    }

    public Extensions.CollisionInformation GetCollisionInformation()
    {
        return _collision;
    }
    
    public void OnCollisionEnter(Collision collision)
    {
        if(_collisionMode == CollisionMode.CollisionEnter)
        {
            _collision = collision.GetCollisionInformation();
        }
    }
    public void OnCollisionStay(Collision collision)
    {
        if(_collisionMode == CollisionMode.CollisionStay)
        {
            _collision = collision.GetCollisionInformation();
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        var isNonTrigger = _collisionMode == CollisionMode.CollisionEnter || _collisionMode == CollisionMode.CollisionStay;
        if(isNonTrigger)
        {
            _collision = null;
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
        var isTrigger = _collisionMode == CollisionMode.TriggerEnter || _collisionMode == CollisionMode.TriggerStay;
        if(isTrigger)
        {
            _collidingObject = null;
        }
    }
    
    public void RepelCollidingObject(float localRepelForce)
    {
        if (_collision != null)
        {
            var correctCollision = _collision.rigidbody != null && _collision.contactPoint != null;
            if(correctCollision)
            {
                _collision.rigidbody
                    .AddForce(-_collision.contactPoint.Value.normal * localRepelForce, ForceMode.Impulse);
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
