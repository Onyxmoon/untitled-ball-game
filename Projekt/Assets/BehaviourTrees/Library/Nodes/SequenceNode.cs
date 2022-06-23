using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class SequenceNode : CompositeNode
{
    public bool isFailingWhenChildFails = true;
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
                return isFailingWhenChildFails ? State.Failed : State.Succeeded;
            case State.Succeeded:
                _currentChild++; break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        // All children done => succeeded
        return _currentChild == children.Count ? State.Succeeded : State.Active;
    }
}
