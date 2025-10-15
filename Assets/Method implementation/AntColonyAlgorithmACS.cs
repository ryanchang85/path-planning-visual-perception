using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class AntColonyAlgorithmACS
{
    private int width, height, depth;
    private float[,][,] pheromoneMatrix;
    private float[,],[,] heightData;
    private Vector3Int startPoint, endPoint;

    private List<Ant> ants;

    public AntColonyAlgorithm(int width, int height, int depth, float[,],[,] heightData, Vector3Int startPoint, Vector3Int endPoint)
    {
        this.width = width;
        this.height = height;
        this.depth = depth;
        this.heightData = heightData;
        this.startPoint = startPoint;
        this.endPoint = endPoint;

        pheromoneMatrix = new float[width, height, depth];
        InitializePheromoneMatrix();

        ants = new List<Ant>();
        InitializeAnts();
    }

    // Initialize pheromone matrix
    private void InitializePheromoneMatrix()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < depth; z++)
                {
                    pheromoneMatrix[x, y, z] = 1.0f;
                }
            }
        }
    }

    // Initialize ants
    private void InitializeAnts()
    {
        for (int i = 0; i < 10; i++)
        {
            ants.Add(new Ant(this));
        }
    }

    public void UpdatePheromone()
    {
        // Update pheromone matrix based on ant paths
        foreach (var ant in ants)
        {
            var path = ant.GetPath();
            foreach (var point in path)
            {
                pheromoneMatrix[point.x, point.y, point.z] += 1.0f / path.Count;
            }
        }

        // Pheromone evaporation
        float evaporationRate = 0.5f;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < depth; z++)
                {
                    pheromoneMatrix[x, y, z] *= (1 - evaporationRate);
                }
            }
        }
    }


public float CalculatePotentialField(int x, int y, int z)
{
    return 1.0f / (heightData[x, y, z] + 1.0f);
}

// Other methods...
}

public class Ant
{
    private AntColonyAlgorithm algorithm;
    private List<Vector3Int> path;

    public Ant(AntColonyAlgorithm algorithm)
    {
        this.algorithm = algorithm;
        path = new List<Vector3Int>();
    }

    // Simulate ant behavior (find a path)
    public void FindPath()
    {
        path.Clear();
        path.Add(algorithm.startPoint);

        Vector3Int currentPoint = algorithm.startPoint;
        while (currentPoint != algorithm.endPoint)
        {
            currentPoint = SelectNextPoint(currentPoint);
            path.Add(currentPoint);
        }
    }

    private Vector3Int SelectNextPoint(Vector3Int currentPoint)
    {

        List<Vector3Int> neighbors = GetNeighbors(currentPoint);
        int index = Random.Range(0, neighbors.Count);
        return neighbors[index];
    }

    private List<Vector3Int> GetNeighbors(Vector3Int point)
    {
        List<Vector3Int> neighbors = new List<Vector3Int>();
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dz = -1; dz <= 1; dz++)
                {
                    if (dx != 0 || dy != 0 || dz != 0) 
                    {
                        int newX = point.x + dx;
                        int newY = point.y + dy;
                        int newZ = point.z + dz;

                        if (IsValidPoint(newX, newY, newZ))
                        {
                            neighbors.Add(new Vector3Int(newX, newY, newZ));
                        }
                    }
                }
            }
        }
        return neighbors;
    }


    private bool IsValidPoint(int x, int y, int z)
    {
        return x >= 0 && x < algorithm.width &&
               y >= 0 && y < algorithm.height &&
               z >= 0 && z < algorithm.depth &&
               // Add other conditions as needed, such as height restrictions
               true;
    }

    public List<Vector3Int> GetPath()
    {
        return path;
    }

using System;
using System.Collections.Generic;
using UnityEngine;

public struct Point3D
{
    public int X, Y, Z;

    public Point3D(int x, int y, int z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public override bool Equals(object obj)
    {
        if (obj is Point3D point)
        {
            return X == point.X && Y == point.Y && Z == point.Z;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return X.GetHashCode() ^ Y.GetHashCode() << 2 ^ Z.GetHashCode() >> 2;
    }
}

// Represents an ant
public class Ant
{
    private Grid grid;  
    private Dictionary<Point3D, float> pheromoneMatrix;  
    private Point3D currentPoint;  
    private HashSet<Point3D> visitedPoints; 
    private Point3D goalPoint;  
    private float alpha, beta;  
    private Dictionary<string, float> heuristicWeights;  

    // Constructor
    public Ant(Grid grid, Dictionary<Point3D, float> pheromoneMatrix, Point3D startPoint, Point3D goalPoint, float alpha, float beta, Dictionary<string, float> heuristicWeights)
    {
        this.grid = grid;
        this.pheromoneMatrix = pheromoneMatrix;
        this.currentPoint = startPoint;
        this.visitedPoints = new HashSet<Point3D>();
        this.goalPoint = goalPoint;
        this.alpha = alpha;
        this.beta = beta;
        this.heuristicWeights = heuristicWeights;
    }

    public Point3D SelectNextPoint()
    {
        List<Point3D> nextPlanePoints = GetNextPlanePoints();
        Dictionary<Point3D, float> heuristicValues = CalculateHeuristicValues(nextPlanePoints);

        float totalPheromone = 0;
        foreach (var point in heuristicValues.Keys)
        {
            totalPheromone += pheromoneMatrix[point];
        }

        List<(Point3D point, float probability)> probabilities = new List<(Point3D, float)>();
        foreach (var kvp in heuristicValues)
        {
            Point3D point = kvp.Key;
            float heuristicValue = kvp.Value;
            float pheromoneValue = pheromoneMatrix[point];
            float probability = (pheromoneValue &zwnj;** alpha) * (heuristicValue **&zwnj; beta) / totalPheromone;
            probabilities.Add((point, probability));
        }

        float sumProbabilities = probabilities.Sum(p => p.probability);
        for (int i = 0; i < probabilities.Count; i++)
        {
            probabilities[i] = (probabilities[i].point, probabilities[i].probability / sumProbabilities);
        }

        // Roulette wheel selection
        float randomValue = UnityEngine.Random.value;
        float cumulativeProbability = 0;
        foreach (var (point, probability) in probabilities)
        {
            cumulativeProbability += probability;
            if (cumulativeProbability >= randomValue)
            {
                visitedPoints.Add(point);
                return point;
            }
        }

        return currentPoint;
    }


private List<Point3D> GetNextPlanePoints()
{
    List<Point3D> nextPlanePoints = new List<Point3D>();
    int deltaY = 2, deltaZ = 2; // Movement range limit

    for (int y = currentPoint.Y - deltaY; y <= currentPoint.Y + deltaY; y++)
    {
        for (int z = currentPoint.Z - deltaZ; z <= currentPoint.Z + deltaZ; z++)
        {
            Point3D nextPoint = new Point3D(currentPoint.X, y, z);
            if (!visitedPoints.Contains(nextPoint) && grid.IsAdjacent(currentPoint, nextPoint))
            {
                nextPlanePoints.Add(nextPoint);
            }
        }
    }

    return nextPlanePoints;
}

private Dictionary<Point3D, float> CalculateHeuristicValues(List<Point3D> nextPlanePoints)
{
    Dictionary<Point3D, float> heuristicValues = new Dictionary<Point3D, float>();

    foreach (var nextPoint in nextPlanePoints)
    {
        float distance = Grid.CalculateDistance(currentPoint, nextPoint);  
        float safety = IsSafe(nextPoint) ? 1 : 0; // Check safety
        float toGoalDistance = Vector3.Distance(new Vector3(nextPoint.X, nextPoint.Y, nextPoint.Z), new Vector3(goalPoint.X, goalPoint.Y, goalPoint.Z));  

        float heuristicValue = Mathf.Pow(distance, heuristicWeights["distance"]) *
                               Mathf.Pow(safety, heuristicWeights["safety"]) *
                               Mathf.Pow(1 / toGoalDistance, heuristicWeights["to_goal"]);

        heuristicValues[nextPoint] = heuristicValue;
    }

    return heuristicValues;
}

private bool IsSafe(Point3D point)
{
    // Here should implement specific safety check logic, such as checking for obstacles, etc.
    return true;
}
}

// Grid class 


public class Grid
{
    private Dictionary<string, GameObject> models = new Dictionary<string, GameObject>();

    public GameObject ImportModel(string filePath, string modelName)
    {
        // Supported file formats
        string[] supportedFormats = { ".fbx", ".dae", ".dxf", ".obj" };

        string extension = Path.GetExtension(filePath).ToLower();
        if (!Array.Exists(supportedFormats, element => element == extension))
        {
            Debug.LogError("Unsupported file format: " + extension);
            return null;
        }

        AssetBundle assetBundle = AssetBundle.LoadFromFile(filePath);
        if (assetBundle == null)
        {
            Debug.LogError("Failed to load asset bundle from: " + filePath);
            return null;
        }

        GameObject prefab = assetBundle.LoadAsset<GameObject>(Path.GetFileNameWithoutExtension(filePath));
        if (prefab == null)
        {
            Debug.LogError("Failed to load model prefab from asset bundle: " + filePath);
            assetBundle.Unload(false);
            return null;
        }

        GameObject modelInstance = Instantiate(prefab, Vector3.zero, Quaternion.identity);
        modelInstance.name = modelName;

        // Add model to dictionary
        models[modelName] = modelInstance;

        return modelInstance;
    }

    public GameObject GetModel(string modelName)
    {
        if (models.ContainsKey(modelName))
        {
            return models[modelName];
        }
        else
        {
            Debug.LogError("Model not found: " + modelName);
            return null;
        }
    }


    public void UnloadModel(string modelName)
    {
        if (models.ContainsKey(modelName))
        {
            Destroy(models[modelName]);
            models.Remove(modelName);
        }
        else
        {
            Debug.LogError("Model not found to unload: " + modelName);
        }
    }


    public Mesh GetModelMesh(string modelName)
    {
        GameObject model = GetModel(modelName);
        if (model != null && model.GetComponent<MeshFilter>() != null)
        {
            return model.GetComponent<MeshFilter>().mesh;
        }
        else
        {
            Debug.LogError("Failed to get mesh for model: " + modelName);
            return null;
        }
    }


    public void TranslateModel(string modelName, Vector3 translation)
    {
        GameObject model = GetModel(modelName);
        if (model != null)
        {
            model.transform.position += translation;
        }
        else
        {
            Debug.LogError("Model not found to translate: " + modelName);
        }
    }

    public void RotateModel(string modelName, Quaternion rotation)
    {
        GameObject model = GetModel(modelName);
        if (model != null)
        {
            model.transform.rotation = rotation;
        }
        else
        {
            Debug.LogError("Model not found to rotate: " + modelName);
        }
    }

    public void ScaleModel(string modelName, Vector3 scale)
    {
        GameObject model = GetModel(modelName);
        if (model != null)
        {
            model.transform.localScale = scale;
        }
        else
        {
            Debug.LogError("Model not found to scale: " + modelName);
        }
    }

    public void ClearAllModels()
    {
        foreach (var model in models.Values)
        {
            Destroy(model);
        }
        models.Clear();
    }
}



































































