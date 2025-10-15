using UnityEngine;
using System.Collections.Generic;

public class PathVisualizer : MonoBehaviour
{
    // List of positions to draw the path
    public List<Vector3> pathPositions = new List<Vector3>();

    // Color for the path visualization
    public Color pathColor = Color.red;

    // Draw the path using Gizmos
    private void OnDrawGizmos()
    {
        Gizmos.color = pathColor;
        for (int i = 0; i < pathPositions.Count - 1; i++)
        {
            Gizmos.DrawLine(pathPositions[i], pathPositions[i + 1]);
        }
    }

    // Add a new position to the path
    public void AddPathPosition(Vector3 position)
    {
        pathPositions.Add(position);
    }

    // Clear the path
    public void ClearPath()
    {
        pathPositions.Clear();
    }
}
