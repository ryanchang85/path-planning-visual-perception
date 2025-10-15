
public class FitnessFunction
{
    public int GridSize { get; set; }
    public int[,] ObstacleGrid { get; set; }
    public int[,] PathGrid { get; set; }

    // Constructor
    public FitnessFunction(int gridSize, int[,] obstacleGrid)
    {
        GridSize = gridSize;
        ObstacleGrid = obstacleGrid;
        PathGrid = new int[gridSize, gridSize];
        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                PathGrid[i, j] = -1;
            }
        }
    }

    public double CalculateFitness(List<Vector2Int> path)
    {
        double pathLength = 0; // Path length
        int obstacleCount = 0; // Number of obstacles in the path
        double smoothness = 0; // Path smoothness (simplified as the number of path turning points here)

        foreach (var point in path)
        {
            PathGrid[point.x, point.y] = path.IndexOf(point);
        }

        for (int i = 0; i < path.Count - 1; i++)
        {
            Vector2Int start = path[i];
            Vector2Int end = path[i + 1];
            pathLength += Vector2Int.Distance(start, end);

            if (ObstacleGrid[end.x, end.y] == 1)
            {
                obstacleCount++;
            }
        }

        smoothness = path.Count - 1 - (path.Count > 2 ? (IsStraight(path[0], path[1], path[2]) ? 1 : 0) : 0); // Subtract straight segments
        foreach (var point in path.Skip(2)) // Check from the third point onwards
        {
            if (!IsStraight(path[path.IndexOf(point) - 2], point, path[path.IndexOf(point) + 1]))
            {
                smoothness++;
            }
        }
        double fitness = 1 / (pathLength + obstacleCount * 10 + smoothness * 0.1); // Weights can be adjusted
        return fitness;
    }

    private bool IsStraight(Vector2Int a, Vector2Int b, Vector2Int c)
    {
        return (b.x - a.x) * (c.y - a.y) == (b.y - a.y) * (c.x - a.x);
    }
}







































































