using UnityEngine;
using System.Collections.Generic;

public class GreyWolfOptimizerOT : MonoBehaviour
{
    // Parameters for the GWO algorithm
    public int numWolves = 30;
    public int maxIterations = 100;
    public float alphaCoefficient = 2.0f;
    public float betaCoefficient = 1.5f;
    public float deltaCoefficient = 1.0f;

    // Positions of the alpha, beta, and delta wolves
    private Vector3 alphaPosition;
    private Vector3 betaPosition;
    private Vector3 deltaPosition;

    // List of wolf positions
    private List<Vector3> wolfPositions = new List<Vector3>();

    // Initialize the wolf positions
    public void InitializeWolves(List<Vector3> initialPositions)
    {
        wolfPositions = new List<Vector3>(initialPositions);
        alphaPosition = wolfPositions[0]; // For simplicity, initially set alpha to the first wolf
        betaPosition = wolfPositions[1];  // Set beta to the second wolf
        deltaPosition = wolfPositions[2]; // Set delta to the third wolf
    }

    // Update the wolf positions based on the GWO algorithm
    public void UpdateWolfPositions()
    {
        // Placeholder for the GWO update logic
        // This should include calculations for A, C, D, X, and updating alpha, beta, delta positions

        // For simplicity, we'll just randomly update the wolf positions here
        for (int i = 0; i < wolfPositions.Count; i++)
        {
            wolfPositions[i] += new Vector3(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f));
        }

        // Update alpha, beta, delta based on new positions (this is a placeholder)
        alphaPosition = FindBestPosition(wolfPositions);
        betaPosition = FindSecondBestPosition(wolfPositions, alphaPosition);
        deltaPosition = FindThirdBestPosition(wolfPositions, alphaPosition, betaPosition);
    }

    // Find the best position in the list
    private Vector3 FindBestPosition(List<Vector3> positions)
    {
        Vector3 bestPosition = positions[0];
        float bestValue = CalculateValue(bestPosition); // Placeholder for a fitness function

        for (int i = 1; i < positions.Count; i++)
        {
            float currentValue = CalculateValue(positions[i]);
            if (currentValue < bestValue)
            {
                bestValue = currentValue;
                bestPosition = positions[i];
            }
        }

        return bestPosition;
    }

    // Find the second best position in the list (excluding the best position)
    private Vector3 FindSecondBestPosition(List<Vector3> positions, Vector3 bestPosition)
    {
        Vector3 secondBestPosition = positions[0];
        float secondBestValue = float.MaxValue;

        for (int i = 0; i < positions.Count; i++)
        {
            if (positions[i] != bestPosition)
            {
                float currentValue = CalculateValue(positions[i]);
                if (currentValue < secondBestValue)
                {
                    secondBestValue = currentValue;
                    secondBestPosition = positions[i];
                }
            }
        }

        return secondBestPosition;
    }

    // Find the third best position in the list (excluding the best and second best positions)
    private Vector3 FindThirdBestPosition(List<Vector3> positions, Vector3 bestPosition, Vector3 secondBestPosition)
    {
        Vector3 thirdBestPosition = positions[0];
        float thirdBestValue = float.MaxValue;

        for (int i = 0; i < positions.Count; i++)
        {
            if (positions[i] != bestPosition && positions[i] != secondBestPosition)
            {
                float currentValue = CalculateValue(positions[i]);
                if (currentValue < thirdBestValue)
                {
                    thirdBestValue = currentValue;
                    thirdBestPosition = positions[i];
                }
            }
        }

        return thirdBestPosition;
    }

    // Placeholder for a fitness function to calculate the value of a position
    private float CalculateValue(Vector3 position)
    {
        // This should be replaced with the actual fitness function for your path planning problem
        return position.magnitude; // Placeholder value
    }

    // Get the best position found by the GWO algorithm
    public Vector3 GetBestPosition()
    {
        return alphaPosition;
    }
}
