using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathfindingAlgorithm : MonoBehaviour
{
    public int gridSize = 50; // 网格大小
    public float pheromoneDecay = 0.1f; // 信息素衰减系数
    public float evaporationRate = 0.5f; // 蒸发率
    public int numAnts = 20; // 蚂蚁数量
    public int maxIterations = 100; // 最大迭代次数
    public float alpha = 1.0f; // 信息素重要性系数
    public float beta = 5.0f; // 启发式信息重要性系数
    public float Q = 100.0f; // 信息素强度

    private Grid grid; // 网格对象
    private Ant[] ants; // 蚂蚁数组
    private float[,] pheromoneMatrix; // 信息素矩阵
    private Vector2Int[] bestPath; // 最优路径
    private float bestPathLength; // 最优路径长度

    private void Start()
    {
        InitializeGrid(); // 初始化网格
        InitializePheromoneMatrix(); // 初始化信息素矩阵
        InitializeAnts(); // 初始化蚂蚁

        StartCoroutine(RunAntColonyAlgorithm()); // 运行蚁群算法
    }

    private void InitializeGrid()
    {
        grid = new Grid(gridSize, gridSize);
        grid.GenerateGrid(); // 生成网格
    }

    private void InitializePheromoneMatrix()
    {
        pheromoneMatrix = new float[gridSize, gridSize];
        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                pheromoneMatrix[i, j] = 1.0f; // 初始信息素值设为1
            }
        }
    }

    private void InitializeAnts()
    {
        ants = new Ant[numAnts];
        for (int i = 0; i < numAnts; i++)
        {
            ants[i] = new Ant(grid, pheromoneMatrix, alpha, beta, Q);
        }
    }

    private IEnumerator RunAntColonyAlgorithm()
    {
        for (int iteration = 0; iteration < maxIterations; iteration++)
        {
            for (int i = 0; i < numAnts; i++)
            {
                ants[i].ResetPath(); // 重置路径
                ants[i].FindPath(); // 寻找路径
            }

            UpdatePheromoneMatrix(); // 更新信息素矩阵

            yield return new WaitForSeconds(0.1f); // 等待0.1秒以模拟时间流逝
        }

        DetermineBestPath(); // 确定最优路径
        VisualizePath(); // 可视化路径
    }

    private void UpdatePheromoneMatrix()
    {
        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                pheromoneMatrix[i, j] *= (1 - evaporationRate); // 蒸发

                foreach (var ant in ants)
                {
                    if (ant.GetPath().Contains(new Vector2Int(i, j)))
                    {
                        pheromoneMatrix[i, j] += ant.GetPheromoneDeposited(); // 沉积信息素
                    }
                }

                pheromoneMatrix[i, j] = Mathf.Max(pheromoneMatrix[i, j], 0.01f); // 避免信息素为0
            }
        }

        // 信息素衰减
        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                pheromoneMatrix[i, j] *= (1 - pheromoneDecay);
            }
        }
    }

    private void DetermineBestPath()
    {
        bestPathLength = float.MaxValue;
        foreach (var ant in ants)
        {
            var pathLength = CalculatePathLength(ant.GetPath());
            if (pathLength < bestPathLength)
            {
                bestPathLength = pathLength;
                bestPath = ant.GetPath();
            }
        }
    }

    private float CalculatePathLength(List<Vector2Int> path)
    {
        float length = 0;
        for (int i = 0; i < path.Count - 1; i++)
        {
            length += Vector2.Distance(new Vector2(path[i].x, path[i].y), new Vector2(path[i + 1].x, path[i + 1].y));
        }
        return length;
    }

    private void VisualizePath()
    {
        ClearPreviousDrawings(); // 清理之前的绘制
        VisualizePheromoneMatrix(); // 可视化信息素矩阵
        VisualizePathOnGrid(bestPath); // 可视化路径
    }

    private void ClearPreviousDrawings()
    {
        foreach (var cell in grid.GetCells())
        {
            cell.GetComponent<Renderer>().material.color = Color.black; // 将网格颜色重置为黑色
        }
    }

    private void VisualizePheromoneMatrix()
    {
        float maxPheromone = float.MinValue;
        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                if (pheromoneMatrix[i, j] > maxPheromone)
                {
                    maxPheromone = pheromoneMatrix[i, j];
                }
            }
        }

        for (int i = 0; i < gridSize; i++)
        {
            for (int j = 0; j < gridSize; j++)
            {
                var cell = grid.GetCell(i, j);
                float normalizedPheromone = pheromoneMatrix[i, j] / maxPheromone;
                cell.GetComponent<Renderer>().material.color = Color.Lerp(Color.black, Color.red, normalizedPheromone); // 根据信息素值设置网格颜色
            }
        }
    }

    private void VisualizePathOnGrid(Vector2Int[] path)
    {
        foreach (var position in path)
        {
            var cell = grid.GetCell(position.x, position.y);
            cell.GetComponent<Renderer>().material.color = Color.green; // 将路径上的网格颜色设置为绿色
        }
    }

    // 网格类
    public class Grid
    {
        private GameObject[,] gridCells;
        private int size;

        public Grid(int size, int cellSize)
        {
            this.size = size;
            gridCells = new GameObject[size, size];

            GameObject gridObject = new GameObject("Grid");
            gridObject.transform.SetParent(transform, false);

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    GameObject cell = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cell.transform.SetParent(gridObject.transform, false);
                    cell.transform.localPosition = new Vector3(i * cellSize, 0, j * cellSize);
                    cell.transform.localScale = new Vector3(cellSize, 0.1f, cellSize);
                    gridCells[i, j] = cell;
                }
            }
        }

        public void GenerateGrid()
        {
            // 可以在这里添加生成网格的逻辑，比如设置网格的边界、障碍物等
        }

        public GameObject GetCell(int x, int y)
        {
            return gridCells[x, y];
        }

        public GameObject[,] GetCells()
        {
            return gridCells;
        }
    }

}