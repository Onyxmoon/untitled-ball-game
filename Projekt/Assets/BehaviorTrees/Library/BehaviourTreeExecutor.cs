using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BehaviourTreeExecutor : MonoBehaviour
{
    private BehaviourTree _behaviourTree;
    
    // Start is called before the first frame update
    void Start()
    {
        _behaviourTree = ScriptableObject.CreateInstance<BehaviourTree>();

        var log = ScriptableObject.CreateInstance<DebugActionNode>();
        log.message = "Test";
        
        var log1 = ScriptableObject.CreateInstance<DebugActionNode>();
        log1.message = "Test1";
        
        var log2 = ScriptableObject.CreateInstance<DebugActionNode>();
        log2.message = "Test2";

        var sequence = ScriptableObject.CreateInstance<SequenceNode>();

        var wait = ScriptableObject.CreateInstance<WaitNode>();
        wait.duration = 3;
        
        sequence.children.Add(log);
        sequence.children.Add(wait);
        sequence.children.Add(log1);
        sequence.children.Add(log2);
        
        Debug.Log(sequence.children.Count);

        

        _behaviourTree.rootNode = sequence;
    }

    // Update is called once per frame
    void Update()
    {
        _behaviourTree.Update();
    }
}
