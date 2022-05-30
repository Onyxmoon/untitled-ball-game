using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FirewallIsShoutdown : ActionNode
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
        Debug.Log(_firewallController.State);
        return _firewallController.State == FirewallController.FirewallState.Shutdown ? State.Succeeded : State.Failed;
    }
}
