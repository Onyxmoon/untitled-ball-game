using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class FallbackNode : CompositeNode
{
    private int _currentChild;
    
    protected override void OnExecute()
    {
        _currentChild = 0;
    }

    protected override void OnStop()
    {
        
    }

    protected override State OnUpdate()
    {
        var child = children[_currentChild];

        switch (child.Update())
        {
            case State.Active:
                return State.Active;
            case State.Failed:
                _currentChild++; break;
            case State.Succeeded:
                return State.Succeeded;
            default:
                throw new ArgumentOutOfRangeException();
        }

        // All children done => failed
        return _currentChild == children.Count ? State.Failed : State.Active;
    }
}
