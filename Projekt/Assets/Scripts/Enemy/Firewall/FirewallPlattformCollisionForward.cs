using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class FirewallPlattformCollisionForward : MonoBehaviour
{

    private FirewallController _firewallController;

    private void OnEnable()
    {
        _firewallController = transform.Find("Firewall").GetComponent<FirewallController>();
    }

    
}
