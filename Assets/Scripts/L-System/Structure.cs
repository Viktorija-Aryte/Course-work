using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

//TODOD: create a probability that in this position a house will be placed so its not so smushed
public class Structure : MonoBehaviour
{
    [SerializeField]
    private ChoooseHouseHelper[] prefabs;
    public Dictionary<Vector3Int, GameObject> structureDictionary = new Dictionary<Vector3Int, GameObject>();
    [SerializeField] 
    private bool randomHousePlacement = false;
    
    [SerializeField] 
    [Range(0,1)]
    private double probabilityThatItsNotPlaced = 0.5f;

    private int countObjHouse = 0;
    public float animationTime = 0.01f;
    
    /* For TESTING
     */
    private MemoryTracker memoryTrackerStructure = new MemoryTracker();
    public IEnumerator PlaceStructure(List<Vector3Int> roadPoints)
    {
        Dictionary<Vector3Int, Directions> canPlaceBuilding = FindFreeSpots(roadPoints);
        List<Vector3Int> cannotPlaceHere = new List<Vector3Int>();
        // Dictionary<Vector3Int, Directions> freeSpots = new Dictionary<Vector3Int, Directions>();
        //for every free spot next to the road
        foreach (var freeSpot in canPlaceBuilding)
        {
            //after we check that the building cannot be placed here we check if we skip this
            if (cannotPlaceHere.Contains(freeSpot.Key) || CannotBePlaceRandom())
            {
                //if the spot is blocked by another building dont allow other to be placed
                continue;
            }
            
            var rotation = Quaternion.identity;
            switch (freeSpot.Value)
            {
                case Directions.Forward:
                    rotation = Quaternion.Euler(0, 90, 0);
                    break;
                case Directions.Back:
                    rotation = Quaternion.Euler(0, -90, 0);
                    break;
                case Directions.Right:
                    rotation = Quaternion.Euler(0, 180, 0);
                    break;
                default:
                    break;
            }
            //go thru the types of building
            for (int i = 0; i < prefabs.Length; i++)
            {
                if (prefabs[i].howMuchCanBePlaced == -1)
                {
                    var house = SpawnBuilding(prefabs[i].GetRandomHouse(), freeSpot.Key, rotation);
                    structureDictionary.Add(freeSpot.Key, house);
                    break;
                }

                if (prefabs[i].CanPlaceBuilding())
                {
                    if (prefabs[i].spaceTheyareTakinng > 1)
                    {
                        //if size wrong do something else
                        //if we need tree spots for the building we block half in each direciton
                        var part = Mathf.FloorToInt(prefabs[i].spaceTheyareTakinng / 2.0f);
                        List<Vector3Int> temp = new List<Vector3Int>();
                        if (canBuildingFit(part, canPlaceBuilding, freeSpot, cannotPlaceHere, ref temp))
                        {
                            cannotPlaceHere.AddRange(temp);
                            var house = SpawnBuilding(prefabs[i].GetRandomHouse(), freeSpot.Key, rotation);
                            structureDictionary.Add(freeSpot.Key, house);
                            foreach (var pos in temp)
                            {
                                //fill the buildings taken positions
                                structureDictionary.Add(pos, house);
                            }
                        }
                    }
                    else
                    {
                        //if everything is as it should place building
                        var house = SpawnBuilding(prefabs[i].GetRandomHouse(), freeSpot.Key, rotation);
                        structureDictionary.Add(freeSpot.Key, house);
                        
                    }

                    break;
                }
            }
            yield return new WaitForSeconds(animationTime);
        }

        memoryTrackerStructure.UpdateMemoryTracking();
    }

    private GameObject SpawnBuilding(GameObject prefab, Vector3Int position, Quaternion rotation)
    {
        var newObject = Instantiate(prefab, position, rotation, transform);
        countObjHouse++;
        newObject.AddComponent<FallAnimation>();
        return newObject;
    }
    private Dictionary<Vector3Int, Directions> FindFreeSpots(List<Vector3Int> roadPoints)
    {
        Dictionary<Vector3Int, Directions> freeSpots = new Dictionary<Vector3Int, Directions>();
        foreach (var position in roadPoints)
        {
            //if it does not have a neighboard in that position place a house
            var neightDir = Placement.InWhatDirectionNeightbour(position, roadPoints);
            foreach (Directions direction in Enum.GetValues(typeof(Directions)))
            {
                if (neightDir.Contains(direction) == false)
                {
                    var newPosition = position + Placement.GetOffset(direction);
                    //if this position is already there, skip
                    if (freeSpots.ContainsKey(newPosition))
                    {
                        continue;
                    }
                    freeSpots.Add(newPosition, Placement.GetDirectionToRoad(direction));
                }
            }
        }
        return freeSpots;
    }

    private bool canBuildingFit(int number, Dictionary<Vector3Int, Directions> freeSpots, KeyValuePair<Vector3Int, Directions> curr_position, List<Vector3Int> cannotPlaceList, ref List<Vector3Int> tempBlocked)
    {
        Vector3Int direction = Vector3Int.zero;
        if (curr_position.Value == Directions.Back || curr_position.Value == Directions.Forward)
        {
            direction = Vector3Int.right;
        }
        else
        {
            direction = new Vector3Int(0, 0, 1);
        }
        for(int i = 1; i < number; i++)
        {
            //check one position to the right
            var pos1 = curr_position.Key + direction * 1;
            //check one position to the left
            var pos2 = curr_position.Key - direction * 1;
            //if there are no free positions in those direction, then the building does not fit
            if (!freeSpots.ContainsKey(pos1) || !freeSpots.ContainsKey(pos2) || cannotPlaceList.Contains(pos1) || cannotPlaceList.Contains(pos2))
            {
                return false;
            }
            //else add as this is the reserved spot for that building
            tempBlocked.Add(pos1);
            tempBlocked.Add(pos2);
            
        }
        return true;
    }
    public void Reset()
    {
        foreach (var item in structureDictionary.Values)
        {
            Destroy(item);
        }
        structureDictionary.Clear();
        foreach (var buildingType in prefabs)
        {
            buildingType.Reset();
        }

    }
    private bool CannotBePlaceRandom()
    {
        if (Random.value < probabilityThatItsNotPlaced && randomHousePlacement)
        {
            return true;
        }

        return false;
    }

    public void PrintTest()
    {
        Debug.Log("House counter value = " + countObjHouse);
    }

    public float GetStructureMemory()
    {
        return memoryTrackerStructure.GetPeakMemoryTracker();
    }


}
