using System.Collections;
using UnityEngine;

namespace Assets._2D_Maze_Generator_.Scripts.Maze
{
    public class MazeManager : MonoBehaviour
    {
        public int width = 10;
        public int height = 10;

        // Renamed to avoid hiding Component.renderer
        public MazeRenderer mazeRenderer;

        void Start()
        {
            // Find the MazeRenderer component in the scene
            mazeRenderer = FindFirstObjectByType<MazeRenderer>();
            
            if (mazeRenderer == null)
            {
                Debug.LogError("MazeRenderer not found in the scene!");
                return;
            }

            MazeGenerator generator = new MazeGenerator(width, height);
            MazeCell[,] maze = generator.GenerateMaze();
            mazeRenderer.RenderMaze(maze);
        }
    }
}