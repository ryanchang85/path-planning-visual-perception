using System;
using System.Collections.Generic;
using UnityEngine;

public class GeneticAlgorithmSimple
{
    // Individual class
    public class Individual
    {
        public double[] Genes { get; set; } // Gene sequence
        public double Fitness { get; set; } // Fitness value

        public Individual(int geneLength)
        {
            Genes = new double[geneLength];
            RandomizeGenes();
        }

        // Randomly initialize genes
        public void RandomizeGenes()
        {
            for (int i = 0; i < Genes.Length; i++)
            {
                Genes[i] = UnityEngine.Random.Range(0, 1); // Randomly generate gene value between 0 and 1
            }
        }

        // Calculate fitness (defined according to the specific problem)
        public virtual double CalculateFitness()
        {
            // Example fitness function (user needs to define according to the specific problem)
            double sum = 0;
            foreach (var gene in Genes)
            {
                sum += gene * gene; // Simple sum of squares as fitness (example)
            }
            return sum;
        }
    }

    // Genetic algorithm parameters
    public int PopulationSize { get; set; } = 100; // Population size
    public int GeneLength { get; set; } = 10; // Gene length
    public int Generations { get; set; } = 1000; // Number of iterations
    public double MutationRate { get; set; } = 0.01; // Mutation probability
    public double CrossoverRate { get; set; } = 0.7; // Crossover probability

    private List<Individual> population = new List<Individual>(); // Population

    // Initialize population
    public void InitializePopulation()
    {
        population.Clear();
        for (int i = 0; i < PopulationSize; i++)
        {
            population.Add(new Individual(GeneLength));
        }
    }

    // Selection operation (roulette wheel selection)
    public Individual RouletteWheelSelection()
    {
        double totalFitness = 0;
        foreach (var individual in population)
        {
            totalFitness += individual.Fitness;
        }

        double r = UnityEngine.Random.Range(0, totalFitness);
        double c = 0;
        foreach (var individual in population)
        {
            c += individual.Fitness;
            if (c >= r)
            {
                return individual;
            }
        }

        return null; // Theoretically should not reach here, unless there is an error
    }

      // Crossover operation (single-point crossover)
    public (Individual, Individual) Crossover(Individual parent1, Individual parent2)
    {
        int crossoverPoint = UnityEngine.Random.Range(1, parent1.Genes.Length - 1);
        Individual child1 = new Individual(GeneLength);
        Individual child2 = new Individual(GeneLength);

        Array.Copy(parent1.Genes, 0, child1.Genes, 0, crossoverPoint);
        Array.Copy(parent2.Genes, crossoverPoint, child1.Genes, crossoverPoint, parent1.Genes.Length - crossoverPoint);

        Array.Copy(parent2.Genes, 0, child2.Genes, 0, crossoverPoint);
        Array.Copy(parent1.Genes, crossoverPoint, child2.Genes, crossoverPoint, parent1.Genes.Length - crossoverPoint);

        return (child1, child2);
    }

    // Mutation operation
    public void Mutate(Individual individual)
    {
        for (int i = 0; i < individual.Genes.Length; i++)
        {
            if (UnityEngine.Random.value < MutationRate)
            {
                individual.Genes[i] = 1 - individual.Genes[i]; // Bit-flip mutation for binary encoding
            }
        }
    }

    // Main loop of the genetic algorithm
    public Individual Run()
    {
        InitializePopulation();

        for (int generation = 0; generation < Generations; generation++)
        {
            List<Individual> newPopulation = new List<Individual>();

            // Selection and crossover
            for (int i = 0; i < PopulationSize; i += 2)
            {
                Individual parent1 = RouletteWheelSelection();
                Individual parent2 = RouletteWheelSelection();

                if (UnityEngine.Random.value < CrossoverRate)
                {
                    var (child1, child2) = Crossover(parent1, parent2);
                    newPopulation.Add(child1);
                    newPopulation.Add(child2);
                }
                else
                {
                    newPopulation.Add(parent1.DeepClone());
                    newPopulation.Add(parent2.DeepClone());
                }
            }

            // Mutation
            foreach (var individual in newPopulation)
            {
                Mutate(individual);
                individual.Fitness = individual.CalculateFitness(); // Recalculate fitness
            }

            population = newPopulation;

            // Output the best individual of the current generation (optional)
            Individual bestIndividual = population[0];
            foreach (var individual in population)
            {
                if (individual.Fitness > bestIndividual.Fitness)
                {
                    bestIndividual = individual;
                }
            }
            Debug.Log($"Generation {generation}: Best Fitness = {bestIndividual.Fitness}");
        }

        // Return the best individual
        Individual bestIndividual = population[0];
        foreach (var individual in population)
        {
            if (individual.Fitness > bestIndividual.Fitness)
            {
                bestIndividual = individual;
            }
        }

        return bestIndividual;
    }


  // Individual deep clone method
public class Individual
{
    // ... (The previous code remains unchanged)

    // Deep clone method
    public Individual DeepClone()
    {
        Individual clone = (Individual)this.MemberwiseClone();
        clone.Genes = (double[])this.Genes.Clone();
        return clone;
    }
}

// Usage example
public class GeneticAlgorithmExample : MonoBehaviour
{
    void Start()
    {
        GeneticAlgorithm ga = new GeneticAlgorithm();
        Individual bestIndividual = ga.Run();
        Debug.Log("Best Individual Genes: " + string.Join(", ", bestIndividual.Genes));
        Debug.Log("Best Individual Fitness: " + bestIndividual.Fitness);
    }
}








































































