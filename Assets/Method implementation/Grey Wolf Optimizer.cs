using System;
using System.Collections.Generic;
using UnityEngine;

public class GreyWolfOptimizer : MonoBehaviour
{
    // Parameters
    public int populationSize = 30; // Population size
    public int maxIterations = 100; // Maximum number of iterations
    public float lowerBound = -10f; // Lower bound for variable values
    public float upperBound = 10f; // Upper bound for variable values
    public Vector3[] obstacles; // Obstacles defined in the 3D environment

    // Wolf positions
    private Vector3[] wolves; // Positions of grey wolves
    private Vector3 alpha, beta, delta; // Positions of alpha, beta, and delta wolves
    private Vector3[] alphaPos; // Positions of alpha wolves over iterations
    private Vector3[] betaPos; // Positions of beta wolves over iterations
    private Vector3[] deltaPos; // Positions of delta wolves over iterations
    private Vector3[] omegaPos; // Positions of omega wolves (candidates)
    // (Note: The private fields 'populationSize' and 'maxIterations' are redundant as they are already defined as public fields with the same name)
    private float a, C1, C2, C3; // Algorithm coefficients

    // Fitness values
    private float[] fitnessValues; // Fitness values of the wolf positions

    // Initialize the population
    private void InitializePopulation()
    {
        alphaPos = new Vector3[populationSize]; // Initialize alpha positions array
        betaPos = new Vector3[populationSize]; // Initialize beta positions array
        deltaPos = new Vector3[populationSize]; // Initialize delta positions array
        omegaPos = new Vector3[populationSize]; // Initialize omega positions array
        fitnessValues = new float[populationSize]; // Initialize fitness values array

        for (int i = 0; i < populationSize; i++)
        {
            omegaPos[i] = new Vector3(
                UnityEngine.Random.Range(lowerBound, upperBound), // Randomly initialize omega position within bounds
                UnityEngine.Random.Range(lowerBound, upperBound),
                UnityEngine.Random.Range(lowerBound, upperBound)
            );
            fitnessValues[i] = CalculateFitness(omegaPos[i]); // Calculate fitness value for the omega position
        }
    }



     UpdateLeaderPositions();
}

public float FitnessFunction(Vector3 position)
{
    // Assuming we want to find the point closest to the target point (5, 5, 5)
    Vector3 target = new Vector3(5, 5, 5);
    float distance = Vector3.Distance(position, target);
    
    // Return the reciprocal of the distance as the fitness value (the closer the distance, the higher the fitness value)
    return 1.0f / (distance + 1e-6f); // Add a small number to prevent division by zero errors
}

// Calculate the fitness of a wolf
private float CalculateFitness(Vector3 position)
{
    // Define your fitness function here
    // For example, it could be the inverse of the distance to a goal, or it could include penalties for obstacles, etc.
    float fitness = 0f;
    
    // Placeholder fitness function: minimize distance to origin
    fitness = Vector3.Distance(position, Vector3.zero);

    // Add penalty for obstacles
    foreach (var obstacle in obstacles)
    {
        float distanceToObstacle = Vector3.Distance(position, obstacle);
        if (distanceToObstacle < 1f) // Example threshold
        {
            fitness += 100f; // A large penalty is applied for hitting an obstacle
        }
    }

    return fitness;
}

// Update the positions of alpha, beta, and delta wolves
private void UpdateLeaderPositions()
{
    Array.Sort(fitnessValues, omegaPos); // Sort by fitness (ascending)

    // Assign the best three positions to alpha, beta, and delta
    alphaPos[0] = omegaPos[0];
    betaPos[0] = omegaPos[1];
    deltaPos[0] = omegaPos[2];

    // For simplicity, we're only using one alpha, beta, and delta here
    // In a more complex implementation, you might have multiple leaders
}

// Update the position of a wolf based on GWO rules
private Vector3 UpdateWolfPosition(Vector3 currentPos, Vector3 alphaPos, Vector3 betaPos, Vector3 deltaPos, float a, float[] A, float[] C)
{
    Vector3 D_alpha = Vector3.Scale(new Vector3(Mathf.Abs(C[0] * alphaPos.x - currentPos.x), Mathf.Abs(C[1] * alphaPos.y - currentPos.y), Mathf.Abs(C[2] * alphaPos.z - currentPos.z)), new Vector3(1, 1, 1)).normalized * (C[0] * alphaPos - currentPos);
    Vector3 X1 = alphaPos - A[0] * D_alpha;

    Vector3 D_beta = Vector3.Scale(new Vector3(Mathf.Abs(C[0] * betaPos.x - currentPos.x), Mathf.Abs(C[1] * betaPos.y - currentPos.y), Mathf.Abs(C[2] * betaPos.z - currentPos.z)), new Vector3(1, 1, 1)).normalized * (C[0] * betaPos - currentPos);
    Vector3 X2 = betaPos - A[1] * D_beta;

    Vector3 D_delta = Vector3.Scale(new Vector3(Mathf.Abs(C[0] * deltaPos.x - currentPos.x), Mathf.Abs(C[1] * deltaPos.y - currentPos.y), Mathf.Abs(C[2] * deltaPos.z - currentPos.z)), new Vector3(1, 1, 1)).normalized * (C[0] * deltaPos - currentPos);
    Vector3 X3 = deltaPos - A[2] * D_delta;

    return (X1 + X2 + X3) / 3f;
}


  private Func<Vector3, float> fitnessFunction;

public GreyWolfOptimizer(int populationSize, int maxIterations, Func<Vector3, float> fitnessFunction)
{
    this.populationSize = populationSize;
    this.maxIterations = maxIterations;
    this.fitnessFunction = fitnessFunction;

    // Initialize wolf positions
    wolves = new Vector3[populationSize];
    for (int i = 0; i < populationSize; i++)
    {
        wolves[i] = new Vector3(UnityEngine.Random.Range(-10, 10), UnityEngine.Random.Range(-10, 10), UnityEngine.Random.Range(-10, 10));
    }

    // Initialize algorithm coefficients
    a = 2; // Initial value
}

public Vector3 Optimize()
{
    for (int t = 0; t < maxIterations; t++)
    {
        // Update alpha, beta, delta wolf positions
        UpdateLeaderWolves();

        // Update wolf positions
        for (int i = 0; i < populationSize; i++)
        {
            UpdateWolfPosition(i);
        }

        // Decrease the value of a
        a = 2 - (t * (2 / maxIterations));
    }

    // Return the best solution (alpha wolf position)
    return alpha;
}

private void UpdateLeaderWolves()
{
    // Create an array of tuples to store wolf positions and fitness values
    var wolvesWithFitness = new Tuple<Vector3, float>[populationSize];
    for (int i = 0; i < populationSize; i++)
    {
        float fitness = fitnessFunction(wolves[i]);
        wolvesWithFitness[i] = new Tuple<Vector3, float>(wolves[i], fitness);
    }

    // Sort wolves by fitness in descending order (higher fitness is better)
    var sortedWolves = wolvesWithFitness.OrderByDescending(w => w.Item2).ToList();

    // Update alpha, beta, delta wolf positions
    alpha = sortedWolves[0].Item1;
    beta = sortedWolves[1].Item1;
    delta = sortedWolves[2].Item1;
}

private void UpdateWolfPosition(int index)
{
    // Update the position of the wolf based on alpha, beta, delta wolf positions
    // Use the formulas D_alpha, D_beta, D_delta and A, C vectors to update the position
    // Specific implementation details are omitted here; you can refer to GWO algorithm literature for these formulas.

    // Example update (needs to be replaced with actual GWO position update formulas):
    wolves[index] += new Vector3(UnityEngine.Random.Range(-1, 1), UnityEngine.Random.Range(-1, 1), UnityEngine.Random.Range(-1, 1)) * 0.1f;
}

// Run the Grey Wolf Optimizer algorithm
private void RunGWO()
{
    InitializePopulation();

    for (int iteration = 0; iteration < maxIterations; iteration++)
    {
        float[] A = new float[3];
        float[] C = new float[3];
        float a = 2f - (float)iteration / maxIterations * 2f; // Linearly decrease from 2 to 0

        for (int i = 0; i < 3; i++)
        {
            A[i] = 2f * a * UnityEngine.Random.value - a;
            C[i] = 2f * UnityEngine.Random.value;
        }

        for (int i = 0; i < populationSize; i++)
        {
            omegaPos[i] = UpdateWolfPosition(omegaPos[i], alphaPos[0], betaPos[0], deltaPos[0], a, A, C);
            fitnessValues[i] = CalculateFitness(omegaPos[i]);
        }

        UpdateLeaderPositions();

        // Optionally, print the best fitness value for each iteration
        Debug.Log("Iteration " + iteration + ": Best Fitness = " + fitnessValues[0]);
    }

    // Output the best solution found
    Debug.Log("Best Position: " + alphaPos[0]);
    Debug.Log("Best Fitness: " + fitnessValues[0]);
}

// Start is called before the first frame update (this is typically the entry point for Unity MonoBehaviours)

  void Start()
{
    // Define obstacles in the 3D environment
    obstacles = new Vector3[]
    {
        new Vector3(2, 2, 2),
        new Vector3(-2, -2, -2),
        // Add more obstacles as needed
    };

    // Execute the Grey Wolf Optimizer algorithm
    RunGWO();
}

// Update is called once per frame
void Update()
{
    // Place your update logic here
}
