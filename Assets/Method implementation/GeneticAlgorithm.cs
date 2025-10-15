using UnityEngine;
using System.Collections.Generic;
using System.Linq;

// Path planning node class
public class PathNode
{
    public Vector3 Position; // Node position
    public bool IsObstacle; // Whether it is an obstacle

    public PathNode(Vector3 position, bool isObstacle)
    {
        Position = position;
        IsObstacle = isObstacle;
    }
}

// Genetic algorithm individual class
public class Individual
{
    public List<int> Chromosome; // Chromosome (sequence of path node indices)
    public float Fitness; // Fitness

    public Individual(int chromosomeLength)
    {
        Chromosome = new List<int>();
        for (int i = 0; i < chromosomeLength; i++)
        {
            Chromosome.Add(i); // Initialize the chromosome as a random permutation of node indices
        }
        Chromosome = Chromosome.OrderBy(x => Random.value).ToList(); // Randomly shuffle the order
        Fitness = 0; // Initialize fitness to 0
    }
}

     // Method to calculate individual fitness
    public void CalculateFitness(List<PathNode> nodes, Vector3 start, Vector3 goal)
    {
        float pathLength = 0;
        Vector3 currentPosition = start;
        bool isValidPath = true;

        for (int i = 0; i < Chromosome.Count - 1; i++)
        {
            int currentNodeIndex = Chromosome[i];
            int nextNodeIndex = Chromosome[i + 1];

            Vector3 currentNodePosition = nodes[currentNodeIndex].Position;
            Vector3 nextNodePosition = nodes[nextNodeIndex].Position;

            // Check if the path passes through an obstacle
            if (nodes[currentNodeIndex].IsObstacle || nodes[nextNodeIndex].IsObstacle)
            {
                isValidPath = false;
                break;
            }

            // Calculate the path length
            pathLength += Vector3.Distance(currentNodePosition, nextNodePosition);

            // Update the current position
            currentPosition = nextNodePosition;
        }

        // Check if the goal is reached
        if (isValidPath && Vector3.Distance(currentPosition, goal) < 1) // Assume within 1 unit range around the goal as reaching
        {
            pathLength += Vector3.Distance(currentPosition, goal); // Add the final segment distance
        }
        else
        {
            isValidPath = false; // If the goal is not reached, the path is invalid
        }

        // Calculate fitness (the shorter the path, the higher the fitness)
        Fitness = isValidPath ? 1 / pathLength : 0;
    }
}

// Genetic algorithm class
public class GeneticAlgorithm
{
    public List<PathNode> Nodes; // List of path nodes
    public List<Individual> Population; // Population
    public int PopulationSize; // Population size
    public int ChromosomeLength; // Chromosome length (number of nodes)
    public int Generations; // Number of iterations
    public float MutationRate; // Mutation rate
    public Vector3 StartPosition; // Start position
    public Vector3 GoalPosition; // Goal position

    public GeneticAlgorithm(List<PathNode> nodes, int populationSize, int chromosomeLength, int generations, float mutationRate, Vector3 startPosition, Vector3 goalPosition)
    {
        Nodes = nodes;
        PopulationSize = populationSize;
        ChromosomeLength = chromosomeLength;
        Generations = generations;
        MutationRate = mutationRate;
        StartPosition = startPosition;
        GoalPosition = goalPosition;

        // Initialize population
        Population = new List<Individual>();
        for (int i = 0; i < PopulationSize; i++)
        {
            Population.Add(new Individual(ChromosomeLength));
        }
    }


// Genetic algorithm running method
public void Run()
{
    for (int generation = 0; generation < Generations; generation++)
    {
        // Calculate the fitness of each individual
        foreach (var individual in Population)
        {
            individual.CalculateFitness(Nodes, StartPosition, GoalPosition);
        }

        // Selection operation (roulette wheel selection)
        List<Individual> newPopulation = new List<Individual>();
        float totalFitness = Population.Sum(x => x.Fitness);
        for (int i = 0; i < PopulationSize; i++)
        {
            float randomValue = Random.value * totalFitness;
            float cumulativeFitness = 0;

            foreach (var individual in Population)
            {
                cumulativeFitness += individual.Fitness;
                if (cumulativeFitness >= randomValue)
                {
                    newPopulation.Add(individual.Clone() as Individual); // Clone the selected individual
                    break;
                }
            }
        }

        // Crossover operation (single-point crossover)
        for (int i = 0; i < newPopulation.Count; i += 2)
        {
            if (i + 1 < newPopulation.Count && Random.value < 0.7) // Perform crossover with 70% probability
            {
                int crossoverPoint = Random.Range(1, ChromosomeLength - 1);

                List<int> tempChromosome = new List<int>(newPopulation[i].Chromosome);
                newPopulation[i].Chromosome.RemoveRange(crossoverPoint, ChromosomeLength - crossoverPoint);
                newPopulation[i].Chromosome.AddRange(newPopulation[i + 1].Chromosome.GetRange(crossoverPoint, ChromosomeLength - crossoverPoint));

                newPopulation[i + 1].Chromosome.RemoveRange(crossoverPoint, ChromosomeLength - crossoverPoint);
                newPopulation[i + 1].Chromosome.AddRange(tempChromosome.GetRange(crossoverPoint, ChromosomeLength - crossoverPoint));
            }
        }

        // Mutation operation (randomly swap two genes)
        foreach (var individual in newPopulation)
        {
            if (Random.value < MutationRate) // Perform mutation with the specified mutation rate
            {
                int index1 = Random.Range(0, ChromosomeLength);
                int index2 = Random.Range(0, ChromosomeLength);

                while (index1 == index2) // Ensure the two indices are different
                {
                    index2 = Random.Range(0, ChromosomeLength);
                }

                // Swap two genes
                int temp = individual.Chromosome[index1];
                individual.Chromosome[index1] = individual.Chromosome[index2];
                individual.Chromosome[index2] = temp;
            }
        }

        // Update the population for the next generation
        Population = newPopulation;
    }
}


        // Find the best individual
        Individual bestIndividual = Population.OrderByDescending(x => x.Fitness).First();
        Debug.Log("Best Path: " + string.Join(" -> ", bestIndividual.Chromosome.Select(x => Nodes[x].Position.ToString())));
    }
}

// Clone method for the Individual class (requires implementing the ICloneable interface)
public class Individual : ICloneable
{
    // ... (The previous code remains unchanged)

    public object Clone()
    {
        return new Individual(ChromosomeLength)
        {
            Chromosome = new List<int>(this.Chromosome),
            Fitness = this.Fitness
        };
    }
}

// Entry point for the Unity script
public class PathPlanning : MonoBehaviour
{
    public List<PathNode> pathNodes; // List of path nodes (set in the Inspector panel)
    public int populationSize = 50; // Population size
    public int chromosomeLength = 20; // Chromosome length (number of nodes)
    public int generations = 100; // Number of generations
    public float mutationRate = 0.01f; // Mutation rate
    public Transform startPoint; // Start point (set in the Inspector panel)
    public Transform endPoint; // End point (set in the Inspector panel)

    void Start()
    {
        // Initialize the list of path nodes (assuming path nodes have been set in the Inspector panel)
        // ... (You can add code to load path nodes from a file or other source)

        // Create an instance of the genetic algorithm and run it
        GeneticAlgorithm ga = new GeneticAlgorithm(pathNodes, populationSize, chromosomeLength, generations, mutationRate, startPoint.position, endPoint.position);
        ga.Run();
    }
}






























































































