using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class FirewallSwitchController : MonoBehaviour
{
    // References
    public FirewallController firewallController;
    private Material _switchMaterial;
    private static readonly int MaterialColorProperty = UnityEngine.Shader.PropertyToID("_MainColor");
    
    // Transition settings
    public float transitionTime = 0.8f;
    private float _transitionTimeLeft = 0;
    
    // Colors
    private Color standBy = new(9.08241081f,6.11155367f,1.52166009f,0.0509803891f);
    private Color active = new(1.54726279f,9.08241081f,1.52166009f,0.059697248f);

    // Config
    public bool countdownMode = false;
    public float countdownInSeconds = 5;

    // State
    [ReadOnly(true)]
    public bool isActive = false;

    private void OnEnable()
    {
        _switchMaterial = GetComponent<Renderer>().material;
        _switchMaterial.SetColor(MaterialColorProperty, standBy);
        // Reinitialize collider
        GetComponent<Collider>().enabled = false;
        GetComponent<Collider>().enabled = true;
    }

    private void Update()
    {
        if (_transitionTimeLeft > 0)
        {
            _transitionTimeLeft -= Time.deltaTime;

            if (isActive)
            {
                _switchMaterial.SetColor(MaterialColorProperty, 
                    Color.Lerp(_switchMaterial.GetColor(MaterialColorProperty), 
                        active, Time.deltaTime / _transitionTimeLeft));
            }
            else
            {
                _switchMaterial.SetColor(MaterialColorProperty, 
                    Color.Lerp(_switchMaterial.GetColor(MaterialColorProperty), 
                        standBy, Time.deltaTime / _transitionTimeLeft));
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        isActive = true;
        firewallController.ShutdownFirewall();
        _transitionTimeLeft = transitionTime;
    }

    private void OnTriggerStay(Collider other)
    {
        firewallController.ShutdownFirewall();
    }

    private void OnTriggerExit(Collider other)
    {
        if (countdownMode) StartCoroutine(StartCountdown());
    }

    private IEnumerator StartCountdown()
    {
        yield return new WaitForSeconds(countdownInSeconds);
        firewallController.DisarmFirewall();
        isActive = false;
        _transitionTimeLeft = transitionTime;
    }
}
