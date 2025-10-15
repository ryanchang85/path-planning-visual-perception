using System.Collections.Generic;
using UnityEngine;

namespace GeneticAlgorithm
{
    // Represents an individual in the population
    public class IndividualCom
    {
        // Path represented by this individual
        public List<Vector3> path = new List<Vector3>();

        // Fitness value of this individual
        public float fitness;

        // Initialize the individual with a random path
        public void Initialize()
        {
            // TODO: Implement initialization logic for the path
        }

        // Evaluate the fitness of this individual
        public void EvaluateFitness()
        {
            // TODO: Implement fitness evaluation logic
        }

        // Get the path represented by this individual
        public List<Vector3> GetPath()
        {
            return path;
        }
    }
}
