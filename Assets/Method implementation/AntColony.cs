using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AntColony : MonoBehaviour
{
    public int gridSize = 10; // Grid size
    public int antCount = 10; // Number of ants
    public float pheromoneDecay = 0.1f; // Pheromone decay rate
    public float initialPheromone = 1.0f; // Initial pheromone amount
    public float evaporationRate = 0.5f; // Pheromone evaporation rate
    public int maxIterations = 100; // Maximum number of iterations

    private float[,] pheromoneGrid; // Pheromone grid
    private int[,] distanceGrid; // Distance grid (for calculating Manhattan distance)
    private List<Vector2Int>[] paths; // Store paths for all ants
    private Vector2Int startPoint; // Start point
    private Vector2Int endPoint; // End point

    void Start()
    {
        pheromoneGrid = new float[gridSize, gridSize];
        distanceGrid = new int[gridSize, gridSize];
        paths = new List<Vector2Int>[antCount];

        startPoint = new Vector2Int(0, 0);
        endPoint = new Vector2Int(gridSize - 1, gridSize - 1);

        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                pheromoneGrid[i, j] = initialPheromone;

                for (int x = 0; x < gridSize; x++)
                {
                    for (int y = 0; y < gridSize; y++)
                    {
                        distanceGrid[i, j] += Mathf.Abs(i - x) + Mathf.Abs(j - y);
                    }
                    distanceGrid[i, j] /= (gridSize * gridSize); // Average distance
                }
            }
        }

    StartCoroutine(AntColonyAlgorithm());
}

IEnumerator AntColonyAlgorithm()
{
    for (int iteration = 0; iteration < maxIterations; iteration++)
    {
        for (int i = 0; i < antCount; i++)
        {
            paths[i] = new List<Vector2Int>();
        }
        for (int i = 0; i < antCount; i++)
        {
            Vector2Int currentPosition = startPoint;
            paths[i].Add(currentPosition);

            while (currentPosition != endPoint)
            {
                Vector2Int nextPosition = GetNextPosition(currentPosition);
                paths[i].Add(nextPosition);
                currentPosition = nextPosition;
            }
        }

        UpdatePheromoneGrid();
        DrawPathsAndPheromones();
        yield return new WaitForEndOfFrame();
    }
    List<Vector2Int> bestPath = FindBestPath();
    Debug.Log("Best Path: " + string.Join(" -> ", bestPath.ConvertAll(p => p.ToString())));
}

Vector2Int GetNextPosition(Vector2Int currentPosition)
{
    List<Vector2Int> neighbors = GetNeighbors(currentPosition);
    float[] probabilities = new float[neighbors.Count];
    float sum = 0.0f;
    for (int i = 0; i < neighbors.Count; i++)
    {
        Vector2Int neighbor = neighbors[i];
        float pheromone = pheromoneGrid[neighbor.x, neighbor.y];
        float heuristic = 1.0f / (distanceGrid[currentPosition.x, currentPosition.y] + distanceGrid[neighbor.x, neighbor.y]);
        probabilities[i] = (pheromone * heuristic) / (pheromone + heuristic);
        sum += probabilities[i];
    }
    for (int i = 0; i < probabilities.Length; i++)
    {
        probabilities[i] /= sum;
    }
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
    return neighbors[UnityEngine.Random.Range(0, neighbors.Count)];
}


  List<Vector2Int> GetNeighbors(Vector2Int position)
{
    List<Vector2Int> neighbors = new List<Vector2Int>();
    if (position.x > 0) neighbors.Add(new Vector2Int(position.x - 1, position.y));
    if (position.x < gridSize - 1) neighbors.Add(new Vector2Int(position.x + 1, position.y));
    if (position.y > 0) neighbors.Add(new Vector2Int(position.x, position.y - 1));
    if (position.y < gridSize - 1) neighbors.Add(new Vector2Int(position.x, position.y + 1));

    return neighbors;
}

void UpdatePheromoneGrid()
{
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
            pheromoneGrid[current.x, current.y] += 1.0f / path.Count; 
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

    return bestPath;
}

void DrawPathsAndPheromones()
{
    // Clear previous drawings
    Gizmos.Clear();

    Gizmos.color = Color.blue;
    for (int i = 0; i < gridSize; i++)
    {
        for (int j = 0; j < gridSize; j++)
        {
            float pheromone = pheromoneGrid[i, j];
            float size = pheromone * 5.0f; // Adjust visualization size
            Gizmos.DrawSphere(new Vector3(i, j, 0), size);
        }
    }

    Gizmos.color = Color.red;
    foreach (var path in paths)
    {
        for (int i = 0; i < path.Count - 1; i++)
        {
            Vector3 startPos = new Vector3(path[i].x, path[i].y, 0);
            Vector3 endPos = new Vector3(path[i + 1].x, path[i + 1].y, 0);
            Gizmos.DrawLine(startPos, endPos); // Draw path segment
        }
    }
}

























