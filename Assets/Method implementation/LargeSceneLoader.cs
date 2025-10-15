using UnityEngine;
using System.Collections.Generic;

public class LargeSceneLoader : MonoBehaviour
{
    // Size of each chunk in the scene
    public float chunkSize = 50f;

    // Object pool for storing and reusing game objects
    private Dictionary<string, Queue<GameObject>> objectPool = new Dictionary<string, Queue<GameObject>>();

    // Load a chunk of the scene
    public void LoadChunk(Vector3 chunkPosition)
    {
        // Load the corresponding resource based on the chunk's position
        // Assuming resources are named in the format "Chunk_x_y_z", where x, y, and z are the chunk's coordinates
        string resourceName = $"Chunk_{chunkPosition.x}_{chunkPosition.y}_{chunkPosition.z}";

        // Check if there is an available chunk in the object pool
        if (objectPool.ContainsKey(resourceName) && objectPool[resourceName].Count > 0)
        {
            // Retrieve the chunk from the object pool and activate it
            GameObject chunk = objectPool[resourceName].Dequeue();
            chunk.SetActive(true);
            chunk.transform.position = chunkPosition;
        }
        else
        {
            // No available chunk in the object pool, load a new resource
            GameObject chunk = Resources.Load<GameObject>(resourceName);
            if (chunk != null)
            {
                // Instantiate the chunk and set its position
                chunk = Instantiate(chunk, chunkPosition, Quaternion.identity);

                // If there is no queue for this resource in the object pool, create one
                if (!objectPool.ContainsKey(resourceName))
                {
                    objectPool[resourceName] = new Queue<GameObject>();
                }

                // Store extra chunks in the object pool (assuming we only need one active chunk, the rest are stored)
                // Adjust the size and strategy of the object pool based on actual needs
                if (objectPool[resourceName].Count < 1) // You can set the size of the object pool based on your needs here
                {
                    GameObject pooledChunk = Instantiate(chunk, Vector3.negativeInfinity, Quaternion.identity);
                    pooledChunk.SetActive(false);
                    objectPool[resourceName].Enqueue(pooledChunk);
                }
                else
                {
                    // If the object pool is full, destroy extra chunks (not destroying for demonstration purposes)
                    // Destroy(chunk);
                }
            }
            else
            {
                Debug.LogError($"Resource {resourceName} not found!");
            }
        }
    }
}


   // Unload chunk
public void UnloadChunk(Vector3 chunkPosition)
{
    // Get resource name based on chunk position
    string resourceName = $"Chunk_{chunkPosition.x}_{chunkPosition.y}_{chunkPosition.z}";

    // Check if there is a queue for this resource in the object pool
    if (objectPool.ContainsKey(resourceName))
    {
        // Traverse all objects in the scene to find the chunk to unload
        GameObject[] objects = FindObjectsOfType<GameObject>();
        foreach (GameObject obj in objects)
        {
            if (obj.name == resourceName && obj.transform.position == chunkPosition)
            {
                // Store the chunk in the object pool (disable it first)
                obj.SetActive(false);
                objectPool[resourceName].Enqueue(obj);
                return;
            }
        }
    }

    Debug.LogWarning($"Chunk to unload not found: {resourceName} at {chunkPosition}");
}

// Load surrounding chunks based on player position
public void LoadSurroundingChunks(Vector3 playerPosition)
{
    int chunkSizeInt = Mathf.RoundToInt(chunkSize);
    int halfChunkSize = chunkSizeInt / 2;

    // Traverse and load surrounding chunks of the player
    for (int x = -halfChunkSize; x <= halfChunkSize; x++)
    {
        for (int z = -halfChunkSize; z <= halfChunkSize; z++)
        {
            Vector3 chunkPosition = new Vector3(x * chunkSize, 0, z * chunkSize);
            LoadChunk(chunkPosition);
        }
    }
}

// Example: Path planning combined with genetic algorithm (only the framework is shown here, specific implementation needs to be written according to the logic of the genetic algorithm)
public void PlanPathUsingGeneticAlgorithm(Vector3 startPosition, Vector3 endPosition)
{
    // Define genetic algorithm parameters
    int chromosomeLength = 100; // Assume there are 100 nodes in the scene for path planning
    int populationSize = 50; // Population size
    int generations = 500; // Number of iterations
    float mutationRate = 0.01f; // Mutation rate

    // Initialize population
    List<Individual> population = new List<Individual>();
    for (int i = 0; i < populationSize; i++)
    {
        population.Add(new Individual(chromosomeLength, pathNodes));
    }

    // Genetic algorithm iteration process
    for (int generation = 0; generation < generations; generation++)
    {
        // Evaluate the fitness of each individual
        foreach (var individual in population)
        {
            EvaluateFitness(individual, startPosition, endPosition);
        }

        // Selection operation (roulette wheel selection)
        List<Individual> newPopulation = new List<Individual>();
        float totalFitness = population.Sum(x => x.Fitness);
        for (int i = 0; i < populationSize; i++)
        {
            float randomValue = Random.value * totalFitness;
            float cumulativeFitness = 0;

            foreach (var individual in population)
            {
                cumulativeFitness += individual.Fitness;
                if (cumulativeFitness >= randomValue)
                {
                    newPopulation.Add(individual.Clone() as Individual);
                    break;
                }
            }
        }


         // Crossover operation (single-point crossover)
for (int i = 0; i < newPopulation.Count; i += 2)
{
    if (i + 1 < newPopulation.Count && Random.value < 0.7)
    {
        int crossoverPoint = Random.Range(1, chromosomeLength - 1);

        List<int> tempChromosome = new List<int>(newPopulation[i].Chromosome);
        newPopulation[i].Chromosome.RemoveRange(crossoverPoint, chromosomeLength - crossoverPoint);
        newPopulation[i].Chromosome.AddRange(newPopulation[i + 1].Chromosome.GetRange(crossoverPoint, chromosomeLength - crossoverPoint));

        newPopulation[i + 1].Chromosome.RemoveRange(crossoverPoint, chromosomeLength - crossoverPoint);
        newPopulation[i + 1].Chromosome.AddRange(tempChromosome.GetRange(crossoverPoint, chromosomeLength - crossoverPoint));
    }
}

// Mutation operation (randomly swap two genes)
foreach (var individual in newPopulation)
{
    if (Random.value < mutationRate)
    {
        int index1 = Random.Range(0, chromosomeLength);
        int index2 = Random.Range(0, chromosomeLength);

        while (index1 == index2)
        {
            index2 = Random.Range(0, chromosomeLength);
        }

        // Swap two genes
        int temp = individual.Chromosome[index1];
        individual.Chromosome[index1] = individual.Chromosome[index2];
        individual.Chromosome[index2] = temp;
    }
}

// Update the population
population = newPopulation;

// Output the best individual information of the current generation (optional)
Individual bestIndividual = population.OrderByDescending(x => x.Fitness).First();
Debug.Log($"Generation {generation}: Best Path Length = {bestIndividual.PathLength}, Fitness = {bestIndividual.Fitness}");
}

// Find the best individual and output the path
Individual bestIndividual = population.OrderByDescending(x => x.Fitness).First();
Debug.Log("Optimal Path: " + string.Join(" -> ", bestIndividual.Chromosome.Select(x => pathNodes[x].Position.ToString())));
}

// Method to evaluate the fitness of an individual
private void EvaluateFitness(Individual individual, Vector3 startPosition, Vector3 endPosition)
{
    float pathLength = 0;
    bool isValidPath = true;
    Vector3 currentPosition = startPosition;

    // Iterate through the node indices in the chromosome, calculate the path length, and check the path validity
    for (int i = 0; i < individual.Chromosome.Count - 1; i++)
    {
        int currentNodeIndex = individual.Chromosome[i];
        int nextNodeIndex = individual.Chromosome[i + 1];

        Vector3 currentNodePosition = pathNodes[currentNodeIndex].Position;
        Vector3 nextNodePosition = pathNodes[nextNodeIndex].Position;

        // Check if the path passes through an obstacle (assuming obstacle nodes are marked in the pathNodes list)
        if (pathNodes[currentNodeIndex].IsObstacle || pathNodes[nextNodeIndex].IsObstacle)
        {
            isValidPath = false;
            break;
        }

        // Calculate the path length (a more complex path smoothing algorithm can be used; here it is simplified to straight-line distance)
        pathLength += Vector3.Distance(currentNodePosition, nextNodePosition);

        // Update the current position
        currentPosition = nextNodePosition;
    }

    // Check if the goal point is reached (assuming reaching within a certain range around the goal point is considered reaching)
    float goalRadius = 1f; // Effective range around the goal point
    if (isValidPath && Vector3.Distance(currentPosition, endPosition) <= goalRadius)
    {
        pathLength += Vector3.Distance(currentPosition, endPosition); // Add the last segment of distance if needed
    }
    else
    {
        isValidPath = false; // The path is invalid if the goal point is not reached
    }

    // Set the path length and fitness of the individual (the shorter the path, the higher the fitness)
    individual.PathLength = isValidPath ? pathLength : float.MaxValue;
    individual.Fitness = isValidPath ? 1 / pathLength : 0;
}
}


// Modification of the Individual class, adding PathLength property and Clone method (implementing the ICloneable interface is required)
public class Individual : ICloneable
{
    public List<int> Chromosome; // Chromosome (sequence of path node indices)
    public float Fitness; // Fitness
    public float PathLength; // Path length (for output and comparison)

    public Individual(int chromosomeLength, List<PathNode> pathNodes)
    {
        Chromosome = new List<int>();
        for (int i = 0; i < chromosomeLength; i++)
        {
            Chromosome.Add(i); // Initialize the chromosome as a random permutation of node indices (here simplified as sequential arrangement, should be randomized in practical applications)
        }
        // Note: Here, for demonstration purposes, the order is not shuffled. In practical applications, a random algorithm should be used to generate the initial population.

        // Initialize fitness and path length to 0 (will be set during the evaluation process)
        Fitness = 0;
        PathLength = 0;
    }

    // Clone method (implementing the ICloneable interface)
    public object Clone()
    {
        return new Individual(Chromosome.Count, null) // Assuming pathNodes are defined externally, so they don't need to be passed here
        {
            Chromosome = new List<int>(this.Chromosome),
            Fitness = this.Fitness,
            PathLength = this.PathLength
        };
    }
}















































































