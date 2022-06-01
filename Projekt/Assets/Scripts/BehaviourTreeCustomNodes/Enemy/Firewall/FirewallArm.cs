using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirewallArm : ActionNode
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
        _firewallController.ArmFirewall();
        return State.Succeeded;
    }
}
