using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotentialFieldAntColonyEx : MonoBehaviour
{
    // ... (Existing code remains unchanged, including grid size, number of ants, pheromone, and other parameters)

    // New: Parameters for dynamically adjusting the potential field
    public float potentialFieldAdjustRate = 0.1f; // Potential field adjustment rate
    public int adjustIterations = 50; // Number of iterations for adjusting the potential field

    // New: Path smoothing parameters
    public int smoothingIterations = 10; // Number of smoothing iterations

    // New: Obstacle influence range
    public int obstacleInfluenceRange = 1; // Obstacle influence range

    // ... (Other member variables, including grid, ants, pheromone, potential field, etc.)

    // Visualization parameters (moved from the Visualization class for integration)
    public Color pathColor = Color.red;
    public float pathLineWidth = 0.2f;
    public float pathTransparency = 0.75f;

    public Color pheromoneColor = Color.blue;
    public float pheromoneSphereRadius = 0.2f;
    public float pheromoneTransparency = 0.5f;
    public float pheromoneScaleFactor = 5.0f; // Scale factor for adjusting the size of pheromone spheres

    public Color potentialFieldColor = Color.green;
    public float potentialFieldLineWidth = 0.1f;
    public float potentialFieldTransparency = 0.5f;
    public bool drawPotentialFieldGrid = true; // Whether to draw potential field grid lines

    // ... (Existing code for Start, Update, and other methods)

    // New: Initialize obstacle influence grid (for calculating obstacle influence on the potential field)
    void InitializeObstacleInfluenceGrid()
    {
        // ... (Existing code)
    }

    // New: Dynamically adjust the potential field
    void AdjustPotentialField()
    {
        // ... (Existing code)
    }

    // New: Path smoothing function
    List<Vector2Int> SmoothPath(List<Vector2Int> path)
    {
        // ... (Existing code)
    }

    // Modified: Update potential field grid function, incorporating dynamic adjustment of the potential field
    void UpdatePotentialFieldGrid()
    {
        // ... (Existing code)
    }


   // Modified: Find best path function, incorporating path smoothing
List<Vector2Int> FindBestPath()
{
    // ... (Existing code)
}

// Visualize paths, pheromone grids, and potential field grids (moved from the Visualization class to here with slight modifications to adapt to the current class)
private void OnDrawGizmos()
{
    // Draw paths
    Gizmos.color = new Color(pathColor.r, pathColor.g, pathColor.b, pathTransparency);
    Gizmos.matrix = Matrix4x4.Scale(new Vector3(1, 1, pathLineWidth)); // Set line width
    DrawPath(FindBestPath());

    // Draw pheromone grid
    Gizmos.color = new Color(pheromoneColor.r, pheromoneColor.g, pheromoneColor.b, pheromoneTransparency);
    DrawPheromoneGrid();

    // Draw potential field grid (if enabled)
    if (drawPotentialFieldGrid)
    {
        Gizmos.color = new Color(potentialFieldColor.r, potentialFieldColor.g, potentialFieldColor.b, potentialFieldTransparency);
        Gizmos.matrix = Matrix4x4.Scale(new Vector3(1, 1, potentialFieldLineWidth)); // Set line width
        DrawPotentialFieldGrid();
    }
}

// Draw paths (same method as in the Visualization class)
private void DrawPath(List<Vector2Int> path)
{
    for (int i = 0; i < path.Count - 1; i++)
    {
        Vector3 startPos = new Vector3(path[i].x, path[i].y, 0);
        Vector3 endPos = new Vector3(path[i + 1].x, path[i + 1].y, 0);
        Gizmos.DrawLine(startPos, endPos);
    }
}

// Draw pheromone grid (same method as in the Visualization class)
private void DrawPheromoneGrid()
{
    float gridSize = this.gridSize;
    float[,] pheromoneGrid = this.pheromoneGrid;

    for (int i = 0; i < gridSize; i++)
    {
        for (int j = 0; j < gridSize; j++)
        {
            float pheromone = pheromoneGrid[i, j];
            float sphereRadius = pheromone * pheromoneScaleFactor;

            // Ensure sphere size is not too small or too large
            sphereRadius = Mathf.Clamp(sphereRadius, pheromoneSphereRadius * 0.5f, pheromoneSphereRadius * 2.0f);

            Vector3 spherePosition = new Vector3(i, j, 0);
            Gizmos.DrawSphere(spherePosition, sphereRadius);
        }
    }
}


    // Draw potential field grid lines (same method as in the Visualization class, but adapted to the member variables of the current class)
private void DrawPotentialFieldGrid()
{
    float gridSize = this.gridSize;
    float[,] potentialFieldGrid = this.potentialFieldGrid;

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

// ... (Other possible code and functions, such as path optimization algorithms, support for multiple start and end points, etc.)
}

// Notes:
// 1. The original Visualization class was removed, and its visualization methods were directly moved to the PotentialFieldAntColony class.
// 2. Ensured that the naming of all variables and methods is consistent with the current class.
// 3. The DrawPath, DrawPheromoneGrid, and DrawPotentialFieldGrid methods are called in the OnDrawGizmos method to draw visualization effects.
// 4. You can further extend and optimize the above code as needed to achieve richer visualization effects or add other functionality.






































































































































































