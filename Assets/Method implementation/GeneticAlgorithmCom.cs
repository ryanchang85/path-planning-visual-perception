using System.Collections.Generic;
using UnityEngine;

namespace GeneticAlgorithmCom
{
    public class GeneticAlgorithm : MonoBehaviour
    {
        public int populationSize = 100;
        public int generations = 1000;
        public float mutationRate = 0.01f;
        private Population population;

        void Start()
        {
            InitializeAlgorithm();
        }

        private void InitializeAlgorithm()
        {
            population = new Population(populationSize);
            population.Initialize();
        }

        public void RunAlgorithm()
        {
            for (int generation = 0; generation < generations; generation++)
            {
                population.EvaluateFitness();
                population.SelectParents();
                population.CrossoverAndMutate(mutationRate);
            }
            Individual bestIndividual = population.GetBestIndividual();
            Debug.Log("Best Path: " + bestIndividual.GetPath());
        }
    }
}
