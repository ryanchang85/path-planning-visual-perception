using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeetleAntennaeSearch : MonoBehaviour
{
    // Number of beetles
    public int beetleCount = 10;
    // Number of iterations
    public int iterationCount = 100;
    // Array of beetle positions
    private Vector3[] beetlePositions;
    // Fitness function (needs to be defined according to the specific problem)
    private Func<Vector3, float> fitnessFunction;

    void Start()
    {
        // Initialize beetle positions
        beetlePositions = new Vector3[beetleCount];
        for (int i = 0; i < beetleCount; i++)
        {
            // Randomly initialize beetle positions within the scene boundaries
            beetlePositions[i] = new Vector3(
                Random.Range(-sceneBounds.x, sceneBounds.x),
                Random.Range(-sceneBounds.y, sceneBounds.y),
                Random.Range(-sceneBounds.z, sceneBounds.z)
            );
        }

        StartCoroutine(BeetleAntennaeSearchAlgorithm());
    }

    // Beetle antennae search coroutine
    private IEnumerator BeetleAntennaeSearchAlgorithm()
    {
        for (int iteration = 0; iteration < iterationCount; iteration++)
        {
            // Search for each beetle
            for (int i = 0; i < beetleCount; i++)
            {
                Vector3 leftAntenna = beetlePositions[i] + (Random.insideUnitSphere * antennaLength - antennaLength / 2f * Vector3.right);
                Vector3 rightAntenna = beetlePositions[i] + (Random.insideUnitSphere * antennaLength + antennaLength / 2f * Vector3.right);

                float leftFitness = fitnessFunction(leftAntenna);
                float rightFitness = fitnessFunction(rightAntenna);

                if (leftFitness < rightFitness)
                {
                    beetlePositions[i] += stepSize * (rightAntenna - leftAntenna).normalized;
                }
                else
                {
                    beetlePositions[i] -= stepSize * (rightAntenna - leftAntenna).normalized;
                }
            }
            yield return null;

OnDrawGizmos();
}

private void OnDrawGizmos()
{
    Gizmos.color = Color.red;
    Gizmos.sphereSize = 1.0f;

    for (int i = 0; i < beetleCount; i++)
    {
        Gizmos.DrawSphere(beetlePositions[i], 0.5f);
    }

    Gizmos.color = Color.blue;

    for (int i = 0; i < beetleCount; i++)
    {
        for (int j = 0; j < beetlePaths[i].Count - 1; j++)
        {
            Gizmos.DrawLine(beetlePaths[i][j], beetlePaths[i][j + 1]);
        }
    }
}

Vector3 bestPosition = beetlePositions[0];
float bestFitness = fitnessFunction(bestPosition);
for (int i = 1; i < beetleCount; i++)
{
    float currentFitness = fitnessFunction(beetlePositions[i]);
    if (currentFitness < bestFitness)
    {
        bestPosition = beetlePositions[i];
        bestFitness = currentFitness;
    }
}
Debug.Log("Optimal position: " + bestPosition + ", fitness: " + bestFitness);
}

private Vector3 sceneBounds = new Vector3(100, 100, 100);
private float antennaLength = 5.0f;
private float stepSize = 1.0f;
}

















































