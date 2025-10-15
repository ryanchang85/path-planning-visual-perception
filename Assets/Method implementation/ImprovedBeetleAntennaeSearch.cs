using UnityEngine;

public class ImprovedBeetleAntennaeSearch : MonoBehaviour
{
    // Search space bounds
    public Vector3 lowerBound;
    public Vector3 upperBound;

    // Beetle position and direction
    private Vector3 beetlePosition;
    private Vector3 beetleDirection;

    // Step size and iteration count
    private float stepSize;
    private int maxIterations;

    // Convergence criteria
    private float convergenceThreshold;
    private int currentIteration;

    // Best solution found
    private Vector3 bestSolution;
    private float bestCost;

    // Constructor or initialization method
    void Start()
    {
        // Initialize parameters
        beetlePosition = (lowerBound + upperBound) / 2; // Start in the middle of the search space
        beetleDirection = Random.insideUnitSphere; // Random direction
        stepSize = 1.0f; // Initial step size
        maxIterations = 1000; // Maximum number of iterations
        convergenceThreshold = 0.01f; // Convergence threshold for the cost function
        currentIteration = 0;

        // Reset best solution and cost
        bestSolution = beetlePosition;
        bestCost = float.PositiveInfinity;

        // Start the search
        StartCoroutine(Search());
    }

    // Coroutine for the search process
    private System.Collections.IEnumerator Search()
    {
        while (currentIteration < maxIterations)
        {
            // Generate left and right antennae positions
            Vector3 leftAntenna = beetlePosition + stepSize * beetleDirection;
            Vector3 rightAntenna = beetlePosition - stepSize * beetleDirection;

            // Ensure positions are within bounds
            leftAntenna = ClampPosition(leftAntenna, lowerBound, upperBound);
            rightAntenna = ClampPosition(rightAntenna, lowerBound, upperBound);

            // Evaluate cost function at left and right antennae positions
            float leftCost = EvaluateCostFunction(leftAntenna);
            float rightCost = EvaluateCostFunction(rightAntenna);

            // Update beetle position based on cost comparison
            if (leftCost < rightCost)
            {
                beetlePosition = leftAntenna;
            }
            else
            {
                beetlePosition = rightAntenna;
            }

            // Update best solution and cost if necessary
            float currentCost = EvaluateCostFunction(beetlePosition);
            if (currentCost < bestCost)
            {
                bestSolution = beetlePosition;
                bestCost = currentCost;
            }

            // Check for convergence
            if (Mathf.Abs(currentCost - bestCost) / Mathf.Abs(bestCost) < convergenceThreshold)
            {
                break;
            }

            // Adjust step size for adaptive step control (optional)
            // stepSize *= 0.98; // Example of step size decay

            // Increment iteration count
            currentIteration++;

            // Yield to allow other coroutines to run (optional for performance)
            yield return null;
        }

        // Output best solution found
        Debug.Log("Best Solution Found: " + bestSolution);
        Debug.Log("Best Cost: " + bestCost);
    }

    // Method to clamp a position within specified bounds
    private Vector3 ClampPosition(Vector3 position, Vector3 lowerBound, Vector3 upperBound)
    {
        return new Vector3(
            Mathf.Clamp(position.x, lowerBound.x, upperBound.x),
            Mathf.Clamp(position.y, lowerBound.y, upperBound.y),
            Mathf.Clamp(position.z, lowerBound.z, upperBound.z)
        );
    }

    // Method to evaluate the cost function at a given position
    // This method should be implemented based on the specific problem being solved
    private float EvaluateCostFunction(Vector3 position)
    {
        // Example cost function: sum of squares of position coordinates (for testing purposes)
        // In a real-world application, this would be replaced with the actual cost function for path planning
        return position.x * position.x + position.y * position.y + position.z * position.z;
    }
}
