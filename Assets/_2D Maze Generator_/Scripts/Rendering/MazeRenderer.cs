using UnityEngine;

public class MazeRenderer : MonoBehaviour
{
    public GameObject WallPrefab;
    public GameObject FloorPrefab;
    public float CellSize = 1f;

    public void RenderMaze(MazeCell[,] cell)
    {
        int width = cell.GetLength(0);
        int height = cell.GetLength(1);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                MazeCell current = cell[x, y];
                Vector3 cellPosition = new Vector3(x * CellSize, y * CellSize, 0 );

                // Instantiate floor or wall based on cell properties
                if (FloorPrefab != null)
                    Instantiate(FloorPrefab, cellPosition, Quaternion.identity, transform);

                // Top wall
                if (cell[x, y].Walls[0])
                    Instantiate(WallPrefab, cellPosition + new Vector3(0, CellSize / 2, 0), Quaternion.identity, transform);

                // Right wall
                if (cell[x, y].Walls[1])
                    Instantiate(WallPrefab, cellPosition + new Vector3(CellSize / 2, 0, 0), Quaternion.Euler(0, 0, 90), transform);

                // Bottom wall
                if (cell[x, y].Walls[2])
                    Instantiate(WallPrefab, cellPosition + new Vector3(0, -CellSize / 2, 0), Quaternion.identity, transform);

                // Left wall
                if (cell[x, y].Walls[3])
                    Instantiate(WallPrefab, cellPosition + new Vector3(-CellSize / 2, 0, 0), Quaternion.Euler(0, 0, 90), transform);
            }
        }
    }
}
