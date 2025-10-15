using UnityEngine;

public class PathFinder
{
    // Reference to the algorithm
    private BeetleAntennaeAlgorithm beetleAntennaeAlgorithm = new BeetleAntennaeAlgorithm();

    // Method to find the path
    public void FindPath()
    {
        // Define the start and end points
        Vector3 startPoint = new Vector3(0, 0, 0); // Adjust as needed
        Vector3 endPoint = new Vector3(100, 0, 100); // Adjust as needed

        // Run the algorithm to find the best position
        Vector3 bestPosition = beetleAntennaeAlgorithm.RunAlgorithm(startPoint, endPoint);

        // Visualize the path (optional)
        Debug.DrawLine(startPoint, bestPosition, Color.red, 2.0f);
    }
}
