using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotentialFieldAntColony : MonoBehaviour
{
    // ... (Existing code remains unchanged)
    // Grid size
    public int gridSize = 20;
    // Number of ants
    public int antCount = 50;
    // Pheromone decay rate
    public float pheromoneDecay = 0.1f;
    // Initial pheromone amount
    public float initialPheromone = 1.0f;
    // Evaporation rate of pheromones
    public float evaporationRate = 0.5f;
    // Maximum number of iterations
    public int maxIterations = 200;
    // Potential field strength
    public float potentialFieldStrength = 10.0f;
    // Potential field decay coefficient
    public float potentialFieldDecay = 0.95f;
    // Number of obstacles
    public int obstacleCount = 10;
    // Obstacle size
    public int obstacleSize = 2;
    // Path color for visualization
    public Color pathColor = Color.red;
    // Pheromone color for visualization
    public Color pheromoneColor = Color.blue;
    // Potential field color for visualization
    public Color potentialFieldColor = Color.green;

    private float[,] pheromoneGrid; // Pheromone grid
    private float[,] potentialFieldGrid; // Potential field grid
    private bool[,] obstacleGrid; // Obstacle grid
    private List<Vector2Int>[] paths; // Store the paths of all ants
    private Vector2Int startPoint; // Starting point
    private Vector2Int endPoint; // Ending point
    private List<Vector2Int> obstacles; // Store the positions of obstacles
    // New: Parameters for dynamically adjusting the potential field
    public float potentialFieldAdjustRate = 0.1f; // Potential field adjustment rate
    public int adjustIterations = 50; // Number of iterations for adjusting the potential field

  // Path smoothing parameter
public int smoothingIterations = 10; // Number of smoothing iterations

// Obstacle influence range
public int obstacleInfluenceRange = 1; // Range of obstacle influence

// Other member variables

void Start()
{
    // Initialize grids
    pheromoneGrid = new float[gridSize, gridSize];
    potentialFieldGrid = new float[gridSize, gridSize];
    obstacleGrid = new bool[gridSize, gridSize];
    paths = new List<Vector2Int>[antCount];
    obstacles = new List<Vector2Int>();

    // Initialize start and end points
    startPoint = new Vector2Int(0, 0);
    endPoint = new Vector2Int(gridSize - 1, gridSize - 1);

    // Initialize pheromone grid and potential field grid
    for (int i = 0; i < gridSize; i++)
    {
        for (int j = 0; j < gridSize; j++)
        {
            pheromoneGrid[i, j] = initialPheromone;
            potentialFieldGrid[i, j] = 0.0f;
            obstacleGrid[i, j] = false;
        }
    }

    // Randomly generate obstacles
    GenerateObstacles();

    // Set potential field at the end point
    SetPotentialField(endPoint, potentialFieldStrength);

    // Start the potential field ant colony algorithm
    StartCoroutine(PotentialFieldAntColonyAlgorithm());

    // New: Initialize obstacle influence grid (used to calculate the influence of obstacles on the potential field)
    obstacleInfluenceGrid = new float[gridSize, gridSize];
    InitializeObstacleInfluenceGrid();
}

// ... (Existing code remains unchanged)


 IEnumerator PotentialFieldAntColonyAlgorithm()
{
    for (int iteration = 0; iteration < maxIterations; iteration++)
    {
        // Reset paths
        for (int i = 0; i < antCount; i++)
        {
            paths[i] = new List<Vector2Int>();
        }

        // Place ants
        for (int i = 0; i < antCount; i++)
        {
            Vector2Int currentPosition = startPoint;
            paths[i].Add(currentPosition);

            // Ant movement
            while (currentPosition != endPoint)
            {
                Vector2Int nextPosition = GetNextPosition(currentPosition);

                // Check for obstacles
                if (obstacleGrid[nextPosition.x, nextPosition.y])
                {
                    // If an obstacle is encountered, backtrack to the previous position and reselect the path
                    paths[i].RemoveAt(paths[i].Count - 1);
                    break;
                }

                paths[i].Add(nextPosition);
                currentPosition = nextPosition;
            }
        }

        // Update pheromone grid and potential field grid
        UpdatePheromoneGrid();
        UpdatePotentialFieldGrid();

        // Visualize paths, pheromone grid, and potential field grid
        DrawPathsAndGrids();

        // Wait for one frame to visualize
        yield return new WaitForEndOfFrame();
    }

    // Output the best path
    List<Vector2Int> bestPath = FindBestPath();
    Debug.Log("Best Path: " + string.Join(" -> ", bestPath.ConvertAll(p => p.ToString())));
}


  // Select the next position based on the current position and potential field
Vector2Int GetNextPosition(Vector2Int currentPosition)
{
    List<Vector2Int> neighbors = GetNeighbors(currentPosition);
    float[] probabilities = new float[neighbors.Count];

    // Calculate the probability of selecting each neighbor (combining pheromones and potential field)
    float sum = 0.0f;
    for (int i = 0; i < neighbors.Count; i++)
    {
        Vector2Int neighbor = neighbors[i];
        float pheromone = pheromoneGrid[neighbor.x, neighbor.y];
        float potentialField = potentialFieldGrid[neighbor.x, neighbor.y];

        // If an obstacle is encountered, reduce the probability of selecting this neighbor
        if (obstacleGrid[neighbor.x, neighbor.y])
        {
            pheromone *= 0.1f; // Obstacles have an attenuating effect on pheromones
        }

        probabilities[i] = (pheromone + potentialField) / (pheromone + potentialField + 1.0f); // Normalize
        sum += probabilities[i];
    }

    // Normalize probabilities
    for (int i = 0; i < probabilities.Length; i++)
    {
        probabilities[i] /= sum;
    }

    // Select the next position based on probabilities
    float randomValue = UnityEngine.Random.value;
    float cumulativeProbability = 0.0f;
    for (int i = 0; i < probabilities.Length; i++)
    {
        cumulativeProbability += probabilities[i];
        if (randomValue < cumulativeProbability)
        {
            return neighbors[i];
        }
    }

    // If all probabilities are too small, select one randomly (theoretically should not happen)
    return neighbors[UnityEngine.Random.Range(0, neighbors.Count)];
}

// Get the neighbor positions of the current position

List<Vector2Int> GetNeighbors(Vector2Int position)
{
    List<Vector2Int> neighbors = new List<Vector2Int>();

    // Add neighbors in the up, down, left, and right directions (considering boundaries)
    if (position.x > 0) neighbors.Add(new Vector2Int(position.x - 1, position.y));
    if (position.x < gridSize - 1) neighbors.Add(new Vector2Int(position.x + 1, position.y));
    if (position.y > 0) neighbors.Add(new Vector2Int(position.x, position.y - 1));
    if (position.y < gridSize - 1) neighbors.Add(new Vector2Int(position.x, position.y + 1));

    return neighbors;
}

// Update the pheromone grid
void UpdatePheromoneGrid()
{
    // Evaporate pheromones
    for (int i = 0; i < gridSize; i++)
    {
        for (int j = 0; j < gridSize; j++)
        {
            pheromoneGrid[i, j] *= (1 - evaporationRate);
        }
    }

    // Add new pheromones
    foreach (var path in paths)
    {
        for (int i = 0; i < path.Count - 1; i++)
        {
            Vector2Int current = path[i];
            Vector2Int next = path[i + 1];
            pheromoneGrid[current.x, current.y] += 1.0f / path.Count; // The shorter the path, the more pheromones
            pheromoneGrid[next.x, next.y] += 1.0f / path.Count;
        }
    }

    // Apply decay
    for (int i = 0; i < gridSize; i++)
    {
        for (int j = 0; j < gridSize; j++)
        {
            pheromoneGrid[i, j] *= (1 - pheromoneDecay);
        }
    }
}

// Initialize the obstacle influence grid
void InitializeObstacleInfluenceGrid()
{
    for (int i = 0; i < gridSize; i++)
    {
        for (int j = 0; j < gridSize; j++)
        {
            obstacleInfluenceGrid[i, j] = 0.0f;
        }
    }

    foreach (var obstacle in obstacles)
    {
        for (int i = obstacle.x - obstacleInfluenceRange; i <= obstacle.x + obstacleInfluenceRange; i++)
        {
            for (int j = obstacle.y - obstacleInfluenceRange; j <= obstacle.y + obstacleInfluenceRange; j++)
            {
                if (i >= 0 && i < gridSize && j >= 0 && j < gridSize)
                {
                    float distance = Vector2Int.Distance(new Vector2Int(i, j), obstacle);
                    if (distance <= obstacleInfluenceRange)
                    {
                        obstacleInfluenceGrid[i, j] = 1.0f / (distance + 1.0f); // Calculate influence value based on distance
                    }
                }
            }
        }
    }
}


// Dynamically adjust the potential field
void AdjustPotentialField()
{
    for (int iteration = 0; iteration < adjustIterations; iteration++)
    {
        float[,] newPotentialFieldGrid = new float[gridSize, gridSize];

        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                float potentialField = potentialFieldGrid[i, j];

                // Consider obstacle influence
                potentialField -= obstacleInfluenceGrid[i, j] * potentialFieldAdjustRate;

                // Consider other dynamic adjustment factors (omitted here)

                // Apply the adjusted potential field value
                newPotentialFieldGrid[i, j] = potentialField;
            }
        }

        potentialFieldGrid = newPotentialFieldGrid;
    }
}

// Path smoothing function
List<Vector2Int> SmoothPath(List<Vector2Int> path)
{
    List<Vector2Int> smoothedPath = new List<Vector2Int>(path);

    for (int iteration = 0; iteration < smoothingIterations; iteration++)
    {
        List<Vector2Int> newSmoothedPath = new List<Vector2Int>();

        for (int i = 1; i < smoothedPath.Count - 1; i++)
        {
            Vector2Int prev = smoothedPath[i - 1];
            Vector2Int current = smoothedPath[i];
            Vector2Int next = smoothedPath[i + 1];

            // Calculate the smoothed position (using a simple averaging method here)
            Vector2Int smoothedPosition = (prev + current + next) / 3;

            // Ensure the smoothed position is within the grid
            smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, 0, gridSize - 1);
            smoothedPosition.y = Mathf.Clamp(smoothedPosition.y, 0, gridSize - 1);

            newSmoothedPath.Add(smoothedPosition);
        }

        // Add the start and end points (unaffected by smoothing)
        newSmoothedPath.Insert(0, smoothedPath[0]);
        newSmoothedPath.Add(smoothedPath[smoothedPath.Count - 1]);

        smoothedPath = newSmoothedPath;
    }

    return smoothedPath;
}


 // Update the potential field grid function, with dynamic adjustment of the potential field
void UpdatePotentialFieldGrid()
{
    // Decay the potential field
    for (int i = 0; i < gridSize; i++)
    {
        for (int j = 0; j < gridSize; j++)
        {
            potentialFieldGrid[i, j] *= potentialFieldDecay;
        }
    }

    // Set the potential field at the end point (can be dynamically adjusted)
    SetPotentialField(endPoint, potentialFieldStrength);

    // Dynamically adjust the potential field
    AdjustPotentialField();

    // Other potential field sources, such as obstacles, can be added (omitted here, already handled in InitializeObstacleInfluenceGrid)
}

// Find the best path function, with path smoothing
List<Vector2Int> FindBestPath()
{
    List<Vector2Int> bestPath = paths[0];
    int shortestLength = bestPath.Count;

    for (int i = 1; i < paths.Length; i++)
    {
        if (paths[i].Count < shortestLength)
        {
            shortestLength = paths[i].Count;
            bestPath = paths[i];
        }
    }

    // Smooth the best path
    bestPath = SmoothPath(bestPath);

    return bestPath;
}

// ... (Functions for visualizing paths, pheromone grids, and potential field grids, can be further optimized and expanded)

// New: Visualize the obstacle influence grid (optional)
void DrawObstacleInfluenceGrid()
{
    // ... (Visualization code, can use Gizmos or custom rendering methods)
}

// ... (Other possible functions and code, such as path optimization algorithms, support for multiple start and end points, etc.)

}








































































































































































































