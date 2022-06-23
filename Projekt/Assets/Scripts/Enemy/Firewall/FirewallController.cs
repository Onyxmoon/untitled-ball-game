using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class FirewallController : MonoBehaviour
{
    // State
    private FirewallState _state = FirewallState.Disarmed;
    public FirewallState State => _state;

    // Transition settings
    public float transitionTime = 0.5f;
    private float _transitionTimeLeft = 0;
    
    // Internal references
    private Material _hologram;
    private Collider _collider;
    private static readonly int MaterialColorProperty = UnityEngine.Shader.PropertyToID("_MainColor");
    
    // Collision player data
    public float repelForce = 3;
    private Extensions.CollisionInformation objectCollision;

    // Colors
    private readonly Color _armedColor = new Color(9.08241081f, 1.52166009f, 3.08436155f, 0.0509803891f);
    private readonly Color _disarmedColor = new Color(1.52166009f, 6.47242641f, 9.08241081f, 0.0509803891f);
    private readonly Color _offColor = new Color(0.287494928f, 4.11817265f, 1.22871113f, 0.0509803891f);
    

    
    
    private void OnEnable()
    {
        _hologram = transform.Find("Hologram").GetComponent<Renderer>().material;
        _collider = GetComponent<Collider>();
        _collider.enabled = false;
    }

    public void ArmFirewall()
    {
        if (_state != FirewallState.Armed)
        {
            _state = FirewallState.Armed;
            _transitionTimeLeft = transitionTime;
            _collider.enabled = true;
        }
    }

    public void DisarmFirewall()
    {
        if (_state != FirewallState.Disarmed)
        {
            _state = FirewallState.Disarmed;
            _transitionTimeLeft = transitionTime;
            _collider.enabled = false;
        }
    }
    
    public void ShutdownFirewall()
    {
        if (_state != FirewallState.Shutdown)
        {
            _state = FirewallState.Shutdown;
            _transitionTimeLeft = transitionTime;
            _collider.enabled = false;
        }
    }

    public Extensions.CollisionInformation GetCurrentCollision()
    {
        return objectCollision;
    }
    
    public void RepelCollidingObject()
    {
        RepelCollidingObject(repelForce);
    }

    public void RepelCollidingObject(float localRepelForce)
    {
        if (objectCollision.collider != null && objectCollision.rigidbody != null)
        {
            if (objectCollision.contactPoint != null)
                objectCollision.rigidbody
                    .AddForce(-objectCollision.contactPoint.Value.normal * localRepelForce, ForceMode.Impulse);
            objectCollision = null;
        }
    }

    private void Update()
    {
        if (_transitionTimeLeft > 0)
        {
            _transitionTimeLeft -= Time.deltaTime;
            
            switch (_state)
            {
                case FirewallState.Armed:
                    _hologram.SetColor(MaterialColorProperty, 
                        Color.Lerp(_hologram.GetColor(MaterialColorProperty), 
                            _armedColor, Time.deltaTime / _transitionTimeLeft));
                    break;
                case FirewallState.Disarmed:
                    _hologram.SetColor(MaterialColorProperty, 
                        Color.Lerp(_hologram.GetColor(MaterialColorProperty),
                            _disarmedColor, Time.deltaTime / _transitionTimeLeft));
                    break;
                case FirewallState.Shutdown:
                    _hologram.SetColor(MaterialColorProperty, 
                        Color.Lerp(_hologram.GetColor(MaterialColorProperty),
                            _offColor, Time.deltaTime / _transitionTimeLeft));
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        objectCollision = collision.GetCollisionInformation();
    }

    public void OnCollisionExit(Collision other)
    {
        objectCollision = null;
    }


    public enum FirewallState
    {
        Armed,
        Disarmed,
        Shutdown
    }
}
