using System.Collections.Generic;
using UnityEngine;

namespace GeneticAlgorithm
{
    // Represents a population of individuals
    public class Population
    {
        // List of individuals in the population
        public List<Individual> individuals = new List<Individual>();

        // Constructor
        public Population(int size)
        {
            for (int i = 0; i < size; i++)
            {
                Individual individual = new Individual();
                individual.Initialize();
                individuals.Add(individual);
            }
        }

        // Initialize the population
        public void Initialize()
        {
            // Initialization logic can be moved to Individual.Initialize()
        }

        // Evaluate the fitness of each individual in the population
        public void EvaluateFitness()
        {
            foreach (Individual individual in individuals)
            {
                individual.EvaluateFitness();
            }
        }

        // Select parents for mating based on their fitness
        public void SelectParents()
        {
            // TODO: Implement parent selection logic
        }

        // Crossover and mutate to create a new population
        public void CrossoverAndMutate(float mutationRate)
        {
            List<Individual> newPopulation = new List<Individual>();

            // Perform crossover and mutation
            for (int i = 0; i < individuals.Count; i++)
            {
                // TODO: Implement crossover and mutation logic
            }

            // Replace the current population with the new population
            individuals = newPopulation;
        }

        // Get the best individual in the population
        public Individual GetBestIndividual()
        {
            Individual bestIndividual = individuals[0];

            for (int i = 1; i < individuals.Count; i++)
            {
                if (individuals[i].fitness > bestIndividual.fitness)
                {
                    bestIndividual = individuals[i];
                }
            }

            return bestIndividual;
        }
    }
}
