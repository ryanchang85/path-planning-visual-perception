using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Visualization : MonoBehaviour
{
    // Reference to an instance of the Ant Colony algorithm class (assuming it already exists and contains data for paths, pheromone grid, and potential field grid)
    public PotentialFieldAntColony antColony;

    // Visualization parameters
    public Color pathColor = Color.red;
    public float pathLineWidth = 0.2f;
    public float pathTransparency = 0.75f;

    public Color pheromoneColor = Color.blue;
    public float pheromoneSphereRadius = 0.2f;
    public float pheromoneTransparency = 0.5f;
    public float pheromoneScaleFactor = 5.0f; // Used to adjust the size of pheromone spheres

    public Color potentialFieldColor = Color.green;
    public float potentialFieldLineWidth = 0.1f;
    public float potentialFieldTransparency = 0.5f;
    public bool drawPotentialFieldGrid = true; // Whether to draw potential field grid lines

    // Gizmos drawing related
    private void OnDrawGizmos()
    {
        // Draw the path
        Gizmos.color = new Color(pathColor.r, pathColor.g, pathColor.b, pathTransparency);
        Gizmos.matrix = Matrix4x4.Scale(new Vector3(1, 1, pathLineWidth)); // Set line width
        DrawPath(antColony.FindBestPath());

        // Draw the pheromone grid
        Gizmos.color = new Color(pheromoneColor.r, pheromoneColor.g, pheromoneColor.b, pheromoneTransparency);
        DrawPheromoneGrid();

        // Draw the potential field grid (if enabled)
        if (drawPotentialFieldGrid)
        {
            Gizmos.color = new Color(potentialFieldColor.r, potentialFieldColor.g, potentialFieldColor.b, potentialFieldTransparency);
            Gizmos.matrix = Matrix4x4.Scale(new Vector3(1, 1, potentialFieldLineWidth)); // Set line width
            DrawPotentialFieldGrid();
        }
    }

// Draw the path
private void DrawPath(List<Vector2Int> path)
{
    for (int i = 0; i < path.Count - 1; i++)
    {
        Vector3 startPos = new Vector3(path[i].x, path[i].y, 0);
        Vector3 endPos = new Vector3(path[i + 1].x, path[i + 1].y, 0);
        Gizmos.DrawLine(startPos, endPos);
    }
}

// Draw the pheromone grid
private void DrawPheromoneGrid()
{
    float gridSize = antColony.gridSize;
    float[,] pheromoneGrid = antColony.pheromoneGrid;

    for (int i = 0; i < gridSize; i++)
    {
        for (int j = 0; j < gridSize; j++)
        {
            float pheromone = pheromoneGrid[i, j];
            float sphereRadius = pheromone * pheromoneScaleFactor;

            // Ensure the sphere size is not too small or too large
            sphereRadius = Mathf.Clamp(sphereRadius, pheromoneSphereRadius * 0.5f, pheromoneSphereRadius * 2.0f);

            Vector3 spherePosition = new Vector3(i, j, 0);
            Gizmos.DrawSphere(spherePosition, sphereRadius);
        }
    }
}

// Draw the potential field grid lines (optional)
private void DrawPotentialFieldGrid()
{
    float gridSize = antColony.gridSize;
    float[,] potentialFieldGrid = antColony.potentialFieldGrid;

    // Draw horizontal grid lines
    for (int i = 0; i <= gridSize; i++)
    {
        Vector3 start = new Vector3(0, i, 0);
        Vector3 end = new Vector3(gridSize, i, 0);
        Gizmos.DrawLine(start, end);
    }

    // Draw vertical grid lines
    for (int j = 0; j <= gridSize; j++)
    {
        Vector3 start = new Vector3(j, 0, 0);
        Vector3 end = new Vector3(j, gridSize, 0);
        Gizmos.DrawLine(start, end);
    }

    // If needed, further complex visualizations can be drawn based on potential field values (e.g., color gradients)
    /*
    for (int i = 0; i < gridSize; i++)
    {
        for (int j = 0; j < gridSize; j++)
        {
            float potentialField = potentialFieldGrid[i, j];
            // Set color or other visualization properties based on potentialField value (specific implementation omitted here)
        }
    }
    */
}

// Optional: Custom rendering method (if more advanced visualization effects are needed, a custom rendering method can be used instead of Gizmos)
    /*
    private void OnRenderObject()
    {
        // Custom rendering code (e.g., using the GL class for drawing)
        // Note: OnRenderObject requires a deeper understanding of shaders or other graphics programming
    }
    */

    // Optional: Add more visualization parameters and control options (e.g., controlled via a UI interface)
    /*
    public float customParameter;
    private void Update()
    {
        // Update visualization parameters based on user input or other logic
    }
    */

    // Ensure the visualization class is correctly associated with the ant colony algorithm class, and properly placed and configured in the Unity scene
    // ... (Other possible code and configurations, such as initialization, UI interfaces, etc., are added according to actual needs)
}

// Note: The above code assumes that the PotentialFieldAntColony class already exists and contains data for paths, pheromone grids, and potential field grids.
// You need to ensure that instances of the Visualization class and the PotentialFieldAntColony class are correctly placed and configured in the Unity scene, and are properly associated with each other.
// Additionally, you can further extend and optimize the above code according to actual needs to achieve richer visualization effects.



















