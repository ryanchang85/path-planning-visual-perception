using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Define the Ant class
public class Ant
{
    public int nCity; // Number of cities
    public float[,] graph; // City distance matrix
    public float[,] pheromone; // Pheromone matrix
    public float alpha; // Pheromone heuristic factor
    public float beta; // Expectation heuristic factor
    public float rho; // Pheromone evaporation coefficient
    public float Q; // Pheromone intensity constant
    public bool[] cityEnabled; // Marks for cities not yet reached
    public int nowCity; // Current city
    public int nMove; // Number of moves
    public float dTotal; // Total distance traveled
    public List<int> path; // Save the current path of cities visited

    // Constructor
    public Ant(int nCity, float[,] graph, float[,] pheromone, float alpha, float beta, float rho, float Q)
    {
        this.nCity = nCity;
        this.graph = graph;
        this.pheromone = pheromone;
        this.alpha = alpha;
        this.beta = beta;
        this.rho = rho;
        this.Q = Q;
        this.cityEnabled = new bool[nCity];
        for (int i = 0; i < nCity; i++)
        {
            this.cityEnabled[i] = true;
        }
        this.nMove = 0;
        this.dTotal = 0.0f;
        this.path = new List<int>();
    }

private int RandCity()
{
    return UnityEngine.Random.Range(0, nCity);
}

public void InitData()
{
    nowCity = RandCity();  
    path.Clear();
    path.Add(nowCity);
    cityEnabled[nowCity] = false;  
}

 
private float GetOneProb(int i)
{
    float dis = graph[nowCity, i];
    float phe = Mathf.Pow(pheromone[nowCity, i], alpha);
    float eta = Mathf.Pow(1.0f / dis, beta);
    if (!cityEnabled[i])
    {
        return 0.0f;
    }
    else
    {
        return phe * eta;
    }
}

 
private float GetProbsSum()
{
    float sum = 0.0f;
    for (int i = 0; i < nCity; i++)
    {
        sum += GetOneProb(i);
    }
    return sum;
}

 
private int ChoiceNext()
{
    float[] probs = new float[nCity];
    for (int i = 0; i < nCity; i++)
    {
        probs[i] = GetOneProb(i) / GetProbsSum();
    }

    float randValue = UnityEngine.Random.value;
    float cumulativeProb = 0.0f;
    for (int i = 0; i < nCity; i++)
    {
        cumulativeProb += probs[i];
        if (randValue < cumulativeProb)
        {
            return i;
        }
    }
}

 
int[] availableCities = new int[nCity];
int availableCount = 0;
for (int i = 0; i < nCity; i++)
{
    if (cityEnabled[i])
    {
        availableCities[availableCount++] = i;
    }
}
return availableCities[UnityEngine.Random.Range(0, availableCount)];
}
 
public void MoveTo(int city)
{
    path.Add(city);
    cityEnabled[city] = false;
    dTotal += graph[nowCity, city];
    nowCity = city;
    nMove++;
}
 
public List<int> Run()
{
    InitData();
    while (nMove < nCity)
    {
        int nextCity = ChoiceNext();
        MoveTo(nextCity);
    }
 
    dTotal += graph[path[0], path[path.Count - 1]];

    // Convert the path to a closed loop (optional, depending on problem requirements)
    // path.Add(path[0]);

    return path;
}
}

 
public class AntColonyOptimization Ex: MonoBehaviour
{
    public int nCity; // Number of cities
    public float[,] graph; // City distance matrix
    public float[,] pheromone; // Pheromone matrix
    public int epochs; // Number of iterations
    public int ants; // Number of ants
    public float alpha; // Pheromone heuristic factor
    public float beta; // Expectation heuristic factor
    public float rho; // Pheromone evaporation coefficient
    public float Q; // Pheromone intensity constant
    public List<List<int>> allPaths; // All ant paths
    public List<float> allDistances; // All ant path distances
    public List<int> bestPath; // Optimal path
    public float bestDistance; // Optimal path distance
 
    private void Initialize()
    {
        allPaths = new List<List<int>>();
        allDistances = new List<float>();
        bestPath = new List<int>();
        bestDistance = float.PositiveInfinity;

        pheromone = new float[nCity, nCity];
        for (int i = 0; i < nCity; i++)
        {
            for (int j = 0; j < nCity; j++)
            {
                pheromone[i, j] = 1.0f;
            }
        }
    }
 
    private void UpdatePheromoneMatrix()
    {
        for (int i = 0; i < nCity; i++)
        {
            for (int j = 0; j < nCity; j++)
            {
                pheromone[i, j] *= (1 - rho);  
            }
        }

        foreach (var path in allPaths)
        {
            float distance = CalculateDistance(path);
            for (int i = 0; i < path.Count - 1; i++)
            {
                pheromone[path[i], path[i + 1]] += Q / distance;
            }
            pheromone[path[path.Count - 1], path[0]] += Q / distance;  
        }
    }
 
    private float CalculateDistance(List<int> path)
    {
        float distance = 0.0f;
        for (int i = 0; i < path.Count - 1; i++)
        {
            distance += graph[path[i], path[i + 1]];
        }
        distance += graph[path[path.Count - 1], path[0]];  
        return distance;
    }

 
public void RunAlgorithm()
{
    Initialize();

    for (int epoch = 0; epoch < epochs; epoch++)
    {
        allPaths.Clear();
        allDistances.Clear();

        // Perform path search for each ant
        for (int i = 0; i < ants; i++)
        {
            Ant ant = new Ant(nCity, graph, pheromone, alpha, beta, rho, Q);
            List<int> path = ant.Run();
            float distance = CalculateDistance(path);
            allPaths.Add(path);
            allDistances.Add(distance);
 
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestPath = new List<int>(path); // Copy path to best path
            }
        }

        // Update pheromone matrix
        UpdatePheromoneMatrix();

        // Debug output (optional)
        Debug.Log("Epoch " + epoch + ": Best Distance = " + bestDistance);
    }
 
    private void VisualizeBestPath()
    {
        // Assume you have a method to draw a line segment in Unity
        // DrawLine(Vector3 start, Vector3 end, Color color);

        // Convert the best path to coordinates in Unity (assuming city coordinates are already given)
        // Vector3[] cityPositions = { ... }; // Array of city coordinates

        // Draw path segments
        for (int i = 0; i < bestPath.Count - 1; i++)
        {
            Vector3 startPos = cityPositions[bestPath[i]];
            Vector3 endPos = cityPositions[bestPath[i + 1]];
            // DrawLine(startPos, endPos, Color.red); // Draw a red line segment
        }

        // Draw a line segment back to the starting point (if the path is a closed loop)
        // Vector3 startPos = cityPositions[bestPath[bestPath.Count - 1]];
        // Vector3 endPos = cityPositions[bestPath[0]];
        // DrawLine(startPos, endPos, Color.red); // Draw a red line segment back to the starting point
    }
 
    void Update()
    {
 
        // RunAlgorithm();
 
        // if (/* algorithm end condition */)
        // {
        //     VisualizeBestPath();
        // }
    }


   // Unity's Start method, used for initialization (optional, for setting initial parameters and starting the algorithm)
void Start()
{
 
    nCity = 10; // Number of cities
    epochs = 100; // Number of iterations
    ants = 50; // Number of ants
    alpha = 1.0f; // Pheromone heuristic factor
    beta = 5.0f; // Expectation heuristic factor
    rho = 0.5f; // Pheromone evaporation coefficient
    Q = 100.0f; // Pheromone intensity constant

    // Initialize city coordinates and distance matrix (this is just an example, specific initialization code is needed according to your requirements)
    // float[,] graph = { ... }; // City distance matrix
    // Please note that you need to provide actual city coordinates and distance matrix initialization code here

    // Start the algorithm
    RunAlgorithm();

    // Visualize the best path if needed
    // VisualizeBestPath();
}

 































































































































