using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class BeetleAntennaeSearch : MonoBehaviour
{
    // Beetle parameters
    public int numBeetles = 10; // Number of beetles
    public float initialStepSize = 10.0f; // Initial step size
    public float stepDecay = 0.95f; // Step decay rate
    public float initialAntennaeLength = 5.0f; // Initial antennae length
    public float antennaeLengthDecay = 0.95f; // Antennae length decay rate
    public int maxIterations = 100; // Maximum number of iterations

    // Scene parameters
    public string sceneAssetPath; // Scene asset path
    private GameObject[] obstacles; // Obstacle array

    // Beetle positions and fitnesses
    private Vector3[] beetlePositions; // Beetle positions
    private float[] beetleFitnesses; // Beetle fitnesses

    // Optimal path
    public List<Vector3> optimalPath = new List<Vector3>(); 

    void Start()
    {
        InitializeScene();
        InitializeBeetles();

        RunBeetleAntennaeSearch();
        VisualizeOptimalPath();
    }

    private void InitializeScene()
    {
        // Import large and complex 3D scenes using AssetBundle or Resources.Load
        obstacles = Resources.LoadAll<GameObject>(sceneAssetPath).Cast<GameObject>().ToArray();

        foreach (var obstacle in obstacles)
        {
            GameObject instance = Instantiate(obstacle, Vector3.zero, Quaternion.identity);
        }
    }

    private void InitializeBeetles()
    {
        beetlePositions = new Vector3[numBeetles];
        beetleFitnesses = new float[numBeetles];

        for (int i = 0; i < numBeetles; i++)
        {
            beetlePositions[i] = new Vector3(Random.Range(-50, 50), Random.Range(-50, 50), Random.Range(-50, 50));
            beetleFitnesses[i] = float.PositiveInfinity;
        }
    }

private void RunBeetleAntennaeSearch()
{
    float antennaeLength = initialAntennaeLength;
    float stepSize = initialStepSize;

    for (int iteration = 0; iteration < maxIterations; iteration++)
    {
        for (int i = 0; i < numBeetles; i++)
        {
            Vector3 beetlePosition = beetlePositions[i];
            Vector3 leftAntennaePosition = beetlePosition + antennaeLength * Random.onUnitSphere;
            Vector3 rightAntennaePosition = beetlePosition - antennaeLength * Random.onUnitSphere;

            float leftFitness = CalculateFitness(leftAntennaePosition);
            float rightFitness = CalculateFitness(rightAntennaePosition);

            Vector3 direction = (leftFitness < rightFitness) ? (leftAntennaePosition - beetlePosition).normalized : (rightAntennaePosition - beetlePosition).normalized;
            beetlePositions[i] += stepSize * direction;

            float newFitness = CalculateFitness(beetlePositions[i]);
            if (newFitness < beetleFitnesses[i])
            {
                beetleFitnesses[i] = newFitness;
                // Update the optimal path (here simply record the position of the optimal beetle)
                if (iteration == maxIterations - 1 || newFitness < beetleFitnesses.Min())
                {
                    optimalPath.Clear();
                    optimalPath.Add(beetlePositions[i]); 
                }
            }
        }
        stepSize *= stepDecay;
        antennaeLength *= antennaeLengthDecay;
    }
}

private float CalculateFitness(Vector3 position)
{
    float totalDistance = 0.0f;

    // In practical applications, a more complex fitness function may be required, such as the result of a path planning algorithm like A*
    foreach (var obstacle in obstacles)
    {
        Collider[] colliders = Physics.OverlapSphere(position, initialAntennaeLength);
        if (colliders.Length > 0)
        {
            return float.PositiveInfinity;
        }

        // Here, distances are simply accumulated. In practical applications, more accurate calculations are needed.
        totalDistance += Vector3.Distance(position, obstacle.transform.position);
    }
    return 1.0f / totalDistance;
}

private void VisualizeOptimalPath()
{
    Debug.Log("Optimal Path:");
    foreach (var point in optimalPath)
    {
        Debug.Log(point);

        // GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        // marker.transform.position = point;
        // marker.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
    }
}







































































