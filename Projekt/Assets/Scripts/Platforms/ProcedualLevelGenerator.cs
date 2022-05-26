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
        public float clearanceSize = 20.0f;
        [Range(5, 250)]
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
            dataClone.clearanceSize = this.clearanceSize;
            dataClone.PlatformAmount = this.PlatformAmount;
            dataClone.GenerationSeed = this.GenerationSeed;
            return dataClone;
        }
    }
    public bool KillSwitch;
    [SerializeField]
    private GenerationData generationData;
    private GenerationData lastGenerationData;
    private NodeContainer MyNodeContainer;
    private GameObject currentGeneratedStartingPlatform;
    private GameObject currentGeneratedEndingPlatform;
    private List<GameObject> GeneratedPlatforms = new List<GameObject>();
    private List<Node> Entries = new List<Node>();
    private List<Node> Exits = new List<Node>();
    private List<Node> CurrentPathExits = new List<Node>();
    private System.Random RandomGenerator;

    private GenerationData GenerationData1 { get => generationData; set => generationData = value; }
    private int clearanceMultiplier = 5;

    void Start()
    {
        MyNodeContainer = GetComponent<NodeContainer>();
        lastGenerationData = generationData.Clone();
    }

    void Update()
    {
        if (!Application.IsPlaying(gameObject))
        {
            if(!KillSwitch)
            {
                if (!hasNullRef())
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
        instantiatePlatform(new List<GameObject>());
        GeneratedPlatforms[GeneratedPlatforms.Count-1].SetActive(true);
        NodeContainer currentStartingPlatformContainer = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>();
        if(currentStartingPlatformContainer == null){
            Debug.Log("No Node Container in start");
        }
        
        Exits = currentStartingPlatformContainer.GetAllExists(Direction.North);
        if(Exits == null)
        {
            Debug.Log("Exits == null crap");
            // TODO Backup Plan, wenn es nicht nach Norden geht oder gar nicht.
        }
        // Exits
        List<Node> ExitsOfCurrentPlatform = new List<Node>();
        ExitsOfCurrentPlatform.Add(chooseRandomNodeFromList(Exits));
        // Entries
        List<Node> ChoosenEntry = currentStartingPlatformContainer.GetAllEntriesExceptID(ExitsOfCurrentPlatform[0].GroupID);
        
        UpdateNodes(GeneratedPlatforms[GeneratedPlatforms.Count-1], ChoosenEntry, ExitsOfCurrentPlatform, true);
        Entries = currentStartingPlatformContainer.GetAllEntries();
        EntryAndExitCombineToNodeContainer(ChoosenEntry, ExitsOfCurrentPlatform, MyNodeContainer);
    }

    void GeneratePathPlatforms()
    {
        
        if(generationData.PlatformAmount > 1)
        {
            Debug.Log("GeneratePathPlatforms");
            for(int platformNumber = 1; platformNumber < generationData.PlatformAmount; platformNumber++)
            {
                if(platformNumber <= 0)
                {
                    Debug.Log("Abruch");
                    return;
                }
                // Make a Cloned List so that Objects can be removed
                List<GameObject> currentPlatformList = new List<GameObject>();
                currentPlatformList.InsertRange(0, generationData.GetGenerationPlatforms());
                TileSize generatedPlatformTileSize;

                Vector3 PotentialPlatformPosition = Vector3.zero;
                bool isPlaced = false;

                // Setting to values, which always will be overwritten by runtime
                List<Node> ChoosenEntry = new List<Node>();
                Node ChoosenExit = new Node();
                Direction EntryDirection = Direction.North;
                List<Node> allEntriesWithDirection = new List<Node>();

                if(Exits.Count > 0)
                {
                    ChoosenExit = chooseRandomNodeFromList(Exits);
                    currentPlatformList = instantiatePlatform(currentPlatformList);
                    EntryDirection = Node.getOppositeDirection(ChoosenExit.Direction);
                    allEntriesWithDirection = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>().GetAllEntries(EntryDirection);
                    ChoosenEntry.Add(chooseRandomNodeFromList(allEntriesWithDirection));
                }
                while((!isPlaced) && Exits.Count > 0)
                {
                    // Handling Jump Distance
                    Vector3 jumpDistance = getJumpDistanceVector3(ChoosenExit.Direction);
                    // Platform Positioning Calculation
                    PotentialPlatformPosition = this.transform.position - ChoosenEntry[0].Position + ChoosenExit.Position + jumpDistance;
                    generatedPlatformTileSize = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<TileSize>();
                    
                    isPlaced = IsEnoughSpaceAtExit(generatedPlatformTileSize, PotentialPlatformPosition, ChoosenExit.Direction);
                    GeneratedPlatforms[GeneratedPlatforms.Count-1].SetActive(true);
                    //Debug.Log(isPlaced);
                    if(!isPlaced)
                    {
                        //Debug.Log("Could not place platform with this entry");
                        allEntriesWithDirection.Remove(ChoosenEntry[0]);
                        if (allEntriesWithDirection.Count > 0)
                        {
                            //EntryChoosenNumber = RandomGenerator.Next(0 , allEntriesWithDirection.Count);
                        }
                        else if(allEntriesWithDirection.Count <= 0)
                        {
                            //Debug.Log("failed to find entry for this platform");
                            // Delete choosenPlatform
                            GameObject choosenInstantiatedPlatform = GeneratedPlatforms[GeneratedPlatforms.Count-1];
                            //Debug.Log("Destroy: " + choosenInstantiatedPlatform.name);
                            GeneratedPlatforms.Remove(choosenInstantiatedPlatform);
                            //currentPlatformList.Remove(choosenInstantiatedPlatform);
                            DestroyImmediate(choosenInstantiatedPlatform);
                            if(currentPlatformList.Count > 0)
                            {
                                //Debug.Log("currentPlatformList.Count is" + currentPlatformList.Count);
                                // Choose a new Platform
                                //choosenPlatformNumber = RandomGenerator.Next(0 , currentPlatformList.Count);
                                // Instantiating Platform with Name
                                //instantiatePlatform(choosenPlatformNumber, currentPlatformList);
                                // new Entries
                                //allEntriesWithDirection = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>().GetAllEntries(EntryDirection);
                                // new choosen Entry
                                //EntryChoosenNumber = RandomGenerator.Next(0 , allEntriesWithDirection.Count);
                            }
                            else if(currentPlatformList.Count <= 0)
                            {
                                // Remove Exit cause no Platform fits
                                //Debug.Log("Failed to find platform for this exit");
                                Exits.Remove(ChoosenExit);
                                //Debug.Log("Exits.Count: " + Exits.Count);
                                if(Exits.Count > 0)
                                {
                                    // new Exit
                                    ChoosenExit = chooseRandomNodeFromList(Exits);
                                    EntryDirection = Node.getOppositeDirection(ChoosenExit.Direction);
                                    currentPlatformList.InsertRange(0, generationData.GetGenerationPlatforms());
                                    // Choose a new Platform
                                    //choosenPlatformNumber = RandomGenerator.Next(0 , currentPlatformList.Count);
                                    // Instantiating Platform with Name
                                    //instantiatePlatform(choosenPlatformNumber, currentPlatformList);
                                    // new Entries
                                    // = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>().GetAllEntries(EntryDirection);
                                    // new choosen Entry
                                    //EntryChoosenNumber = RandomGenerator.Next(0 , allEntriesWithDirection.Count);
                                }
                            }
                            if(Exits.Count > 0)
                                {
                                    currentPlatformList = instantiatePlatform(currentPlatformList);
                                    allEntriesWithDirection = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>().GetAllEntries(EntryDirection);
                                    //return;
                                }
                            
                        }
                        if(Exits.Count > 0)
                        {
                            ChoosenEntry = new List<Node>();
                            ChoosenEntry.Add(chooseRandomNodeFromList(allEntriesWithDirection));

                        }
                        
                    }
                    
                    
                }
                if(Exits.Count <= 0)
                {
                    Debug.Log("Out of Exits");
                    GameObject choosenInstantiatedPlatform = GeneratedPlatforms[GeneratedPlatforms.Count-1];
                    GeneratedPlatforms.Remove(choosenInstantiatedPlatform);
                    DestroyImmediate(choosenInstantiatedPlatform);
                    Node problemExit = CurrentPathExits[CurrentPathExits.Count-1];
                    Exits = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>().GetAllExists();
                    Exits.Remove(problemExit);
                    CurrentPathExits.Remove(problemExit);
                    List<Node> oldEntry = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>().GetAllEntries();
                    UpdateNodes(GeneratedPlatforms[GeneratedPlatforms.Count-1], oldEntry, Exits, false);
                    //platformNumber--;
                }
                //Debug.Log(isPlaced);
                if(isPlaced)
                {
                    //Setting Platform Position
                    //Debug.Log("GeneratedPlatforms.Count " + GeneratedPlatforms.Count);
                    //Debug.Log("platformNumber " + platformNumber);
                    GeneratedPlatforms[GeneratedPlatforms.Count-1].transform.position = PotentialPlatformPosition;
                
                    // Node Updating
                    List<Node> NewExits = GeneratedPlatforms[GeneratedPlatforms.Count-1].GetComponent<NodeContainer>().GetAllExitsExceptID(ChoosenEntry[0].GroupID);
                    UpdateNodes(GeneratedPlatforms[GeneratedPlatforms.Count-1], ChoosenEntry, NewExits, true);
                    CurrentPathExits.Add(ChoosenExit);
                }
                platformNumber = GeneratedPlatforms.Count-1;
            }
            
        }
    }
    Node chooseRandomNodeFromList(List<Node> nodeList)
    {
        int randomNumber = RandomGenerator.Next(0 , nodeList.Count);
        Node choosenNode = nodeList[randomNumber];
        return choosenNode;
    }
    List<GameObject> instantiatePlatform(List<GameObject> currentPlatformList)
    {
        if(GeneratedPlatforms.Count == 0)
        {
            GeneratedPlatforms.Add(Instantiate(generationData.StartingPlatform, transform));
            GeneratedPlatforms[GeneratedPlatforms.Count-1].name = "Starting Platform Number: " + GeneratedPlatforms.Count;
            currentPlatformList = new List<GameObject>();
            //currentPlatformList.InsertRange(0, generationData.GetGenerationPlatforms());
        }
        else if(GeneratedPlatforms.Count == generationData.PlatformAmount-1)
        {
            GeneratedPlatforms.Add(Instantiate(generationData.EndingPlatform, transform));
            GeneratedPlatforms[GeneratedPlatforms.Count-1].name = "Ending Platform Number: " + GeneratedPlatforms.Count;
            GeneratedPlatforms[GeneratedPlatforms.Count-1].tag = "Finish";
            currentPlatformList = new List<GameObject>();
        }
        else
        {
            int choosenPlatformNumber = RandomGenerator.Next(0 , currentPlatformList.Count);
            GameObject choosenPlatform = currentPlatformList[choosenPlatformNumber];
            GeneratedPlatforms.Add(Instantiate(choosenPlatform, transform));
            currentPlatformList.Remove(choosenPlatform);
            GeneratedPlatforms[GeneratedPlatforms.Count-1].name = "Middle Platform Number: " + GeneratedPlatforms.Count;
        }
        // deactivating Platform, so it can't accidently occupy the space it tries to check
        GeneratedPlatforms[GeneratedPlatforms.Count-1].SetActive(false);
        return currentPlatformList;
    }

    void CleanUpResetAndSetup()
    {
        // Removing Starting Platform
        if(currentGeneratedStartingPlatform != null)
        {
            DestroyImmediate(currentGeneratedStartingPlatform);
        }
        // Remove Middle Platforms
        for(int i = 0; i < transform.childCount; i++)
        {
            GeneratedPlatforms.Add(transform.GetChild(i).gameObject);
        }
        if(GeneratedPlatforms.Count > 0)
        {
            foreach(GameObject platform in GeneratedPlatforms)
            {
                DestroyImmediate(platform);
            }
            GeneratedPlatforms.RemoveRange(0, GeneratedPlatforms.Count-1);
        }
        GeneratedPlatforms = new List<GameObject>();
        // Removing Ending Platform
        if(currentGeneratedEndingPlatform != null)
        {
            DestroyImmediate(currentGeneratedEndingPlatform);
        }
        // New Random
        RandomGenerator = new System.Random(generationData.GenerationSeed);
        // Giving MaximumJumpDistance, clearanceSize correct values
        generationData.MaximumJumpDistance = generationData.MaximumJumpDistance > generationData.MinimumJumpDistance ? generationData.MaximumJumpDistance : generationData.MinimumJumpDistance;
        generationData.clearanceSize = generationData.MaximumJumpDistance * clearanceMultiplier < generationData.clearanceSize ? generationData.clearanceSize : generationData.MaximumJumpDistance * clearanceMultiplier;
        
        

    }
    // Updates the Node Setup for all Node Objects
    void UpdateNodes(GameObject CurrentPlatform, List<Node> ChoosenEntry, List<Node> ExitsOfCurrentPlatform, bool isNewPlatform)
    {
        if(isNewPlatform)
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
        }
        // Nodes for CurrentPlatform
        
        NodeContainer CurrentPlatformNodeContainer = CurrentPlatform.GetComponent<NodeContainer>();
        // Node Container Update for current Platform
        EntryAndExitCombineToNodeContainer(ChoosenEntry, Exits, CurrentPlatformNodeContainer);
        // Node Container Update for this GameObject
        EntryAndExitCombineToNodeContainer(Entries, Exits, MyNodeContainer);
    }
    void EntryAndExitCombineToNodeContainer(List<Node> EntrieNodes, List<Node> ExitsNodes, NodeContainer nodeContainer)
    {
        List<Node> AllNodes = new List<Node>();
        AllNodes.InsertRange(AllNodes.Count, EntrieNodes);
        AllNodes.InsertRange(AllNodes.Count, ExitsNodes);
        nodeContainer.SetNodes(AllNodes);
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
    private bool hasNullRef()
    {
        bool hasNull = false;
        if(generationData.StartingPlatform == null)
        {
            hasNull = true;
        }
        if(generationData.EndingPlatform == null)
        {
            hasNull = true;
        }
        if(generationData.GetGenerationPlatforms() == null)
        {
            hasNull = true;
        } else
        {
            bool IsFilled = true;
            if(generationData.GetGenerationPlatforms().Count > 0)
            {
                IsFilled = false;
                for(int i = 0; i < generationData.GetGenerationPlatforms().Count; i++)
                {
                    if (generationData.GetGenerationPlatforms()[i]== null)
                    {
                        IsFilled = false;
                    }
                }
            }
            if(IsFilled)
            {
                hasNull = true;
            }
        }
        return hasNull;
    }
    bool IsEnoughSpaceAtExit(TileSize generatedTileSize, Vector3 PotentialPlatformPosition, Direction exitDirection)
    {
        // Forcing the Physics to make a simulation in Editor Mode
        Physics.autoSimulation = false;
        Physics.Simulate(Time.fixedDeltaTime);
        Physics.autoSimulation = true;
        bool IsEmpty = true;
        Vector3 clearanceVec = generationData.clearanceSize * Vector3.one;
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
        for(int x = 0; minPos.x + x <= Mathf.FloorToInt(maxPos.x) && IsEmpty; x++)
        {
            for(int z = 0; minPos.z + z <= Mathf.FloorToInt(maxPos.z) && IsEmpty; z++)
            {
                Vector3 RayPosition = new Vector3(minPos.x + x, minPos.y, minPos.z + z);
                float RayLength = Mathf.Abs(maxPos.y - minPos.y) * clearanceVec.y;
                
                if(Physics.Raycast(RayPosition, Vector3.up, RayLength))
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
        if(generationData.clearanceSize != lastGenerationData.clearanceSize)
        {
            if(generationData.clearanceSize != lastGenerationData.MaximumJumpDistance * clearanceMultiplier)
            {
                IsGenerated = false;
                Debug.Log("Different clearanceSize");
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
