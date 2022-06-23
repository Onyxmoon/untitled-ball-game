using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class FirewallDisarm : ActionNode
{
    private FirewallController _firewallController;
    
    protected override void OnExecute()
    {
        if (!_firewallController)
        {
            _firewallController = gameObject.GetComponent<FirewallController>();
        }
    }

    protected override void OnStop()
    {
        
    }

    protected override State OnUpdate()
    {
        _firewallController.DisarmFirewall();
        return State.Succeeded;
    }
}
