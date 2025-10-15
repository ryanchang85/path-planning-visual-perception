using System;
using UnityEngine;

public class BeetleAntennaeAlgorithmBasic
{
    private float stepSize = 1.0f;
    private int maxIterations = 1000;

    public Vector3 RunAlgorithm(Vector3 startPoint, Vector3 endPoint)
    {
        Vector3 currentPosition = startPoint;
        Vector3 bestPosition = startPoint;
        float bestDistance = Vector3.Distance(currentPosition, endPoint);

        for (int i = 0; i < maxIterations; i++)
        {
            // Simulate the movement of the beetle
            Vector3 leftAntennaPosition = currentPosition + GetRandomDirection() * stepSize;
            Vector3 rightAntennaPosition = currentPosition - GetRandomDirection() * stepSize;

            float leftDistance = Vector3.Distance(leftAntennaPosition, endPoint);
            float rightDistance = Vector3.Distance(rightAntennaPosition, endPoint);

            if (leftDistance < rightDistance)
            {
                currentPosition = leftAntennaPosition;
            }
            else
            {
                currentPosition = rightAntennaPosition;
            }

            float currentDistance = Vector3.Distance(currentPosition, endPoint);
            if (currentDistance < bestDistance)
            {
                bestDistance = currentDistance;
                bestPosition = currentPosition;
            }
        }

        return bestPosition;
    }

    private Vector3 GetRandomDirection()
    {
        float angle = UnityEngine.Random.Range(0.0f, 2 * Mathf.PI);
        float magnitude = UnityEngine.Random.Range(0.5f, 1.5f); 
        return new Vector3(Mathf.Cos(angle) * magnitude, 0, Mathf.Sin(angle) * magnitude);
    }
}
