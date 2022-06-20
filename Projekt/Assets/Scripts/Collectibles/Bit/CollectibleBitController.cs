using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class CollectibleBitController : MonoBehaviour
{
    public Vector3 angularVelocity;
    [Range(0,1)] public float dissolveHeight = 0.8f;

    private float _noiseStrength = 0.27f;
    
    private Material _material;
    private bool _collected;
    
    // Constants & statics
    private static readonly int MaterialPropertyCutOffHeight = UnityEngine.Shader.PropertyToID("_CutoffHeight");
    private static readonly int MaterialPropertyNoiseStrength = UnityEngine.Shader.PropertyToID("_NoiseStrength");

    #region Control flow

    private void OnEnable()
    {
        // Get material
        _material = GetComponent<Renderer>().material;
    }


    private void Start()
    {
        // Random rotation
        angularVelocity = Random.insideUnitSphere;
        GetComponent<Rigidbody>().angularVelocity = angularVelocity;
        // Register as progress unit
        GameManager.Instance.RegisterForLevelProgress(CollectibleType.Bit);
    }

    private void FixedUpdate()
    {
        _material.SetFloat(MaterialPropertyCutOffHeight,
            Mathf.MoveTowards(_material.GetFloat(MaterialPropertyCutOffHeight),
                Mathf.Lerp(-0.7f,
                    0.75f,dissolveHeight), 0.02f));
        
        _material.SetFloat(MaterialPropertyNoiseStrength,
            Mathf.MoveTowards(_material.GetFloat(MaterialPropertyNoiseStrength),
                _noiseStrength, 0.01f));

        if (Math.Abs(_material.GetFloat(MaterialPropertyNoiseStrength) - _noiseStrength) < 0.001f)
        {
            _noiseStrength = Random.Range(0.27f, 0.6f);
        }
    }

    #endregion

    #region Collision trigger events

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!_collected && GameManager.Instance.CollectObject(CollectibleType.Bit))
            {
                dissolveHeight = 0.5f;
                _collected = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && _collected)
        {
            StartCoroutine(DissolveBit());
        }
    }

    #endregion

    private IEnumerator DissolveBit()
    {
        dissolveHeight = 0;
        yield return new WaitForSeconds(2);
        Destroy(this.gameObject);
    }
}
