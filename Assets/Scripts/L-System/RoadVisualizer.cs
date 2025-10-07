using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;

public class RoadVisualizer : MonoBehaviour
{
    //reference to the system generator
    [SerializeField]
    private LSystemGenerator generator;
    
    //List of the saved position aka the stack
    // List<Vector3> agentPositions = new List<Vector3>();
    public RoadParam roadParam;
    public Structure helperStructure;
    /*MODIFIABLE FIELDS*/
    public int roadLenght = 8;
    private int stepSize = 8;
    private double theAngleOfTheAgent = 90;
    private bool waitingForRoad = false;
    
    [SerializeField]
    private RuleGenerator ruleGenerator;
    
    /* FOR TESTING */
    [SerializeField]
    private bool fixRoad = false;
    private MemoryTracker memoryTracker = new MemoryTracker();
    /* END FOR TESTING */
    
    //Public methods
    public int getLenght()
    {
        //TODO: implement better logic that would protect from going of map or negatibve lenghts
        if (stepSize <= 0)
        {
            //for now return 1, later maybe return the abs(stepsSize);
            return 8;
        }
        else
        {
            return stepSize;
        }
    }

    public void setLenght(int lenght)
    {
        stepSize = lenght;
    }
    
    //enums for moving
    public enum Letters
    {
        Unknown = '1',
        Save = '[',
        Load = ']',
        Draw = 'F',
        TurnClockWise = '+',
        TurnCounterClockWise = '-'
    }
    
    void Start()
    {
        // string sentence = generator.GenerateTheSentence();
        // Visualize(sentence);
    
        roadParam.finishedCoroutine += () => waitingForRoad = false;
        GenerateTown();
       
        //JUST FOR A TEST 
        // ruleGenerator.GenerateAListOfRules();
    }
    
    public void GenerateTown()
    {
        /* PREPARE FOR NEW GENERATION */
        stepSize = roadLenght;
        roadParam.Reset();
        helperStructure.Reset();
        var sentence = generator.GenerateTheSentence();
        memoryTracker.UpdateMemoryTracking();
        StartCoroutine(Visualize(sentence));
    }
    private IEnumerator Visualize(string sentence)
    {
        //we need a LIFO principal the Last saved position, is the first one kicked out
        Stack<HelperClass> savedPositions = new Stack<HelperClass>();
        
        //Starting position
        Vector3 curr_pos = Vector3.zero;
        //The current dierection of the agent
        Vector3 direction = Vector3.forward;
        //We save the current position in this and then the current position 
        //is set to be the postion where we draw to
        Vector3 positionFrom = Vector3.zero;
        
        //add the current position to the position list
        // agentPositions.Add(curr_pos);

        foreach (var letter in sentence)
        {
            //if road is not palced yet
            if (waitingForRoad)
            {
                yield return new WaitForEndOfFrame();
            }
            //get the encoding 
            Letters currentLetter = (Letters)letter;

            switch (currentLetter)
            {
                case Letters.Save:
                    //save the current position
                    savedPositions.Push(new HelperClass()
                    {
                        position = curr_pos,
                        direction = direction,
                        stepSize = stepSize,
                    });
                    break;
                case Letters.Load:
                    //if we have postion saved
                    if (savedPositions.Count > 0)
                    {
                        HelperClass temp = savedPositions.Pop();
                        curr_pos = temp.position;
                        direction = temp.direction;
                        stepSize = temp.stepSize;
                    }
                    else
                    {
                        throw new System.Exception("No saved point in the stack");
                    }
                    break;
                case Letters.Draw:
                    positionFrom = curr_pos;
                    curr_pos += direction * stepSize;
                    // roadParam.PlaceStreetAtPosition(positionFrom, direction, stepSize);
                    StartCoroutine(roadParam.PlaceStreetAtPosition(positionFrom, direction, stepSize));
                    waitingForRoad = true;
                    yield return new WaitForEndOfFrame();
                    //minimise the steps size
                    stepSize -= 1;
                    // agentPositions.Add(curr_pos);
                    break;
                case Letters.TurnClockWise:
                    //create a new angle
                    direction = Quaternion.AngleAxis((float)theAngleOfTheAgent, Vector3.up) * direction;
                    break;
                case Letters.TurnCounterClockWise:
                    //Do the oposite
                    direction = Quaternion.AngleAxis(-(float)theAngleOfTheAgent, Vector3.up) * direction;
                    break;
                default:
                    break;
            }
            memoryTracker.UpdateMemoryTracking();
        }

        yield return new WaitForSeconds(0.1f);
        if (fixRoad)
        {
            roadParam.ReplaceRoad();
            memoryTracker.UpdateMemoryTracking();
        }
        
        StartCoroutine(helperStructure.PlaceStructure(roadParam.GetRoadPositions()));
        UnityEngine.Debug.Log($"Peak Memory Usage: {memoryTracker.GetPeakMemoryTracker() + helperStructure.GetStructureMemory()} MB");
    }
}
