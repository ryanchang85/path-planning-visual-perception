using System;
using System.Collections.Generic;
using UnityEngine;

public class PathFinderEx : MonoBehaviour
{
    // Constants
    private const int GridSize = 1000; // Increased grid size to handle larger scenes
    private const float PheromoneEvaporationRate = 0.1f;
    private const float PheromoneDepositAmount = 10.0f;
    private const int AntCount = 100;
    private const int MaxIterations = 1000;

    // Grid representation
    private float[,] pheromoneGrid;
    private float[,] potentialFieldGrid;
    private bool[,] obstacleGrid;

    // Start and end points
    private Vector3 startPoint;
    private Vector3 endPoint;

    // Path visualization
    private List<Vector3> path;

    void Start()
    {
        // Initialize grids
        InitializeGrids();

        // Set start and end points
        SetStartAndEndPoint();

        // Run the ant colony algorithm
        RunAntColonyAlgorithm();

        // Visualize the path
        VisualizePath();
    }

    // Initialize pheromone and potential field grids
    private void InitializeGrids()
    {
        pheromoneGrid = new float[GridSize, GridSize];
        potentialFieldGrid = new float[GridSize, GridSize];
        obstacleGrid = new bool[GridSize, GridSize];

        // Initialize pheromone grid with a small amount of pheromone
        for (int x = 0; x < GridSize; x++)
        {
            for (int y = 0; y < GridSize; y++)
            {
                pheromoneGrid[x, y] = 0.1f;
            }
        }

        // Load obstacle grid from an external source (e.g., a file or another script)
        // This is a placeholder for actual obstacle data loading
        LoadObstacleGrid();
    }

    // Load obstacle grid data (placeholder for actual implementation)
    private void LoadObstacleGrid()
    {
        // For simplicity, let's assume all obstacles are set to true in a certain area
        for (int x = GridSize / 4; x < 3 * GridSize / 4; x++)
        {
            for (int y = GridSize / 4; y < 3 * GridSize / 4; y++)
            {
                obstacleGrid[x, y] = true;
            }
        }
    }

    // Set start and end points (these can be set dynamically or hard-coded)
    private void SetStartAndEndPoint()
    {
        startPoint = new Vector3(0, 0, 0); // Example start point
        endPoint = new Vector3(GridSize - 1, GridSize - 1, 0); // Example end point

        // Convert world coordinates to grid coordinates
        startPoint = WorldToGrid(startPoint);
        endPoint = WorldToGrid(endPoint);
    }

    // Convert world coordinates to grid coordinates
    private Vector3 WorldToGrid(Vector3 worldPos)
    {
        return new Vector3(Mathf.FloorToInt(worldPos.x / GridSpacing), Mathf.FloorToInt(worldPos.y / GridSpacing), worldPos.z);
    }

    // Grid spacing (assuming a uniform grid)
    private float GridSpacing = 1.0f;

    // Run the ant colony algorithm
    private void RunAntColonyAlgorithm()
    {
        List<Ant> ants = new List<Ant>();

        // Initialize ants
        for (int i = 0; i < AntCount; i++)
        {
            ants.Add(new Ant(startPoint, endPoint, pheromoneGrid, obstacleGrid, potentialFieldGrid, GridSpacing));
        }

        // Iterate until maximum iterations or convergence
        for (int iteration = 0; iteration < MaxIterations; iteration++)
        {
            foreach (Ant ant in ants)
            {
                ant.SearchPath();
            }

            // Update pheromone grid
            UpdatePheromoneGrid(ants);

            // Optionally, check for convergence (e.g., if the best path hasn't changed for a certain number of iterations)
        }

        // Find the best path
        path = FindBestPath(ants);
    }

    // Update pheromone grid based on ant paths
    private void UpdatePheromoneGrid(List<Ant> ants)
    {
        // Evaporate pheromones
        for (int x = 0; x < GridSize; x++)
        {
            for (int y = 0; y < GridSize; y++)
            {
                pheromoneGrid[x, y] *= (1 - PheromoneEvaporationRate);
            }
        }

        // Deposit pheromones on ant paths
        foreach (Ant ant in ants)
        {
            foreach (Vector3 position in ant.GetPath())
            {
                int x = Mathf.FloorToInt(position.x);
                int y = Mathf.FloorToInt(position.y);

                if (x >= 0 && x < GridSize && y >= 0 && y < GridSize)
                {
                    pheromoneGrid[x, y] += PheromoneDepositAmount;
                }
            }
        }
    }

    // Find the best path among all ants
    private List<Vector3> FindBestPath(List<Ant> ants)
    {
        List<Vector3> bestPath = null;
        float shortestPathLength = float.MaxValue;

        foreach (Ant ant in ants)
        {
            List<Vector3> path = ant.GetPath();
            float pathLength = CalculatePathLength(path);

            if (pathLength < shortestPathLength)
            {
                shortestPathLength = pathLength;
                bestPath = path;
            }
        }

        return bestPath;
    }

    // Calculate the length of a path
    private float CalculatePathLength(List<Vector3> path)
    {
        float length = 0.0f;

        for (int i = 1; i < path.Count; i++)
        {
            length += Vector3.Distance(path[i - 1], path[i]);
        }

        return length;
    }

    // Visualize the path
    private void VisualizePath()
    {
        if (path != null)
        {
            Gizmos.color = Color.red;

            for (int i = 1; i < path.Count; i++)
            {
                Gizmos.DrawSphere(path[i], 0.5f); // Draw spheres at each path point
                Gizmos.DrawLine(path[i - 1], path[i]); // Draw lines between path points
            }
        }
    }

    // Ant class for the ant colony algorithm
    private class Ant
    {
        private Vector3 currentPosition;
        private Vector3 endPoint;
        private float[,] pheromoneGrid;
        private bool[,] obstacleGrid;
        private float[,] potentialFieldGrid;
        private float gridSpacing;
        private List<Vector3> path;

        public Ant(Vector3 startPosition, Vector3 endPosition, float[,] pheromoneGrid, bool[,] obstacleGrid, float[,] potentialFieldGrid, float gridSpacing)
        {
            currentPosition = startPosition;
            endPoint = endPosition;
            this.pheromoneGrid = pheromoneGrid;
            this.obstacleGrid = obstacleGrid;
            this.potentialFieldGrid = potentialFieldGrid;
            this.gridSpacing = gridSpacing;
            path = new List<Vector3>();
        }

        // Search for a path using the ant colony algorithm
        public void SearchPath()
        {
            path.Clear();
            path.Add(currentPosition);

            while (!IsEndPointReached())
            {
                Vector3 nextPosition = GetNextPosition();

                if (nextPosition != Vector3.zero && !IsObstacle(nextPosition))
                {
                    currentPosition = nextPosition;
                    path.Add(currentPosition);
                }
                else
                {
                    // Handle the case where the next position is an obstacle or out of bounds
                    // For simplicity, let's assume the ant stops searching in this case
                    break;
                }
            }
        }

        // Check if the end point has been reached
        private bool IsEndPointReached()
        {
            return (Vector3.Distance(currentPosition, endPoint) < gridSpacing);
        }

        
