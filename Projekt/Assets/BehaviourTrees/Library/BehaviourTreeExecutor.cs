using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class BehaviourTreeExecutor : MonoBehaviour
{
    public BehaviourTree behaviourTree;
    
    // Start is called before the first frame update
    void Start()
    {
        behaviourTree.gameObject = gameObject;
        behaviourTree = behaviourTree.Clone();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        behaviourTree.Update();
    }
}
