using UnityEngine;
using UnityEngine.Events;
#if UNITY_EDITOR
using UnityEditor.Events;
#endif
/// <summary>
/// @Author Markus Huth, with elemnets from Philipp Borucki
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class SpooferController : MonoBehaviour
{
    private float speed = 0f;
    private GameObject _hiveReference;
    private Quaternion primaryMovementRotationUpdate;
    private Quaternion secondaryMovementRotationUpdate;
    private SphereCollider _sphereCollider;
    private Rigidbody _rigidbody;
    private Collider objectCollision;
    private string avoidCollisionTag;
    private bool _isPlayerInRange;

    void Start()
    {
        _sphereCollider = GetComponent<SphereCollider>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void OnTriggerStay(Collider collisionCollider)
    {
        if (avoidCollisionTag != null)
        {
            if (!collisionCollider.CompareTag(avoidCollisionTag))
            {
                objectCollision = collisionCollider;
            }
        }
        else
        {
            objectCollision = collisionCollider;
        }
    }
    /// <summary>
    /// @Author Philipp Borucki, changed by Markus Huth into a self repelling function
    /// </summary>
    public void RepelFromCollidingObject(float localRepelForce)
    {
        if (objectCollision != null)
        {
            Vector3 vecToCollision = transform.position - objectCollision.ClosestPointOnBounds(transform.position);
            float strengthDistanceFactor = _sphereCollider.radius - vecToCollision.magnitude;
            _rigidbody
                .AddForce((vecToCollision.normalized) * localRepelForce, ForceMode.Impulse);
            objectCollision = null;
        }
    }
    public void FixedUpdate()
    {
        transform.rotation = Quaternion.Slerp(primaryMovementRotationUpdate, secondaryMovementRotationUpdate, 0.5f);
        Vector3 movement = transform.rotation * Vector3.forward;
        _rigidbody.AddForce(movement * speed, ForceMode.Force);
        speed = 0;
    }

    public GameObject GetHiveReference()
    {
        return _hiveReference;
    }

    public bool GetIsPlayerInRange()
    {
        return _isPlayerInRange;
    }

    public void OnIsPlayerInRange(bool isInRange)
    {
        _isPlayerInRange = isInRange;
    }

    public void SetIsPlayerInRangeListener(UnityEvent<bool> eventForListening)
    {
    #if UNITY_EDITOR
        UnityEventTools.AddPersistentListener(eventForListening, OnIsPlayerInRange);
    #else
        eventForListening.AddListener(OnIsPlayerInRange);
    #endif
    }

    public void SetHiveReference(GameObject hive)
    {
        _hiveReference = hive;
    }

    public void SetSpeed(float speedValue)
    {
        speed = speedValue;
    }

    public void SetPrimaryRotation(Quaternion rotation)
    {
        primaryMovementRotationUpdate = rotation;
    }

    public void SetSecondaryRotation(Quaternion rotation)
    {
        secondaryMovementRotationUpdate = rotation;
    }

    public void SetAvoidCollisionTag(string tag)
    {
        avoidCollisionTag = tag;
    }
}
