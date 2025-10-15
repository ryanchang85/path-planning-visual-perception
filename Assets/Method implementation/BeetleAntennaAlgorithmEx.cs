using UnityEngine;
using System.Collections.Generic;

public class BeetleAntennaAlgorithm : MonoBehaviour
{
    public int numberOfBeetles = 10; // Number of beetles in the swarm
    public float stepSize = 0.1f; // Step size for each beetle
    public float senseLength = 1.0f; // Length of the antennae for sensing
    public float senseStrength = 1.0f; // Strength of the sensing (how much it affects movement)
    public int maxIterations = 1000; // Maximum number of iterations

    private List<Beetle> beetles = new List<Beetle>();

    void Start()
    {
        // Initialize the beetles
        for (int i = 0; i < numberOfBeetles; i++)
        {
            // Create a new beetle and set its initial position to a random point within the scene
            Vector3 randomPosition = new Vector3(Random.Range(-10, 10), Random.Range(0, 10), Random.Range(-10, 10));
            Beetle beetle = new Beetle(randomPosition, stepSize, senseLength, senseStrength);
            beetles.Add(beetle);
        }
    }

    void Update()
    {
        for (int i = 0; i < beetles.Count; i++)
        {
            beetles[i].UpdatePosition();

            // Visualize the beetle's position and movement
            Debug.DrawLine(Vector3.zero, beetles[i].position, Color.red);
        }

        if (IterationCounter >= maxIterations)
        {
            Debug.Log("Algorithm has finished after " + IterationCounter + " iterations.");
            IterationCounter = 0;
        }
    }

    private int IterationCounter = 0;

    // Class to represent a beetle
    public class Beetle
    {
        public Vector3 position; // Position of the beetle in 3D space
        public float stepSize; // Step size for movement
        public float senseLength; // Length of the antennae for sensing
        public float senseStrength; // Strength of the sensing

        // Constructor to initialize the beetle
        public Beetle(Vector3 position, float stepSize, float senseLength, float senseStrength)
        {
            this.position = position;
            this.stepSize = stepSize;
            this.senseLength = senseLength;
            this.senseStrength = senseStrength;
        }

        // Method to update the beetle's position
        public void UpdatePosition()
        {
            // Calculate the direction for movement based on the sensing mechanism
            Vector3 direction = CalculateDirection();

            // Update the beetle's position
            position += direction * stepSize;
            IterationCounter++;
        }

        private Vector3 CalculateDirection()
        {
            Vector3 point1 = position + new Vector3(Random.Range(-senseLength, senseLength), Random.Range(-senseLength, senseLength), Random.Range(-senseLength, senseLength));
            Vector3 point2 = position + new Vector3(Random.Range(-senseLength, senseLength), Random.Range(-senseLength, senseLength), Random.Range(-senseLength, senseLength));

            float fitness1 = EvaluateFitness(point1);
            float fitness2 = EvaluateFitness(point2);

            Vector3 direction = (fitness1 > fitness2) ? (point1 - position) : (point2 - position);

            direction.Normalize();
            direction *= senseStrength;

            return direction;
        }

        private float EvaluateFitness(Vector3 point)
        {
            // assume a fitness function that returns the negative of the Euclidean distance from the origin
            return -Vector3.Distance(point, Vector3.zero);
        }
    }
}
