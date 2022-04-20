using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
[ExecuteAlways, RequireComponent(typeof(Collider)), RequireComponent(typeof(TileSize)), RequireComponent(typeof(NodeContainer))]
public class ProcedualLevelGenerator : MonoBehaviour
{
    [Serializable]
    private class GenerationData
    {
        public GameObject StartingPlatform;
        public GameObject EndingPlatform;
        [SerializeField]
        private GameObject[] generationPlatforms;
        [Range(0.1f, 42)]
        public float MinimumJumpDistance;
        [Range(0.1f, 42)]
        public float MaximumJumpDistance;
        [Range(2, 42)]
        public int PlatformAmount;
        public int GenerationSeed;
        public GameObject[] GetGenerationPlatforms()
        {
            return generationPlatforms;
        }
        public GenerationData Clone()
        {
            GenerationData dataClone = new GenerationData();
            dataClone.StartingPlatform = this.StartingPlatform;
            dataClone.EndingPlatform = this.EndingPlatform;
            dataClone.generationPlatforms = (GameObject[])this.generationPlatforms.Clone();
            dataClone.MinimumJumpDistance = this.MinimumJumpDistance;
            dataClone.MaximumJumpDistance = this.MaximumJumpDistance;
            dataClone.PlatformAmount = this.PlatformAmount;
            dataClone.GenerationSeed = this.GenerationSeed;
            return dataClone;
        }
    }
    public bool KillSwitch;
    [SerializeField]
    private GenerationData generationData;
    private GenerationData lastGenerationData;
    private bool StartGeneration = false; 
    private NodeContainer MyNodeContainer;
    private GameObject currentGeneratedStartingPlatform;
    private GameObject currentGeneratedEndingPlatform;
    private List<GameObject> GeneratedPlatforms = new List<GameObject>();
    private List<Node> Entries = new List<Node>();
    private List<Node> Exits = new List<Node>();
    private System.Random RandomGenerator;

    private GenerationData GenerationData1 { get => generationData; set => generationData = value; }

    void Start()
    {
        MyNodeContainer = GetComponent<NodeContainer>();
        lastGenerationData = generationData.Clone();
    }

    void Update()
    {
        if (!Application.IsPlaying(gameObject))
        {
            CheckforNull();
            // TODO SetUp Components
            // TODO SetUp Node Information
            // TODO Place first Platforms
            if(!KillSwitch)
            {
                if (StartGeneration)
                {
                    if(!IsAlreadyGenerated())
                    {
                        CleanUpResetAndSetup();
                        GenerateStartPlatform();
                        GenerateMiddlePlatforms();
                    }
                    lastGenerationData = generationData.Clone();
                }
            }
        }
    }
    void GenerateStartPlatform()
    {
        Debug.Log("Starting Platform Generation");
        currentGeneratedStartingPlatform = Instantiate(generationData.StartingPlatform, transform);
        currentGeneratedStartingPlatform.name = "currentGeneratedStartingPlatform";
        NodeContainer currentStartingPlatformContainer = currentGeneratedStartingPlatform.GetComponent<NodeContainer>();
        if(currentGeneratedStartingPlatform.GetComponent<NodeContainer>() == null){
            Debug.Log("Crap Start");
        }
        
        Exits = currentStartingPlatformContainer.GetAllExists(Direction.North);
        if(Exits == null)
        {
            Debug.Log("Exits == null crap");
            // TODO Backup Plan, wenn es nicht nach Norden geht oder gar nicht.
        }
        // Exits
        int chooseExitNumber = RandomGenerator.Next(0, Exits.Count-1);
        List<Node> ExitsOfCurrentPlatform = new List<Node>();
        ExitsOfCurrentPlatform.Add(Exits[chooseExitNumber]);
        // Entries
        List<Node> ChoosenEntry = currentStartingPlatformContainer.GetAllEntriesExceptID(Exits[0].GroupID);
        
        UpdateNodes(currentGeneratedStartingPlatform, ChoosenEntry, ExitsOfCurrentPlatform);
        Entries = currentStartingPlatformContainer.GetAllEntries();
        CombineEntriesAndExitsInNodeContainer();
    }

    void GenerateMiddlePlatforms()
    {
        if(generationData.PlatformAmount > 2)
        {
            
            for(int platformNumber = 1; platformNumber < generationData.PlatformAmount-1; platformNumber++)
            {
                // Make a Cloned List so that Objects can be removed
                GameObject[] currentPlatformList = (GameObject[])generationData.GetGenerationPlatforms().Clone();
                // Choose a Platform
                int Max = currentPlatformList.Length;
                GameObject choosenPlatform = generationData.GetGenerationPlatforms()[RandomGenerator.Next(0 , Max)];
                // Instantiating Platform with Name
                GeneratedPlatforms.Add(Instantiate(choosenPlatform, transform));
                GeneratedPlatforms[platformNumber].name = "Middle Platform Number: " + platformNumber;

                // Getting all possible Entry Nodes
                List<Node> allEntriesWithDirection = GeneratedPlatforms[platformNumber].GetComponent<NodeContainer>().GetAllEntries(Direction.South);
                int MaxEntries = allEntriesWithDirection.Count;
                List<Node> ChoosenEntry = new List<Node>();
                ChoosenEntry.Add(allEntriesWithDirection[RandomGenerator.Next(0 , MaxEntries)]);
                Node ChoosenExit = Exits[0];
                // Handling Jump Distance
                Vector3 jumpDistance = getJumpDistanceVector3(ChoosenExit.Direction);
                // Platform Positioning
                GeneratedPlatforms[platformNumber].transform.position = this.transform.position - ChoosenEntry[0].Position + ChoosenExit.Position + jumpDistance;
                
                // Node Updating
                List<Node> NewExits = GeneratedPlatforms[platformNumber].GetComponent<NodeContainer>().GetAllExitsExceptID(ChoosenEntry[0].GroupID);
                UpdateNodes(GeneratedPlatforms[platformNumber], ChoosenEntry, NewExits);
            }
        }
    }

    void CleanUpResetAndSetup()
    {
        // Removing Starting Platform
        if(currentGeneratedStartingPlatform != null)
        {
            DestroyImmediate(currentGeneratedStartingPlatform);
        }
        // Remove Middle Platforms
        if(GeneratedPlatforms.Count > 0)
        {
            foreach(GameObject platform in GeneratedPlatforms)
            {
                DestroyImmediate(platform);
            }
            GeneratedPlatforms.RemoveRange(0, GeneratedPlatforms.Count-1);
        }
        // Removing Ending Platform
        if(currentGeneratedEndingPlatform != null)
        {
            DestroyImmediate(currentGeneratedEndingPlatform);
        }
        // New Random
        RandomGenerator = new System.Random(generationData.GenerationSeed);
        // Giving MaximumJumpDistance a correct value
        generationData.MaximumJumpDistance = generationData.MaximumJumpDistance > generationData.MinimumJumpDistance ? generationData.MaximumJumpDistance : generationData.MinimumJumpDistance;
        
        

    }
    // Updates the Node Setup for all Node Objects
    void UpdateNodes(GameObject CurrentPlatform, List<Node> ChoosenEntry, List<Node> ExitsOfCurrentPlatform)
    {
        foreach(Node entryNodeOfPlatformOnly in ChoosenEntry)
        {
            entryNodeOfPlatformOnly.IsExit = false;
            entryNodeOfPlatformOnly.Position = entryNodeOfPlatformOnly.Position + CurrentPlatform.transform.position;
        }
        foreach(Node exitNode in ExitsOfCurrentPlatform)
        {
            exitNode.IsEntry = false;
            exitNode.Position = exitNode.Position + CurrentPlatform.transform.position;
        }
        Exits = ExitsOfCurrentPlatform;
        // Nodes for CurrentPlatform
        NodeContainer CurrentPlatformNodeContainer = CurrentPlatform.GetComponent<NodeContainer>();
        List<Node> AllPlatformNodes = new List<Node>();
        AllPlatformNodes.InsertRange(AllPlatformNodes.Count, ChoosenEntry);
        AllPlatformNodes.InsertRange(AllPlatformNodes.Count, Exits);
        CurrentPlatformNodeContainer.SetNodes(AllPlatformNodes);
        // Combining the Nodes to store them in the NodeContainer of the GameObject this script is attached to.
        CombineEntriesAndExitsInNodeContainer();
        // Nodes of the Instantiated Platform get the Updated Nodes, but it does not effect the original GameObject
        Debug.Log("Starting Entry Nodes Amount: " + Entries.Count);
        Debug.Log("Starting Exit Nodes Amount: " + Exits.Count);
    }
    void CombineEntriesAndExitsInNodeContainer()
    {
        List<Node> AllNodes = new List<Node>();
        AllNodes.InsertRange(AllNodes.Count, Entries);
        AllNodes.InsertRange(AllNodes.Count, Exits);
        MyNodeContainer.SetNodes(AllNodes);
    }
    Vector3 getJumpDistanceVector3(Direction direction)
    {
        Vector3 jumpDistance = Vector3.zero;
                switch(direction){
                    case Direction.North:
                            jumpDistance = Vector3.forward;
                        break;
                    case Direction.East:
                            jumpDistance = Vector3.right;
                        break;
                    case Direction.South:
                            jumpDistance = Vector3.back;
                        break;
                    case Direction.West:
                            jumpDistance = Vector3.left;
                        break;
                }
                // Cause the Unity Editor only allows incrementes in the 10.000ths
                // System.Random can only Pick random ints in a range
                // So if you Shift the values, you still can get floats that are as accurate as the original inputs
                float ConversionMargin = 100000f;
                float jumpDistanceFactor = (float)RandomGenerator.Next((int)(generationData.MinimumJumpDistance*ConversionMargin), (int)(generationData.MaximumJumpDistance*ConversionMargin)) / ConversionMargin;
                jumpDistance = jumpDistance * jumpDistanceFactor;
        return jumpDistance;
    }
    // Prevent from trying to Generate something, while there are Null references
    // TODO make Boolean to be more consistent
    void CheckforNull()
    {
        StartGeneration = false;
        if(generationData.StartingPlatform != null)
        {
            if(generationData.EndingPlatform != null)
            {
                if(generationData.GetGenerationPlatforms() != null)
                {
                    if(generationData.GetGenerationPlatforms().Length > 0)
                    {
                        bool IsFilled = true;
                        for(int i = 0; i < generationData.GetGenerationPlatforms().Length; i++)
                        {
                            if (generationData.GetGenerationPlatforms()[i]== null)
                            {
                                IsFilled = false;
                            }
                        }
                        if(IsFilled){
                            StartGeneration = true;
                        }
                    }
                }
            }
        }
    }
    // Prevent it from Generating everything again although nothing has changed
    bool IsAlreadyGenerated()
    {
        bool IsGenerated = true;
        if(generationData.StartingPlatform != lastGenerationData.StartingPlatform)
        {
            IsGenerated = false;
            Debug.Log("Different Starting Platform");
        }
        if(generationData.EndingPlatform != lastGenerationData.EndingPlatform)
        {
            IsGenerated = false;
            Debug.Log("Different Ending Platform");
        }
        if(generationData.GetGenerationPlatforms().Length != lastGenerationData.GetGenerationPlatforms().Length)
        {
            IsGenerated = false;
            Debug.Log("Different Generation Platforms, Determined by Length");
        }
        if(generationData.GetGenerationPlatforms().Length == lastGenerationData.GetGenerationPlatforms().Length)
        {
            GameObject[] currentGeneration = generationData.GetGenerationPlatforms();
            GameObject[] lastGeneration = lastGenerationData.GetGenerationPlatforms();
            for(int i = 0; i <currentGeneration.Length; i++)
            {
                if(currentGeneration[i] != lastGeneration[i])
                {
                    IsGenerated = false;
                    Debug.Log("Different Generation Platforms, Determined by Object Number: " + i);
                }
            }
        }
        if(generationData.MinimumJumpDistance != lastGenerationData.MinimumJumpDistance)
        {
            IsGenerated = false;
            Debug.Log("Different Minimum Jump Distance");
        }
        if(generationData.MaximumJumpDistance != lastGenerationData.MaximumJumpDistance)
        {
            if(generationData.MaximumJumpDistance != lastGenerationData.MinimumJumpDistance)
            {
                IsGenerated = false;
                Debug.Log("Different Maximum Jump Distance");
            }
        }
        
        if(generationData.PlatformAmount != lastGenerationData.PlatformAmount)
        {
            IsGenerated = false;
            Debug.Log("Different Platform Amount");
        }
        if (generationData.GenerationSeed != lastGenerationData.GenerationSeed)
        {
            IsGenerated = false;
            Debug.Log("Different Seed");
        }
        
        return IsGenerated;
    }
}
