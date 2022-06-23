using System.Collections.Generic;
using System.Linq;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class PerimeterScanNode : ActionNode
{
    public float perimeterRadius;
    public string scanTag;
    
    protected override void OnExecute()
    {
        
    }

    protected override void OnStop()
    {
        
    }

    // ReSharper disable Unity.PerformanceAnalysis
    protected override State OnUpdate()
    {
        return IsGameObjectInPerimeter() ? State.Succeeded : State.Failed;
    }

    private bool IsGameObjectInPerimeter()
    {
        var transforms = GameObject.FindGameObjectsWithTag(scanTag)?
            .Where(go => 
                Vector3.Distance(go.transform.position, gameObject.transform.position) < perimeterRadius)
            .ToList();
        
        return transforms?.Count > 0;
    }
}
