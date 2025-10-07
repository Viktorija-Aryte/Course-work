using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class RoadParam : MonoBehaviour
{
    public Action finishedCoroutine;
    //Type of roads we can spawn
    public GameObject straight, corner, three, four, end;
    //store the position, and Gameobject for deletion and regeneration 
    private Dictionary<Vector3Int, GameObject> roadsDictionary = new Dictionary<Vector3Int, GameObject>();
    //when we build it change the connecting roads 
    private HashSet<Vector3Int> changeConnections = new HashSet<Vector3Int>();
    /* TESTING FOR SECONDARY RUN */
    private HashSet<Vector3Int> secondaryCandidate = new HashSet<Vector3Int>();
    /* END THE SECONDARY RUN */
    public float animationTime = 0.01f;
    /*For Debugging*/
    [SerializeField]
    private GameObject testPrefab;
    [SerializeField]
    private GameObject testPrefabSecondary;

    [SerializeField] 
    private Boolean isTesting = false;
    
    [SerializeField] 
    private int counterObj = 0;
    /*END for debugging*/
    public List<Vector3Int> GetRoadPositions()
    {
        return roadsDictionary.Keys.ToList();
    }
    //lenght how many road segment to place
    public IEnumerator PlaceStreetAtPosition(Vector3 startPosition, Vector3 direction, int lenght)
    {
        var normalizeDirection = Vector3Int.RoundToInt(direction);
        //the object is perfectly alligned with the world
        var rotation = Quaternion.identity;
        if (normalizeDirection.x == 0)
        {
            rotation = Quaternion.Euler(0, 90, 0);
        }

        for (int i = 0; i < lenght; i++)
        {
            var position = Vector3Int.RoundToInt(startPosition + normalizeDirection * i);
            //if dictionary already has one entry we do not spawn it again at the same spot
            
            
            if (roadsDictionary.ContainsKey(position))
            {
                //this probably has to become a candidate
                changeConnections.Add(position);
                continue;
            }
            var road = Instantiate(straight, position, rotation, transform);
            counterObj++;
            road.AddComponent<FallAnimation>();
            roadsDictionary.Add(position, road);
            
            //all the hitpoint will need to be rechecked
            
            //IDEA: if the new pisition has neiigboars and is not already placed in the 
            
            if (i == 0 || i == lenght - 1 || i == lenght - 2 || i == lenght - 3 || i == lenght - 4 || i == lenght - 5)
            {
                if (isTesting)
                {
                    Instantiate(testPrefab, position, Quaternion.identity);
                }
                //if straight on end we need to fix the road type
                changeConnections.Add(position);
            }

            yield return new WaitForSeconds(animationTime);
        }

        finishedCoroutine?.Invoke();
    }
    
    public void ReplaceRoad()
    {
        
        //for each candidate of the road that will need to get replaced
        foreach (var road in changeConnections)
        {
            List<Directions> inWhatDirectionNeighboar = Placement.InWhatDirectionNeightbour(road, roadsDictionary.Keys);

            Quaternion rotation = Quaternion.identity;
            // Debug.Log("Position" + road + "Neighboars" + inWhatDirectionNeighboar.Count);
            
            if (inWhatDirectionNeighboar.Count == 1)
            {
                
                //If this is the end of the road (Tupikas)
                
                //Destroy the current road tile
                Destroy(roadsDictionary[road]);
                if (inWhatDirectionNeighboar.Contains(Directions.Back))
                {
                    //we rotate 90 degrees around the Y Axis
                    rotation = Quaternion.Euler(0, 90, 0);
                }
                else if (inWhatDirectionNeighboar.Contains(Directions.Left))
                {
                    //we rotate 180 degrees around Y axis
                    rotation = Quaternion.Euler(0, 180, 0);
                }
                else if (inWhatDirectionNeighboar.Contains(Directions.Forward))
                {
                    rotation = Quaternion.Euler(0, -90, 0);
                }
                //for the last one we keep rotation as it is because it follows the X axis
                // Debug.Log("Spawn end road at " + road);
                roadsDictionary[road] = Instantiate(end, road, rotation, transform);
                counterObj++;

            }
            else if (inWhatDirectionNeighboar.Count == 2)
            {
                
                // Destroy(roadsDictionary[road]);
                // roadsDictionary.Remove(road);
                //if it is a straight road we skip the iteration
                if ((inWhatDirectionNeighboar.Contains(Directions.Back) &&
                     inWhatDirectionNeighboar.Contains(Directions.Forward))
                    || (inWhatDirectionNeighboar.Contains(Directions.Left) &&
                        inWhatDirectionNeighboar.Contains(Directions.Right)))
                {
                    // Debug.Log("Position " + road);
                    // if (inWhatDirectionNeighboar.Contains(Directions.Forward) ||
                    //     inWhatDirectionNeighboar.Contains(Directions.Back))
                    // {
                    //     rotation = Quaternion.Euler(0, 90, 0);
                    // }
                    // roadsDictionary[road] = Instantiate(straight, road, rotation, transform);
                    // Debug.Log("Spawn straight road at " + road);
                    continue;
                }
                
                //if no its a corner 
                Destroy(roadsDictionary[road]);
                if (inWhatDirectionNeighboar.Contains(Directions.Forward) && inWhatDirectionNeighboar.Contains(Directions.Right))
                {
                    //we rotate 90 degrees around the Y Axis
                    rotation = Quaternion.Euler(0, 90, 0);
                }
                else if (inWhatDirectionNeighboar.Contains(Directions.Right) && inWhatDirectionNeighboar.Contains(Directions.Back))
                {
                    //we rotate 180 degrees around Y axis
                    rotation = Quaternion.Euler(0, 180, 0);
                }
                else if (inWhatDirectionNeighboar.Contains(Directions.Left) && inWhatDirectionNeighboar.Contains(Directions.Back))
                {
                    rotation = Quaternion.Euler(0, -90, 0);
                }
                
                roadsDictionary[road] = Instantiate(corner, road, rotation, transform);
                counterObj++;
            }
            else if (inWhatDirectionNeighboar.Count == 3)
            {
                //three way road
                Destroy(roadsDictionary[road]);
                if (inWhatDirectionNeighboar.Contains(Directions.Right) &&
                    inWhatDirectionNeighboar.Contains(Directions.Back) &&
                    inWhatDirectionNeighboar.Contains(Directions.Left))
                {
                    rotation = Quaternion.Euler(0, 90, 0);
                }
                else if (inWhatDirectionNeighboar.Contains(Directions.Left) && 
                         inWhatDirectionNeighboar.Contains(Directions.Back) &&
                         inWhatDirectionNeighboar.Contains(Directions.Forward))
                {
                    rotation = Quaternion.Euler(0, 180, 0);
                }
                else if (inWhatDirectionNeighboar.Contains(Directions.Left) &&
                         inWhatDirectionNeighboar.Contains(Directions.Forward) &&
                         inWhatDirectionNeighboar.Contains(Directions.Right))
                {
                    rotation = Quaternion.Euler(0, -90, 0);
                }
                roadsDictionary[road] = Instantiate(three, road, rotation, transform);
                counterObj++;
            }
            else
            {
                //four way road
                
                //Destroy the current road tile
                Destroy(roadsDictionary[road]);
                //instantiate the four way road
                roadsDictionary[road] = Instantiate(four, road, rotation, transform);
                counterObj++;
            }
        }
    }

    /* WILL HAVE TO DO A SECOND PASS to fix some other roads that were straight and did not have neighboars when created */
    
    public void Reset()
    {
        foreach (var item in roadsDictionary.Values)
        {
            Destroy(item);
        }

        roadsDictionary.Clear();
        changeConnections = new HashSet<Vector3Int>();
    }
    public void Test()
    {
        Debug.Log("The instantiated obj = " + counterObj);
    }

    
}
