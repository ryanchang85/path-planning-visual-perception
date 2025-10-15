using UnityEngine;
using System.Collections.Generic;

public class VisualSaliencyACO : MonoBehaviour
{
    // Parameters
    public int numAnts = 50; // Number of ants
    public int maxIterations = 100; // Maximum number of iterations
    public float alpha = 2.0f; // Importance of pheromones in the transition probability
    public float beta = 3.0f;  // Importance of the potential field in the transition probability
    public float gamma = 2.0f; // Importance of visual saliency in the transition probability
    public float evaporationRate = 0.25f; // Rate of pheromone evaporation
    public float initialPheromone = 0.05f; // Initial pheromone level

    // Grids
    private Grid grid; // Grid representation of the environment
    private float[,] pheromoneGrid; // Grid storing pheromone levels
    private float[,] potentialFieldGrid; // Grid storing potential field values
    private float[,] visualSaliencyGrid; // Grid storing visual saliency values

    // Ants
    private List<Ant> ants = new List<Ant>(); // List of ants participating in the ACO algorithm

    // Start is called before the first frame update
    void Start()
    {
        // Initialize grid and associated grids
        grid = new Grid(this.transform); // Initialize the grid with the current transform
        pheromoneGrid = new float[grid.width, grid.height]; // Initialize pheromone grid
        potentialFieldGrid = new float[grid.width, grid.height]; // Initialize potential field grid
        visualSaliencyGrid = new float[grid.width, grid.height]; // Initialize visual saliency grid

        // Initialize pheromone grid with initial values
        for (int x = 0; x < grid.width; x++)
        {
            for (int y = 0; y < grid.height; y++)
            {
                pheromoneGrid[x, y] = initialPheromone; // Set initial pheromone level
            }
        }

        // Initialize ants
        for (int i = 0; i < numAnts; i++)
        {
            ants.Add(new Ant(grid, this)); // Create and add a new ant to the list
        }

        // Start executing the ACO algorithm
        RunACO(); // Begin the ACO process
    }

    // Update is called once per frame
    void Update()
    {
        // Visualize the pheromone grid, potential field grid, and ant paths for debugging
        Visualize(); // Display visualizations
    }

    private void RunACO()
    {
        for (int iteration = 0; iteration < maxIterations; iteration++)
        {
            // Reset ant data for the new iteration
            foreach (Ant ant in ants)
            {
                ant.Reset(); // Clear ant's path and other data
            }

            // Allow ants to explore the grid and build paths
            foreach (Ant ant in ants)
            {
                ant.Explore(); // Let the ant find a path
            }

            // Update pheromone levels based on the ants' paths
            UpdatePheromones(); // Adjust pheromone levels
        }
    }

    private void UpdatePheromones()
    {
        // Evaporate pheromones to simulate their decay over time
        for (int x = 0; x < grid.width; x++)
        {
            for (int y = 0; y < grid.height; y++)
            {
                pheromoneGrid[x, y] *= (1 - evaporationRate); // Apply evaporation rate
            }
        }

        // Deposit pheromones along the ants' paths
        foreach (Ant ant in ants)
        {
            for (int i = 0; i < ant.path.Count - 1; i++)
            {
                int x1 = ant.path[i].x; // Starting position x-coordinate
                int y1 = ant.path[i].y; // Starting position y-coordinate
                int x2 = ant.path[i + 1].x; // Ending position x-coordinate
                int y2 = ant.path[i + 1].y; // Ending position y-coordinate

                pheromoneGrid[x1, y1] += 1.0f / ant.path.Count; // Deposit pheromone at the starting position
                pheromoneGrid[x2, y2] += 1.0f / ant.path.Count; // Deposit pheromone at the ending position
            }
        }
    }

private void Visualize()
{
    // Visualize the pheromone grid
    Gizmos.color = Color.red;
    Gizmos.matrix = transform.localToWorldMatrix;
    for (int x = 0; x < grid.width; x++)
    {
        for (int y = 0; y < grid.height; y++)
        {
            float pheromone = pheromoneGrid[x, y]; // Retrieve pheromone level
            float size = pheromone * 0.1f; // Calculate cube size based on pheromone level
            Gizmos.DrawCube(new Vector3(x, y, 0), new Vector3(size, size, 0.1f)); // Draw a cube to represent pheromone level
        }
    }

    // Visualize the potential field grid
    Gizmos.color = Color.blue;
    for (int x = 0; x < grid.width; x++)
    {
        for (int y = 0; y < grid.height; y++)
        {
            float potential = potentialFieldGrid[x, y]; // Retrieve potential field value
            float size = potential * 0.1f; // Calculate cube size based on potential field value
            Gizmos.DrawCube(new Vector3(x, y, 0), new Vector3(size, size, 0.1f)); // Draw a cube to represent potential field value
        }
    }

    // Visualize the paths taken by ants
    Gizmos.color = Color.green;
    foreach (Ant ant in ants)
    {
        for (int i = 0; i < ant.path.Count - 1; i++)
        {
            Vector3 pos1 = new Vector3(ant.path[i].x, ant.path[i].y, 0); // Starting position of the segment
            Vector3 pos2 = new Vector3(ant.path[i + 1].x, ant.path[i + 1].y, 0); // Ending position of the segment
            Gizmos.DrawLine(pos1, pos2); // Draw a line between the starting and ending positions to represent the path segment
        }
    }
}

// Grid class for representing the grid in the Unity3D scene
public class Grid
{
    public int width, height;
    public Transform parentTransform;

    public Grid(Transform parent)
    {
        parentTransform = parent;
        width = Mathf.RoundToInt(parent.localScale.x);
        height = Mathf.RoundToInt(parent.localScale.y);
    }

    // Method to retrieve the world position of a specific grid cell
    public Vector3 GetWorldPosition(int x, int y)
    {
        float cellSize = 1.0f; // Assuming each grid cell has a size of 1x1 unit
        return parentTransform.TransformPoint(new Vector3(x * cellSize, y * cellSize, 0));
    }
}

// Ant class for representing an individual ant in the Ant Colony Optimization (ACO) algorithm
public class Ant
{
    public Grid grid;
    public List<Vector2Int> path = new List<Vector2Int>(); // List to store the path taken by the ant
    public VisualSaliencyACO aco; // Reference to the ACO algorithm implementation

    public Ant(Grid grid, VisualSaliencyACO aco)
    {
        this.grid = grid;
        this.aco = aco;
    }

    // Reset the ant's path to its starting position
    public void Reset()
    {
        path.Clear();
        // Set the ant's initial position (for example, starting from the bottom-left corner of the grid)
        path.Add(new Vector2Int(0, 0));
    }

    // Method for the ant to explore the grid and find a path
    public void Explore()
    {
        Vector2Int currentPos = path[path.Count - 1]; // Get the ant's current position

        List<Vector2Int> neighbors = GetNeighbors(currentPos); // Retrieve the list of neighboring grid cells
        float maxProb = 0.0f; // Variable to store the maximum transition probability
        Vector2Int nextPos = Vector2Int.zero; // Variable to store the position of the next grid cell to move to

        foreach (Vector2Int neighbor in neighbors)
        {
            float prob = CalculateTransitionProbability(currentPos, neighbor); // Calculate the transition probability to the neighboring cell
            if (prob > maxProb)
            {
                maxProb = prob;
                nextPos = neighbor; // Update the next position to the neighboring cell with the highest transition probability
            }
        }

        path.Add(nextPos); // Add the next position to the ant's path

        // Check if the ant has reached the goal (for example, the top-right corner of the grid)
        if (nextPos == new Vector2Int(grid.width - 1, grid.height - 1))
        {
            return; // Stop exploring if the goal is reached
        }

        // Continue exploring the grid recursively
        Explore();
    }
private List<Vector2Int> GetNeighbors(Vector2Int pos)
{
    List<Vector2Int> neighbors = new List<Vector2Int>();

    // Add valid neighbors (within grid boundaries)
    if (pos.x > 0) neighbors.Add(new Vector2Int(pos.x - 1, pos.y)); // Left
    if (pos.x < grid.width - 1) neighbors.Add(new Vector2Int(pos.x + 1, pos.y)); // Right
    if (pos.y > 0) neighbors.Add(new Vector2Int(pos.x, pos.y - 1)); // Down
    if (pos.y < grid.height - 1) neighbors.Add(new Vector2Int(pos.x, pos.y + 1)); // Up

    // Optionally, you can add diagonal neighbors if needed
          if (pos.x > 0 && pos.y > 0) neighbors.Add(new Vector2Int(pos.x - 1, pos.y - 1)); // Diagonal Left-Down
         if (pos.x < grid.width - 1 && pos.y > 0) neighbors.Add(new Vector2Int(pos.x + 1, pos.y - 1)); // Diagonal Right-Down
         if (pos.x > 0 && pos.y < grid.height - 1) neighbors.Add(new Vector2Int(pos.x - 1, pos.y + 1)); // Diagonal Left-Up
         if (pos.x < grid.width - 1 && pos.y < grid.height - 1) neighbors.Add(new Vector2Int(pos.x + 1, pos.y + 1)); // Diagonal Right-Up

    return neighbors;
  }
}


