


using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class BeetleAntennaeSearchPathPlanning : MonoBehaviour
{
    // Number of beetles
    public int beetleCount = 50;
    // Maximum number of iterations
    public int maxIterations = 200;
    // Step decay factor for beetles
    public float stepDecayFactor = 0.95f;
    // Initial distance between beetle's antennae
    public float initialAntennaeDistance = 10.0f;
    // Initial step size for beetles
    public float initialStepSize = 5.0f;
    // List of path nodes for visualization
    public List<Vector3> pathNodes = new List<Vector3>();
    // List of obstacles
    public List<Collider> obstacles = new List<Collider>();

    private List<Beetle> beetles = new List<Beetle>();
    private Vector3 startPosition;
    private Vector3 endPosition;

    void Start()
    {
        // Initialize beetle positions
        InitializeBeetles();
        // Set start and end positions
        startPosition = transform.position;
        endPosition = new Vector3(transform.position.x + 100, transform.position.y, transform.position.z);

        // Start path planning
        PlanPath();
    }

    void InitializeBeetles()
    {
        for (int i = 0; i < beetleCount; i++)
        {
            // Randomly initialize beetle position
            Vector3 beetlePosition = RandomPositionInBounds(startPosition, endPosition);
            float randomAngle = Random.Range(0, 2 * Mathf.PI);
            Vector3 randomDirection = new Vector3(Mathf.Sin(randomAngle), 0, Mathf.Cos(randomAngle));
            Vector3 beetleAntennaeLeft = beetlePosition + randomDirection * initialAntennaeDistance / 2;
            Vector3 beetleAntennaeRight = beetlePosition - randomDirection * initialAntennaeDistance / 2;

            beetles.Add(new Beetle
            {
                Position = beetlePosition,
                AntennaeLeft = beetleAntennaeLeft,
                AntennaeRight = beetleAntennaeRight,
                StepSize = initialStepSize,
                AntennaeDistance = initialAntennaeDistance
            });
        }
    }


   void PlanPath()
{
    for (int iteration = 0; iteration < maxIterations; iteration++)
    {
        foreach (var beetle in beetles)
        {
            // Calculate fitness
            float fitnessLeft = CalculateFitness(beetle.AntennaeLeft);
            float fitnessRight = CalculateFitness(beetle.AntennaeRight);

            // Update beetle position
            Vector3 direction = (fitnessRight > fitnessLeft) ? (beetle.AntennaeRight - beetle.Position).normalized : (beetle.AntennaeLeft - beetle.Position).normalized;
            beetle.Position += direction * beetle.StepSize;

            // Update beetle's antennae positions
            beetle.AntennaeLeft = beetle.Position + direction * beetle.AntennaeDistance / 2;
            beetle.AntennaeRight = beetle.Position - direction * beetle.AntennaeDistance / 2;

            // Decrease step size and antennae distance
            beetle.StepSize *= stepDecayFactor;
            beetle.AntennaeDistance *= stepDecayFactor;
        }

        // Update the best path
        UpdateBestPath();

        // Visualize the path
        VisualizePath();
    }
}

float CalculateFitness(Vector3 position)
{
    // Consider path length and obstacles
    float pathLength = Vector3.Distance(startPosition, position);
    float obstaclePenalty = 0.0f;

    foreach (var obstacle in obstacles)
    {
        float distanceToObstacle = Vector3.Distance(position, obstacle.transform.position);
        if (distanceToObstacle < obstacle.bounds.extents.magnitude)
        {
            obstaclePenalty += 1.0f / (distanceToObstacle + 0.1f); // Avoid division by zero
        }
    }

    return pathLength + obstaclePenalty * 10.0f; // Increase obstacle penalty
}

void UpdateBestPath()
{
    Beetle bestBeetle = beetles.OrderBy(b => CalculateFitness(b.Position)).First();
    pathNodes.Clear();
    Vector3 currentPosition = startPosition;
    pathNodes.Add(currentPosition);

    for (int i = 0; i < maxIterations / 10; i++) // Simplify path points for visualization
    {
        Vector3 direction = (CalculateFitness(bestBeetle.AntennaeRight) > CalculateFitness(bestBeetle.AntennaeLeft))
            ? (bestBeetle.AntennaeRight - bestBeetle.Position).normalized
            : (bestBeetle.AntennaeLeft - bestBeetle.Position).normalized;
        currentPosition += direction * bestBeetle.StepSize;
        pathNodes.Add(currentPosition);

        // Update beetle position for visualization only (does not affect the algorithm)
        bestBeetle.Position = currentPosition;
        bestBeetle.AntennaeLeft = currentPosition + direction * bestBeetle.AntennaeDistance / 2;
        bestBeetle.AntennaeRight = currentPosition - direction * bestBeetle.AntennaeDistance / 2;
    }

    pathNodes.Add(endPosition);
}


    void VisualizePath()
    {
        // 清空之前的路径节点
        foreach (var node in pathNodes)
        {
            GameObject pathNode = GameObject.Find("PathNode_" + node.ToString().Replace(".", "_"));
            if (pathNode != null)
            {
                Destroy(pathNode);
            }
        }

        pathNodes.Clear();

        // 创建新的路径节点
        for (int i = 0; i < beetles[0].Path.Count - 1; i++)
        {
            Vector3 start = beetles[0].Path[i];
            Vector3 end = beetles[0].Path[i + 1];

            GameObject line = new GameObject("PathLine_" + i, typeof(LineRenderer));
            LineRenderer lineRenderer = line.GetComponent<LineRenderer>();
            lineRenderer.material = new Material(Shader.Find("Standard"));
            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, end);
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.1f;
        }

        // 可视化最终路径（简化后的路径点）
        for (int i = 0; i < pathNodes.Count - 1; i++)
        {
            Vector3 start = pathNodes[i];
            Vector3 end = pathNodes[i + 1];

            GameObject finalPathLine = new GameObject("FinalPathLine_" + i, typeof(LineRenderer));
            LineRenderer finalLineRenderer = finalPathLine.GetComponent<LineRenderer>();
            finalLineRenderer.material = new Material(Shader.Find("Standard"));
            finalLineRenderer.SetPosition(0, start);
            finalLineRenderer.SetPosition(1, end);
            finalLineRenderer.startWidth = 0.5f;
            finalLineRenderer.endWidth = 0.5f;
            finalLineRenderer.color = Color.red;
        }
    }

    Vector3 RandomPositionInBounds(Vector3 min, Vector3 max)
    {
        return new Vector3(
            Random.Range(min.x, max.x),
            Random.Range(min.y, max.y),
            Random.Range(min.z, max.z)
        );
    }

    // 天牛类定义
    private class Beetle
    {
        public Vector3 Position;
        public Vector3 AntennaeLeft;
        public Vector3 AntennaeRight;
        public float StepSize;
        public float AntennaeDistance;

        // 路径（仅用于可视化，不实际参与算法）
        public List<Vector3> Path = new List<Vector3>();
    }
}

















































































