using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// @Author Markus Huth
/// </summary>
[Serializable]
public class LevelNode
{
    public Vector3 Position = Vector3.zero;
    public int GroupID = 0;
    public bool IsExit = true;
    public bool IsEntry = true;
    public Direction Direction = Direction.North;
    public static Direction getOppositeDirection(Direction NormalDirection)
    {
        Direction OppositeDirection = Direction.North;
        switch (NormalDirection){
            case Direction.North:
                OppositeDirection = Direction.South;
                break;
            case Direction.East:
                OppositeDirection = Direction.West;
                break;
            case Direction.South:
                OppositeDirection = Direction.North;
                break;
            case Direction.West:
                OppositeDirection = Direction.East;
                break;
        }
        return OppositeDirection;
    }
}
public enum Direction
{
    North = 0,
    East = 1,
    South = 2,
    West = 3
}