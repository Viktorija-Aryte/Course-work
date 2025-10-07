using System.Collections.Generic;
using UnityEngine;

public static class Placement 
{
    /*
     * @param
     * position - position of the checked tile
     * ICollectoion collection - is the tile placed in that position
     * its an interface so we could reuse
     */
    public static List<Directions> InWhatDirectionNeightbour(Vector3Int origin, ICollection<Vector3Int> listOfTiles)
    {
        List<Directions> neighboars = new List<Directions>();
        //check to the right -> (1, 0, 0)
        if (listOfTiles.Contains(origin + Vector3Int.right))
        {
            //Add that it has neightboars on the right
            neighboars.Add(Directions.Right);
        }
        //check to the left -> (-1, 0, 0)
        if (listOfTiles.Contains(origin + Vector3Int.left))
        {
            neighboars.Add(Directions.Left);
        }
        //check forward -> (0, 0, 1)
        if (listOfTiles.Contains(origin + Vector3Int.forward))
        {
            neighboars.Add(Directions.Forward);
        }
        //check back -> (0, 0, -1)
        if (listOfTiles.Contains(origin + Vector3Int.back))
        {
            neighboars.Add(Directions.Back);
        }
        return neighboars;
    }

    internal static Vector3Int GetOffset(Directions direction)
    {
        switch (direction)
        {
            case Directions.Forward:
                return Vector3Int.forward;
            case Directions.Back:
                return Vector3Int.back;
            case Directions.Left:
                return Vector3Int.left;
            case Directions.Right:
                return Vector3Int.right;
        }
        throw new System.Exception("Invalid direction");
    }

    //get the direction so the house would be facing the road
    public static Directions GetDirectionToRoad(Directions direction)
    {
        //return the inverse of the direction
        switch (direction)
        {
            case Directions.Forward:
                return Directions.Back;
            case Directions.Back:
                return Directions.Forward;
            case Directions.Left:
                return Directions.Right;
            case Directions.Right:
                return Directions.Left;
            default:
                break;
        }
        throw new System.Exception("Invalid direction");
    }
}
