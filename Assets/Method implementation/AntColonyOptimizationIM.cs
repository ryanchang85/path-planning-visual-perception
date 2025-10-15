using UnityEngine;
using System.Collections.Generic;

public class AntColonyOptimizationIM : MonoBehaviour
{
    // Ant colony parameters
    public int numAnts = 50; // Number of ants
    public int maxIterations = 100; // Maximum number of iterations
    public float alpha = 2.0f; // Importance factor of pheromone
    public float beta = 3.0f; // Importance factor of heuristic information
    public float gamma = 2.0f; // Factor for visual saliency energy value
    public float rho = 0.25f; // Pheromone evaporation factor
    public float tau0 = 0.05f; // Initial pheromone amount

 
    public int gridSize = 100; // Grid size
    public Vector2 gridBounds = new Vector2(-50, 50); // Grid boundaries
 
    private float[,] pheromoneMatrix;

 
    private List<Vector2>[] antPositions;
    private List<int>[] antDirections;
 
    private List<Vector2> bestPath = new List<Vector2>();
 
    public Camera mainCamera;
    private float Ev;
 
    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
 
        pheromoneMatrix = new float[gridSize, gridSize];
        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                pheromoneMatrix[i, j] = tau0;
            }
        }
    }
 
antPositions = new List<Vector2>[numAnts];
antDirections = new List<int>[numAnts];
for (int k = 0; k < numAnts; k++)
{
    antPositions[k] = new List<Vector2>();
    antDirections[k] = new List<int>();
 
    Vector2 startPos = new Vector2(gridSize / 2, gridSize / 2);
    antPositions[k].Add(startPos);
}

// Calculate the visual saliency energy value Ev (assuming it has been calculated in some other way here
 
Ev = CalculateVisualSalienceEnergy();  
RunAntColonyOptimization();
}
 
private void RunAntColonyOptimization()
{
    for (int iteration = 0; iteration < maxIterations; iteration++)
    {
        // Clear ant paths
        for (int k = 0; k < numAnts; k++)
        {
            antPositions[k].Clear();
            antDirections[k].Clear();
            Vector2 startPos = new Vector2(Random.Range(0, gridSize), Random.Range(0, gridSize));
            antPositions[k].Add(startPos);
        }
 
        for (int k = 0; k < numAnts; k++)
        {
            SearchPath(k);
        }
 
        UpdatePheromones();
 
        UpdateBestPath();
    }
 
    Debug.Log("Best Path: " + string.Join(" -> ", bestPath));
}

 
private void SearchPath(int antIndex)
{
    List<Vector2> currentPath = antPositions[antIndex];
    List<int> currentDirections = antDirections[antIndex];

    Vector2 currentPos = currentPath[currentPath.Count - 1];
    bool hasReachedGoal = false; 

    while (!hasReachedGoal)
    {
        float[] transitionProbabilities = CalculateTransitionProbabilities(currentPos);
 
        int nextIndex = SelectNextPosition(transitionProbabilities);
        Vector2 nextPos = GetGridPosition(nextIndex);
 
        currentPath.Add(nextPos);
        currentDirections.Add(nextIndex);
 
        // if (IsGoalReached(nextPos))
        // {
        //     hasReachedGoal = true;
        // }
 
        if (currentPath.Count > 100)
            break;
    }
}
 
private float[] CalculateTransitionProbabilities(Vector2 currentPos)
{
    int currentIndex = GetGridIndex(currentPos);
    float[] probabilities = new float[8];  

    for (int i = 0; i < 8; i++)
    {
        int nextIndex = GetNeighborIndex(currentIndex, i);
        Vector2 nextPos = GetGridPosition(nextIndex);
 
        // if (!IsWithinBounds(nextPos))
        // {
        //     probabilities[i] = 0.0f;
        //     continue;
        // }
 
        float heuristic = 1.0f / (Vector2.Distance(nextPos, GetGoalPosition()) + 1e-6f);
        probabilities[i] = (Math.Pow(pheromoneMatrix[nextIndex.x, nextIndex.y], alpha) *
                            Math.Pow(heuristic, beta) *
                            Math.Pow(Ev, gamma));

        // Normalize probabilities (specific implementation omitted here, directly returning the unnormalized values )
 
    }

    return new float[8] { 0.125f, 0.125f, 0.125f, 0.125f, 0.125f, 0.125f, 0.125f, 0.125f };
}

// Select the next position based on transition probabilities
private int SelectNextPosition(float[] transitionProbabilities)
{
    float totalProbability = 0.0f;
    foreach (float p in transitionProbabilities)
    {
        totalProbability += p;
    }

 float randomValue = Random.value * totalProbability;
float cumulativeProbability = 0.0f;

for (int i = 0; i < transitionProbabilities.Length; i++)
{
    cumulativeProbability += transitionProbabilities[i];
    if (cumulativeProbability >= randomValue)
    {
        return i;
    }
}

return 0;
}
 
public void UpdatePheromones()
{
    float rho = 0.25f; // Pheromone evaporation factor
    float tau0 = 0.05f; // Initial pheromone amount

    // Traverse each cell in the grid
    for (int i = 0; i < gridSize; i++)
    {
        for (int j = 0; j < gridSize; j++)
        {
            pheromoneMatrix[i, j] *= (1 - rho);
 
            if (visitedGrid[i, j])
            {
                pheromoneMatrix[i, j] += tau0;
            }
        }
    }
 
ResetVisitedGrid();
}
 
public Mesh LoadLarge3DScene(string filePath)
{
    List<Vector3> vertices = new List<Vector3>();
    List<Vector2> uvs = new List<Vector2>();
    List<Vector3> normals = new List<Vector3>();
    List<int> triangles = new List<int>();
 
    using (StreamReader sr = new StreamReader(filePath))
    {
        string line;
        while ((line = sr.ReadLine()) != null)
        {
            if (line.StartsWith("v "))
            {
                string[] parts = line.Split(' ');
                float x = float.Parse(parts[1]);
                float y = float.Parse(parts[2]);
                float z = float.Parse(parts[3]);
                vertices.Add(new Vector3(x, y, z));
            }
            else if (line.StartsWith("vt "))
            {
                 string[] parts = line.Split(' ');
                float u = float.Parse(parts[1]);
                float v = float.Parse(parts[2]);
                uvs.Add(new Vector2(u, v));
            }
            else if (line.StartsWith("vn "))
            {
                string[] parts = line.Split(' ');
                float nx = float.Parse(parts[1]);
                float ny = float.Parse(parts[2]);
                float nz = float.Parse(parts[3]);
                normals.Add(new Vector3(nx, ny, nz));
            }

          else if (line.StartsWith("f "))
{
    string[] parts = line.Split(' ');
    for (int i = 1; i < parts.Length; i++)
    {
        string[] indices = parts[i].Split('/');
        int vertexIndex = int.Parse(indices[0]) - 1;
        int uvIndex = indices.Length > 1 ? int.Parse(indices[1]) - 1 : 0; // Default to 0 if no UV index is provided
        int normalIndex = indices.Length > 2 ? int.Parse(indices[2]) - 1 : 0; // Default to 0 if no normal index is provided

 
        /*
        if (triangles.Count < 3)
        {
            triangles.Add(vertexIndex);
        }
        else
        {
            triangles.Clear();
            triangles.Add(vertexIndex - 2);  
            triangles.Add(vertexIndex - 1);  
            triangles.Add(vertexIndex);   
        }
        */
 
        if (triangles.Count % 3 == 0)
        {
            // If the number of indices in triangles is a multiple of 3, we have completed constructing a triangle
            // The next index will start a new triangle
        }
        else
        {
            // If the number of indices in triangles is not a multiple of 3, we are constructing a triangle
            // We add the current vertex index to triangles
            triangles.Add(vertexIndex);

            // Check if we have completed constructing the triangle (i.e., triangles contains 3 indices)
            if (triangles.Count == 3)
            {
                // process the completed triangle here (e.g., add it to a Mesh)
                //  remove the following reset operation line
                // triangles.Clear(); // This line is incorrect and should not appear in practical applications

                // Instead of resetting the triangles list, you should add the constructed triangle to the Mesh directly in practical applications
            }
        }

    }

// In practical applications, you should directly process the completed triangle instead of resetting the triangles list
}

List<int> faceIndices = new List<int>();
if (i == 1 || i == 2 || i == 3) // Since we know that each face has three lines of indices (corresponding to three vertices), we only process these three lines
{
    faceIndices.Add(vertexIndex); // Add the current vertex index to the temporary list

    if (faceIndices.Count == 3)
    {
        triangles.AddRange(faceIndices);

        faceIndices.Clear();
    }
}






