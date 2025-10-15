using UnityEngine;

public class MazeCell
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public bool Visited { get; set; }
    public bool[] Walls { get; private set; } // Top, Right, Bottom, Left
    public MazeCell(int x, int y)
    {
        X = x;
        Y = y;
        Visited = false;
        Walls = new bool[] { true, true, true, true }; // All walls are present initially
    }
}
