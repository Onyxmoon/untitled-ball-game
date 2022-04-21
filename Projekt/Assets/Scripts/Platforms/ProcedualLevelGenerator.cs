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
        private List<GameObject> generationPlatforms;
        [Range(0.1f, 42)]
        public float MinimumJumpDistance = 0.1f;
        [Range(0.1f, 42)]
        public float MaximumJumpDistance = 0.1f;
        [Range(2, 1000)]
        public int PlatformAmount;
        public int GenerationSeed;
        public List<GameObject> GetGenerationPlatforms()
        {
            return generationPlatforms;
        }
        public GenerationData Clone()
        {
            GenerationData dataClone = new GenerationData();
            dataClone.StartingPlatform = this.StartingPlatform;
            dataClone.EndingPlatform = this.EndingPlatform;
            dataClone.generationPlatforms = new List<GameObject>();
            dataClone.generationPlatforms.InsertRange(0, this.generationPlatforms);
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
                        GeneratePathPlatforms();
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

    void GeneratePathPlatforms()
    {
        if(generationData.PlatformAmount > 1)
        {
            
            for(int platformNumber = 1; platformNumber < generationData.PlatformAmount; platformNumber++)
            {
                if(platformNumber <= 0)
                {
                    Debug.Log("Abruch");
                    return;
                }
                Debug.Log("MiddlePlatform");
                // ----------------Try All Platforms Beginning----------------
                // Make a Cloned List so that Objects can be removed
                List<GameObject> currentPlatformList = new List<GameObject>();
                currentPlatformList.InsertRange(0, generationData.GetGenerationPlatforms());
                Vector3 PotentialPlatformPosition;
                List<Node> ChoosenEntry;
                bool finishedStep;
                // Exit Handling
                    List<Node> CurrentExits = new List<Node>();
                    CurrentExits.InsertRange(0, Exits);
                    int ExitChoosenNumber = RandomGenerator.Next(0, CurrentExits.Count);
                    Node ChoosenExit = CurrentExits[ExitChoosenNumber];
                do
                {
                    // Choose a Platform
                    int Max = currentPlatformList.Count;
                    GameObject choosenPlatform = currentPlatformList[RandomGenerator.Next(0 , Max)];
                    // Instantiating Platform with Name
                    if(platformNumber == generationData.PlatformAmount-1)
                    {
                        GeneratedPlatforms.Add(Instantiate(generationData.EndingPlatform, transform));
                        GeneratedPlatforms[GeneratedPlatforms.Count-1].name = "Ending Platform";
                        GeneratedPlatforms[GeneratedPlatforms.Count-1].tag = "Finish";
                    }
                    else
                    {
                        GeneratedPlatforms.Add(Instantiate(choosenPlatform, transform));
                        GeneratedPlatforms[GeneratedPlatforms.Count-1].name = "Middle Platform Number: " + platformNumber;
                    }
                    GeneratedPlatforms[GeneratedPlatforms.Count-1].transform.position = new Vector3(0, 999, 0);
                    // ----------------Try All Entries Beginning----------------
                    TileSize generatedTileSize;
                    // Entry Handling
                    Direction EntryDirection = Node.getOppositeDirection(ChoosenExit.Direction);
                    List<Node> allEntriesWithDirection = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>().GetAllEntries(EntryDirection);
                    do
                    {
                        int MaxEntries = allEntriesWithDirection.Count;
                        int EntryChoosenNumber = RandomGenerator.Next(0 , MaxEntries);
                        ChoosenEntry = new List<Node>();
                        ChoosenEntry.Add(allEntriesWithDirection[EntryChoosenNumber]);
                        // Handling Jump Distance
                        Vector3 jumpDistance = getJumpDistanceVector3(ChoosenExit.Direction);
                        // Platform Positioning Calculation
                        PotentialPlatformPosition = this.transform.position - ChoosenEntry[0].Position + ChoosenExit.Position + jumpDistance;
                        generatedTileSize = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<TileSize>();
                        
                        Debug.Log(IsEnoughSpaceAtExit(generatedTileSize, PotentialPlatformPosition, ChoosenExit.Direction));
                        if(!IsEnoughSpaceAtExit(generatedTileSize, PotentialPlatformPosition, ChoosenExit.Direction))
                        {
                            allEntriesWithDirection.Remove(ChoosenEntry[0]);
                        }
                        if(allEntriesWithDirection.Count <= 0){
                            Debug.Log("failed to find entry");
                            GameObject removingObject = GeneratedPlatforms[GeneratedPlatforms.Count-1];
                            GeneratedPlatforms.Remove(removingObject);
                            currentPlatformList.Remove(removingObject);
                            DestroyImmediate(removingObject);
                            platformNumber--;
                            // TODO Still skips platform if the clearance is small
                            
                        }
                        finishedStep = IsEnoughSpaceAtExit(generatedTileSize, PotentialPlatformPosition, ChoosenExit.Direction);
                    } while(!finishedStep && allEntriesWithDirection.Count > 0);
                    // ----------------Try All Entries End----------------
                    if(allEntriesWithDirection.Count <= 0)
                    {
                        Debug.Log("failed to find platform");
                        Exits.Remove(ChoosenExit);
                        // TODO find the mistake
                    }
                    if(Exits.Count <= 0)
                    {
                        Debug.Log("Out of Exits");
                        GameObject removingObject = GeneratedPlatforms[GeneratedPlatforms.Count-1];
                        GeneratedPlatforms.Remove(removingObject);
                        currentPlatformList.Remove(removingObject);
                        DestroyImmediate(removingObject);
                        Exits = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>().GetAllExists();
                    }
                } while(false);//while(!finishedStep && currentPlatformList.Count > 0);
                // ----------------Try All Platforms End----------------
                Debug.Log(finishedStep);
                if(finishedStep)
                {
                //Setting Platform Position
                Debug.Log("GeneratedPlatforms.Count" + GeneratedPlatforms.Count);
                Debug.Log("platformNumber" + platformNumber);
                GeneratedPlatforms[GeneratedPlatforms.Count-1].transform.position = PotentialPlatformPosition;
                
                // Node Updating
                List<Node> NewExits = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>().GetAllExitsExceptID(ChoosenEntry[0].GroupID);
                UpdateNodes(GeneratedPlatforms[GeneratedPlatforms.Count-1], ChoosenEntry, NewExits);
                }
                Debug.Log("Not the problem");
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
        //Debug.Log("Starting Entry Nodes Amount: " + Entries.Count);
        //Debug.Log("Starting Exit Nodes Amount: " + Exits.Count);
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
                    if(generationData.GetGenerationPlatforms().Count > 0)
                    {
                        bool IsFilled = true;
                        for(int i = 0; i < generationData.GetGenerationPlatforms().Count; i++)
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
    bool IsEnoughSpaceAtExit(TileSize generatedTileSize, Vector3 PotentialPlatformPosition, Direction exitDirection)
    {
        // Forcing the Physics to make a simulation in Editor Mode
        Physics.autoSimulation = false;
        Physics.Simulate(Time.fixedDeltaTime);
        Physics.autoSimulation = true;
        bool IsEmpty = true;
        float clearanceSize = 20.0f;
        Vector3 clearanceVec = clearanceSize * Vector3.one;
        // TODO Solve it more smoothly if the generation platform hits its instance
        Vector3 minPos = PotentialPlatformPosition + generatedTileSize.min - clearanceVec - generatedTileSize.center;
        Vector3 maxPos = PotentialPlatformPosition + generatedTileSize.max + clearanceVec - generatedTileSize.center;
        switch(exitDirection)
        {
            case Direction.North:
                minPos.z = minPos.z + clearanceVec.z;
                break;
            case Direction.East:
                minPos.x = minPos.x + clearanceVec.x;
                break;
            case Direction.South:
                maxPos.z = maxPos.z - clearanceVec.z;
                break;
            case Direction.West:
                maxPos.x = maxPos.x - clearanceVec.x;
                break;
            
        }
        for(int x = 0; minPos.x + x <= Mathf.FloorToInt(maxPos.x); x++)
        {
            for(int z = 0; minPos.z + z <= Mathf.FloorToInt(maxPos.z); z++)
            {
                Vector3 RayPosition = new Vector3(minPos.x + x, maxPos.y, minPos.z + z);
                float RayLength = maxPos.y - minPos.y;
                
                if(Physics.Raycast(RayPosition, Vector3.down, RayLength))
                {
                    IsEmpty = false;
                    //Debug.Log("Hit");
                }
            }
        }
        return IsEmpty;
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
        if(generationData.GetGenerationPlatforms().Count != lastGenerationData.GetGenerationPlatforms().Count)
        {
            IsGenerated = false;
            Debug.Log("Different Generation Platforms, Determined by Length");
        }
        if(generationData.GetGenerationPlatforms().Count == lastGenerationData.GetGenerationPlatforms().Count)
        {
            List<GameObject> currentGeneration = generationData.GetGenerationPlatforms();
            List<GameObject> lastGeneration = lastGenerationData.GetGenerationPlatforms();
            for(int i = 0; i <currentGeneration.Count; i++)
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
