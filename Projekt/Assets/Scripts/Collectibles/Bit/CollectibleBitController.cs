using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class CollectibleBitController : MonoBehaviour
{
    public Vector3 angularVelocity;
    [Range(0,1)] public float dissolveHeight = 0.75f;

    
    private Material _material;
    private bool _collected = false;
    
    // Constants & statics
    private static readonly int MaterialPropertyCutOffHeight = UnityEngine.Shader.PropertyToID("_CutoffHeight");

    #region Control flow

    private void OnEnable()
    {
        // Get material
        _material = GetComponent<Renderer>().material;
    }


    void Start()
    {
        // Random rotation
        angularVelocity = Random.insideUnitSphere * 2;
        GetComponent<Rigidbody>().angularVelocity = angularVelocity;
    }

    private void Update()
    {
        _material.SetFloat(MaterialPropertyCutOffHeight,
            Mathf.MoveTowards(_material.GetFloat(MaterialPropertyCutOffHeight),
                Mathf.Lerp(0.1f,1.5f,dissolveHeight), 0.004f));
    }

    #endregion

    #region Collision trigger events

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!_collected && GameManager.Instance.CollectObject(CollectibleType.Bit))
            {
                GameManager.Instance.CollectObject(CollectibleType.Bit);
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
