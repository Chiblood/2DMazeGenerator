using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator
{
    public int Width { get; set; }
    public int Height { get; set; }
    public MazeCell[,] Cells;
    private Stack<MazeCell> CellStack = new Stack<MazeCell>();
    private System.Random rand = new System.Random();

    public MazeGenerator(int width, int height)
    {
        this.Width = width;
        this.Height = height;
        Cells = new MazeCell[Width, Height];

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                Cells[x, y] = new MazeCell(x, y);
            }
        }
        GenerateMaze();
    }

    public MazeCell[,] GenerateMaze()
    {
        Debug.Log("Generating maze using Recursive Backtracking...");
        MazeCell start = Cells[0, 0];
        start.Visited = true;
        CellStack.Push(start);

        while (CellStack.Count > 0)
        {
            MazeCell current = CellStack.Peek();
            MazeCell next = GetUnvisitedNeighbor(current);

            if (next != null)
            {
                next.Visited = true;
                Debug.Log($"Removing cell wall from ({current.X}, {current.Y}) to ({next.X}, {next.Y}).");
                RemoveWall(current, next);
                CellStack.Push(next);
            }
            else
            {
                CellStack.Pop(); // Backtrack
            }
        }
        return Cells;
    }

    private MazeCell GetUnvisitedNeighbor(MazeCell mazeCell) // returns a random unvisited neighbor or null if none exist
    {
        List<MazeCell> neighbors = new List<MazeCell>();

        int x = mazeCell.X;
        int y = mazeCell.Y;
        if (x > 0 && !Cells[x - 1, y].Visited) neighbors.Add(Cells[x - 1, y]); // Left
        if (x < Width - 1 && !Cells[x + 1, y].Visited) neighbors.Add(Cells[x + 1, y]); // Right
        if (y > 0 && !Cells[x, y - 1].Visited) neighbors.Add(Cells[x, y - 1]); // Down
        if (y < Height - 1 && !Cells[x, y + 1].Visited) neighbors.Add(Cells[x, y + 1]); // Up

        if (neighbors.Count == 0) return null;

        else return neighbors[rand.Next(neighbors.Count)];
    }

    private void RemoveWall(MazeCell current, MazeCell next)
    {
        // Determine the relative position of next to current
        int xDiff = current.X - next.X;
        int yDiff = current.Y - next.Y;

        // Remove the wall between current and next
        // Walls array: [Top, Right, Bottom, Left] = [0, 1, 2, 3]
        if (xDiff == 1) { current.Walls[3] = false; next.Walls[1] = false; } // Moving Left
        else if (xDiff == -1) { current.Walls[1] = false; next.Walls[3] = false; } // Moving Right
        else if (yDiff == 1) { current.Walls[2] = false; next.Walls[0] = false; } // Moving Down
        else if (yDiff == -1) { current.Walls[0] = false; next.Walls[2] = false; } // Moving Up
    }

    #region Maze Generation Algorithms
    public void RecursiveBacktracking()
    {
        // Implement the Recursive Backtracking algorithm here
        // This is a placeholder for the actual algorithm implementation.
    }
    public void PrimsAlgorithm()
    {
        // Implement Prim's algorithm here
        // This is a placeholder for the actual algorithm implementation.
    }

    public void KruskalsAlgorithm()
    {
        // Implement Kruskal's algorithm here
        // This is a placeholder for the actual algorithm implementation.
    }
    public void RecursiveDivision()
    {
        // Implement Recursive Division algorithm here
        // This is a placeholder for the actual algorithm implementation.
    }

    public void AldousBroder()
    {
        // Implement Aldous-Broder algorithm here
        // This is a placeholder for the actual algorithm implementation.
    }

    public void WilsonsAlgorithm()
    {
        // Considered hard to implement
        // Implement Wilson's algorithm here
        // This is a placeholder for the actual algorithm implementation.
    }
    #endregion
}
