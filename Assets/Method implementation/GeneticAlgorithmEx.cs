using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class PathNode
{
    public Vector3 Position; // Node position
    public bool IsObstacle; // Whether it is an obstacle node

    public PathNode(Vector3 position, bool isObstacle)
    {
        Position = position;
        IsObstacle = isObstacle;
    }
}

public class Individual
{
    public List<int> Chromosome; // Chromosome, representing the sequence of path node indices
    public float Fitness; // Fitness value

    public Individual(List<PathNode> pathNodes)
    {
        Chromosome = new List<int>();
        for (int i = 0; i < pathNodes.Count; i++)
        {
            Chromosome.Add(i);
        }
        Chromosome = Chromosome.OrderBy(x => Random.value).ToList(); // Randomly shuffle the order
        Fitness = 0;
    }

    public void EvaluateFitness(List<PathNode> pathNodes, Vector3 startPosition, Vector3 endPosition)
    {
        float pathLength = 0;
        bool isValidPath = true;
        Vector3 currentPosition = startPosition;

        // Traverse the node indices in the chromosome, calculate the path length, and check the validity of the path
        for (int i = 0; i < Chromosome.Count - 1; i++)
        {
            int currentNodeIndex = Chromosome[i];
            int nextNodeIndex = Chromosome[i + 1];

            Vector3 currentNodePosition = pathNodes[currentNodeIndex].Position;
            Vector3 nextNodePosition = pathNodes[nextNodeIndex].Position;
            if (pathNodes[currentNodeIndex].IsObstacle || pathNodes[nextNodeIndex].IsObstacle)
            {
                isValidPath = false;
                break;
            }
            pathLength += Vector3.Distance(currentNodePosition, nextNodePosition);
            currentPosition = nextNodePosition;
        }
    }

float goalRadius = 1f; 
if (isValidPath && Vector3.Distance(currentPosition, endPosition) <= goalRadius)
{
    // If the goal position is reached, add the last segment of distance if needed
    // If more accurate calculation is needed, you can add Vector3.Distance(currentPosition, endPosition)
}
else
{
    isValidPath = false; // If the goal position is not reached, the path is invalid
}

if (isValidPath)
{
    Fitness = 1 / pathLength; 
}
else
{
    Fitness = 0; 
}
}
}

public class GeneticAlgorithmEx
{
    public List<PathNode> PathNodes; // List of all path nodes
    public List<Individual> Population; // Population
    public Vector3 StartPosition; // Start position
    public Vector3 EndPosition; // Goal position

    public GeneticAlgorithm(List<PathNode> pathNodes, Vector3 startPosition, Vector3 endPosition, int populationSize)
    {
        PathNodes = pathNodes;
        StartPosition = startPosition;
        EndPosition = endPosition;

        Population = new List<Individual>();
        for (int i = 0; i < populationSize; i++)
        {
            Population.Add(new Individual(PathNodes));
        }
    }

    public void Run(int generations)
    {
        for (int gen = 0; gen < generations; gen++)
        {
            foreach (var individual in Population)
            {
                individual.EvaluateFitness(PathNodes, StartPosition, EndPosition);
            }

            List<Individual> newPopulation = new List<Individual>();
            float totalFitness = Population.Sum(x => x.Fitness);
            for (int i = 0; i < Population.Count; i++)
            {
                float randomValue = Random.value * totalFitness;
                float cumulativeFitness = 0;

                foreach (var individual in Population)
                {
                    cumulativeFitness += individual.Fitness;
                    if (cumulativeFitness >= randomValue)
                    {
                        newPopulation.Add(individual.Clone() as Individual);
                        break;
                    }
                }
            }


Population = newPopulation;
Individual bestIndividual = Population.OrderByDescending(x => x.Fitness).First();
Debug.Log($"Generation {gen}: Best Path Fitness = {bestIndividual.Fitness}");
}
Individual bestIndividual = Population.OrderByDescending(x => x.Fitness).First();
Debug.Log("Optimal Path: " + string.Join(" -> ", bestIndividual.Chromosome.Select(x => PathNodes[x].Position.ToString())));
}
}








































































































