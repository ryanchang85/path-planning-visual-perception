using UnityEngine;
using System.Collections.Generic;

public class BeetlePathPlanningEx : MonoBehaviour
{
    // Parameters for beetle path planning
    public int maxIterations = 1000;
    public float stepSize = 0.1f;
    public float decayRate = 0.95f;

    public Vector3 startPosition;
    public Vector3 endPosition;
    public List<Vector3> pathPoints = new List<Vector3>();

    private LineRenderer lineRenderer;
    private Material lineMaterial;

    void Start()
    {
        GameObject lineGO = new GameObject("PathLine");
        lineRenderer = lineGO.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 0;

        lineMaterial = new Material(Shader.Find("Particles/Alpha Blended"));
        lineMaterial.SetColor("_Color", Color.red);
        lineRenderer.material = lineMaterial;
        StartPathPlanning();
    }

    void StartPathPlanning()
    {
        Vector3 currentPosition = startPosition;
        pathPoints.Clear();
        pathPoints.Add(currentPosition);

        for (int i = 0; i < maxIterations; i++)
        {
            Vector3 direction = (endPosition - currentPosition).normalized;
            Vector3 nextPosition = currentPosition + direction * stepSize;

            pathPoints.Add(nextPosition);

            // updating the direction based on the fitness gradient.
            // Decrease the step size for finer control as iterations increase
            stepSize *= decayRate;

            if (Vector3.Distance(nextPosition, endPosition) < 0.1f)
            {
                break;
            }

            currentPosition = nextPosition;
        }

        UpdateLineRenderer();
    }

    void UpdateLineRenderer()
    {
        lineRenderer.positionCount = pathPoints.Count;
        for (int i = 0; i < pathPoints.Count; i++)
        {
            lineRenderer.SetPosition(i, pathPoints[i]);
        }
    }

    void Update()
    {
        // Optionally, you can add code here to update the visualization dynamically
        // or to reset the path planning based on user input.
    }

    public void ResetPath()
    {
        pathPoints.Clear();
        lineRenderer.positionCount = 0;
    }
}
