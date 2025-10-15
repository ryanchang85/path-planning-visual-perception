using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

namespace ACSPathfinding
{
    [RequireComponent(typeof(LineRenderer))]
    public class ACSManager : MonoBehaviour
    {
        [Header("算法参数")]
        public ACSParameters parameters = new ACSParameters();
        
        [Header("环境设置")]
        public LayerMask obstacleLayer;
        public Vector3 gridSize = new Vector3(50, 20, 50);
        public float nodeSize = 1f;
        public bool autoUpdateGrid = true;
        
        [Header("路径点设置")]
        public Vector3 startPoint = new Vector3(0, 1, -10);
        public Vector3 targetPoint = new Vector3(0, 1, 10);
        
        [Header("可视化设置")]
        public bool visualizeGrid = false;
        public bool visualizeAllAnts = false;
        public bool visualizePheromones = false;
        public float visualizationDuration = 10f;
        public Color startColor = Color.yellow;
        public Color targetColor = Color.red;
        public Color obstacleColor = Color.black;
        public Color nodeColor = new Color(0.5f, 0.5f, 0.5f, 0.3f);
        public Color pathColor = Color.green;
        public Color antPathColor = new Color(0.7f, 0.7f, 0.7f, 0.5f);
        public float pathWidth = 0.1f;
        
        [Header("调试设置")]
        public bool drawGizmos = true;
        public bool logPerformance = false;
        
        // 核心数据结构
        private ACSNode[,,] grid;
        private List<ACSAnt> ants;
        private ACSNode startNode;
        private ACSNode targetNode;
        private List<ACSNode> bestPathNodes;
        private List<Vector3> bestPath;
        private float bestPathLength = float.MaxValue;
        
        // 网格尺寸
        private int gridSizeX;
        private int gridSizeY;
        private int gridSizeZ;
        
        // 可视化组件
        private LineRenderer bestPathRenderer;
        private List<LineRenderer> antRenderers = new List<LineRenderer>();
        private List<GameObject> nodeVisualizations = new List<GameObject>();
        
        // 算法状态
        private bool isRunning = false;
        private int currentIteration = 0;
        private float lastCompletionTime = 0;
        
        // 性能统计
        private float totalCalculationTime = 0;
        private int totalIterationsCompleted = 0;
        
        public event Action<int> OnIterationUpdated;
        public event Action<List<Vector3>> OnPathFound;

        private void Awake()
        {
            bestPathRenderer = GetComponent<LineRenderer>();
            bestPathRenderer.enabled = false;
            bestPathRenderer.widthMultiplier = pathWidth;
            bestPathRenderer.positionCount = 0;
            
            // 初始化网格
            InitializeGrid();
        }

        private void Start()
        {
            // 设置起始点和目标点
            SetStartPoint(startPoint);
            SetTargetPoint(targetPoint);
        }

        private void Update()
        {
            // 自动更新网格（如果启用）
            if (autoUpdateGrid && (Input.GetKeyDown(KeyCode.G) || Input.GetMouseButtonDown(2)))
            {
                InitializeGrid();
                Debug.Log("Grid updated");
            }
        }

        private void OnDrawGizmos()
        {
            if (!drawGizmos || grid == null) return;
            
            // 绘制网格边界
            Gizmos.DrawWireCube(transform.position, gridSize);
            
            // 绘制起始点和目标点
            if (startNode != null)
            {
                Gizmos.color = startColor;
                Gizmos.DrawSphere(startNode.WorldPosition, nodeSize * 0.5f);
            }
            
            if (targetNode != null)
            {
                Gizmos.color = targetColor;
                Gizmos.DrawSphere(targetNode.WorldPosition, nodeSize * 0.5f);
            }
            
            // 绘制最佳路径
            if (bestPath != null && bestPath.Count > 1)
            {
                Gizmos.color = pathColor;
                for (int i = 0; i < bestPath.Count - 1; i++)
                {
                    Gizmos.DrawLine(bestPath[i], bestPath[i + 1]);
                }
            }
        }

        /// <summary>
        /// 初始化导航网格
        /// </summary>
        public void InitializeGrid()
        {
            // 清除之前的可视化
            ClearVisualizations();
            
            // 计算网格尺寸
            gridSizeX = Mathf.RoundToInt(gridSize.x / nodeSize);
            gridSizeY = Mathf.RoundToInt(gridSize.y / nodeSize);
            gridSizeZ = Mathf.RoundToInt(gridSize.z / nodeSize);
            
            // 创建网格
            grid = new ACSNode[gridSizeX, gridSizeY, gridSizeZ];
            
            // 计算网格原点（以当前物体为中心）
            Vector3 gridOrigin = transform.position - new Vector3(
                gridSize.x / 2, 
                gridSize.y / 2, 
                gridSize.z / 2
            );
            
            // 填充网格
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        // 计算世界位置
                        Vector3 worldPosition = gridOrigin + new Vector3(
                            x * nodeSize + nodeSize / 2,
                            y * nodeSize + nodeSize / 2,
                            z * nodeSize + nodeSize / 2
                        );
                        
                        // 检查是否为障碍物
                        bool isObstacle = Physics.CheckSphere(
                            worldPosition, 
                            nodeSize / 2 - 0.05f, 
                            obstacleLayer
                        );
                        
                        // 创建节点
                        grid[x, y, z] = new ACSNode(worldPosition, x, y, z, isObstacle);
                        
                        // 初始化信息素
                        grid[x, y, z].Pheromone = parameters.initialPheromone;
                    }
                }
            }
            
            // 更新起始点和目标点
            SetStartPoint(startPoint);
            SetTargetPoint(targetPoint);
            
            // 可视化网格
            if (visualizeGrid)
            {
                VisualizeGrid();
            }
            
            // 重置最佳路径
            bestPathNodes = new List<ACSNode>();
            bestPath = new List<Vector3>();
            bestPathLength = float.MaxValue;
            UpdateBestPathRenderer();
        }

        /// <summary>
        /// 设置起始点
        /// </summary>
        public void SetStartPoint(Vector3 worldPosition)
        {
            startPoint = worldPosition;
            startNode = GetNodeFromWorldPosition(worldPosition);
            
            // 确保起始点不是障碍物
            if (startNode != null && startNode.IsObstacle)
            {
                Debug.LogWarning("Start point is inside an obstacle! Adjusting position...");
                startNode = FindNearestValidNode(worldPosition);
                if (startNode != null)
                {
                    startPoint = startNode.WorldPosition;
                }
                else
                {
                    Debug.LogError("No valid start point found!");
                }
            }
            
            UpdateNodeVisualizations();
        }

        /// <summary>
        /// 设置目标点
        /// </summary>
        public void SetTargetPoint(Vector3 worldPosition)
        {
            targetPoint = worldPosition;
            targetNode = GetNodeFromWorldPosition(worldPosition);
            
            // 确保目标点不是障碍物
            if (targetNode != null && targetNode.IsObstacle)
            {
                Debug.LogWarning("Target point is inside an obstacle! Adjusting position...");
                targetNode = FindNearestValidNode(worldPosition);
                if (targetNode != null)
                {
                    targetPoint = targetNode.WorldPosition;
                }
                else
                {
                    Debug.LogError("No valid target point found!");
                }
            }
            
            UpdateNodeVisualizations();
            UpdateHeuristicValues();
        }

        /// <summary>
        /// 从世界位置获取对应的网格节点
        /// </summary>
        public ACSNode GetNodeFromWorldPosition(Vector3 worldPosition)
        {
            if (grid == null) return null;
            
            // 计算网格原点
            Vector3 gridOrigin = transform.position - new Vector3(
                gridSize.x / 2, 
                gridSize.y / 2, 
                gridSize.z / 2
            );
            
            // 计算相对于网格原点的位置
            Vector3 localPosition = worldPosition - gridOrigin;
            
            // 计算网格坐标
            float xPercent = Mathf.Clamp01(localPosition.x / gridSize.x);
            float yPercent = Mathf.Clamp01(localPosition.y / gridSize.y);
            float zPercent = Mathf.Clamp01(localPosition.z / gridSize.z);
            
            int x = Mathf.RoundToInt((gridSizeX - 1) * xPercent);
            int y = Mathf.RoundToInt((gridSizeY - 1) * yPercent);
            int z = Mathf.RoundToInt((gridSizeZ - 1) * zPercent);
            
            return grid[x, y, z];
        }

        /// <summary>
        /// 寻找离指定位置最近的有效节点（非障碍物）
        /// </summary>
        private ACSNode FindNearestValidNode(Vector3 position)
        {
            if (grid == null) return null;
            
            ACSNode closestNode = null;
            float closestDistance = float.MaxValue;
            
            // 在一定范围内搜索
            int searchRange = Mathf.RoundToInt(5 / nodeSize);
            
            ACSNode centerNode = GetNodeFromWorldPosition(position);
            if (centerNode == null) return null;
            
            // 扩大搜索范围直到找到有效节点
            for (int range = 0; range <= searchRange; range++)
            {
                for (int x = -range; x <= range; x++)
                {
                    for (int y = -range; y <= range; y++)
                    {
                        for (int z = -range; z <= range; z++)
                        {
                            // 只检查当前范围内的外层节点
                            if (Mathf.Abs(x) != range && Mathf.Abs(y) != range && Mathf.Abs(z) != range)
                                continue;
                                
                            int checkX = Mathf.Clamp(centerNode.X + x, 0, gridSizeX - 1);
                            int checkY = Mathf.Clamp(centerNode.Y + y, 0, gridSizeY - 1);
                            int checkZ = Mathf.Clamp(centerNode.Z + z, 0, gridSizeZ - 1);
                            
                            ACSNode node = grid[checkX, checkY, checkZ];
                            if (!node.IsObstacle)
                            {
                                float distance = Vector3.Distance(node.WorldPosition, position);
                                if (distance < closestDistance)
                                {
                                    closestDistance = distance;
                                    closestNode = node;
                                    return closestNode; // 找到即返回最近的
                                }
                            }
                        }
                    }
                }
            }
            
            return closestNode;
        }

        /// <summary>
        /// 更新所有节点的启发值
        /// </summary>
        private void UpdateHeuristicValues()
        {
            if (grid == null || targetNode == null) return;
            
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        ACSNode node = grid[x, y, z];
                        if (!node.IsObstacle)
                        {
                            // 计算到目标的距离作为启发值
                            float distanceToTarget = Vector3.Distance(node.WorldPosition, targetNode.WorldPosition);
                            
                            // 避免除以零
                            if (distanceToTarget < 0.001f)
                            {
                                node.Heuristic = float.MaxValue;
                            }
                            else
                            {
                                // 启发值是距离的倒数（距离越近，启发值越大）
                                node.Heuristic = 1 / distanceToTarget;
                                
                                // 添加高度惩罚（可选）
                                if (parameters.heightWeight > 0)
                                {
                                    float heightDifference = Mathf.Abs(node.WorldPosition.y - targetNode.WorldPosition.y);
                                    node.Heuristic *= Mathf.Exp(-parameters.heightWeight * heightDifference);
                                }
                            }
                        }
                        else
                        {
                            node.Heuristic = 0;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 运行ACS算法
        /// </summary>
        public IEnumerator RunACS(Action<List<Vector3>> onComplete)
        {
            // 验证起始点和目标点
            if (startNode == null || targetNode == null)
            {
                Debug.LogError("Start or target node is not set!");
                onComplete?.Invoke(null);
                yield break;
            }
            
            if (startNode == targetNode)
            {
                Debug.Log("Start and target nodes are the same!");
                List<Vector3> trivialPath = new List<Vector3> { startNode.WorldPosition };
                onComplete?.Invoke(trivialPath);
                OnPathFound?.Invoke(trivialPath);
                yield break;
            }
            
            // 初始化算法状态
            isRunning = true;
            currentIteration = 0;
            bestPathNodes = new List<ACSNode>();
            bestPath = new List<Vector3>();
            bestPathLength = float.MaxValue;
            totalCalculationTime = 0;
            totalIterationsCompleted = 0;
            
            // 初始化蚂蚁群
            InitializeAnts();
            
            // 记录算法开始时间
            float algorithmStartTime = Time.realtimeSinceStartup;
            
            // 主迭代循环
            while (currentIteration < parameters.maxIterations && isRunning)
            {
                // 记录迭代开始时间
                float iterationStartTime = Time.realtimeSinceStartup;
                
                // 重置所有蚂蚁
                ResetAnts();
                
                // 所有蚂蚁构建路径
                BuildAntPaths();
                
                // 更新最佳路径
                UpdateBestPath();
                
                // 信息素蒸发（全局更新的一部分）
                EvaporatePheromones();
                
                // 只有最优蚂蚁进行信息素沉积
                DepositPheromonesByBestAnt();
                
                // 更新可视化
                VisualizeAntPaths();
                UpdateBestPathRenderer();
                
                // 更新迭代计数
                currentIteration++;
                totalIterationsCompleted++;
                OnIterationUpdated?.Invoke(currentIteration);
                
                // 记录迭代时间
                float iterationTime = Time.realtimeSinceStartup - iterationStartTime;
                totalCalculationTime += iterationTime;
                
                // 输出性能信息
                if (logPerformance && currentIteration % 10 == 0)
                {
                    Debug.Log($"Iteration {currentIteration}: Time={iterationTime:F4}s, Avg={totalCalculationTime/totalIterationsCompleted:F4}s");
                }
                
                // 每N次迭代才等待一帧，提高计算速度
                if (currentIteration % parameters.iterationsPerFrame == 0)
                {
                    yield return null;
                }
            }
            
            // 记录算法完成时间
            lastCompletionTime = Time.realtimeSinceStartup - algorithmStartTime;
            Debug.Log($"ACS completed in {lastCompletionTime:F2}s after {currentIteration} iterations");
            
            // 通知完成
            isRunning = false;
            onComplete?.Invoke(bestPath);
            OnPathFound?.Invoke(bestPath);
        }

        /// <summary>
        /// 初始化蚂蚁群
        /// </summary>
        private void InitializeAnts()
        {
            ants = new List<ACSAnt>();
            
            // 清除之前的蚂蚁渲染器
            foreach (var renderer in antRenderers)
            {
                Destroy(renderer.gameObject);
            }
            antRenderers.Clear();
            
            // 创建新蚂蚁
            for (int i = 0; i < parameters.antCount; i++)
            {
                ants.Add(new ACSAnt(startNode, targetNode, parameters));
                
                // 创建蚂蚁路径渲染器
                if (visualizeAllAnts)
                {
                    GameObject antPathObj = new GameObject($"AntPath_{i}");
                    antPathObj.transform.parent = transform;
                    LineRenderer lr = antPathObj.AddComponent<LineRenderer>();
                    lr.widthMultiplier = pathWidth * 0.5f;
                    lr.material = new Material(Shader.Find("Unlit/Color"));
                    lr.material.color = antPathColor;
                    lr.enabled = false;
                    antRenderers.Add(lr);
                }
            }
        }

        /// <summary>
        /// 重置所有蚂蚁
        /// </summary>
        private void ResetAnts()
        {
            foreach (var ant in ants)
            {
                ant.Reset(startNode);
            }
        }

        /// <summary>
        /// 所有蚂蚁构建路径
        /// </summary>
        private void BuildAntPaths()
        {
            foreach (var ant in ants)
            {
                // 蚂蚁构建路径直到到达目标或步数上限
                int maxSteps = gridSizeX * gridSizeY * gridSizeZ; // 防止无限循环
                int steps = 0;
                
                while (!ant.ReachedTarget && steps < maxSteps)
                {
                    // 获取当前节点的邻居
                    List<ACSNode> neighbors = GetValidNeighbors(ant.CurrentNode);
                    
                    if (neighbors.Count == 0)
                    {
                        // 没有可用邻居，蚂蚁被困
                        break;
                    }
                    
                    // 蚂蚁选择下一个节点
                    ACSNode nextNode = ant.SelectNextNode(neighbors);
                    
                    if (nextNode == null)
                    {
                        // 无法选择下一个节点
                        break;
                    }
                    
                    // 移动到下一个节点
                    ant.MoveToNextNode(nextNode);
                    
                    // 局部信息素更新
                    if (parameters.useLocalPheromoneUpdate)
                    {
                        UpdatePheromoneLocally(ant.PreviousNode, nextNode);
                    }
                    
                    steps++;
                }
            }
        }

        /// <summary>
        /// 获取节点的有效邻居（非障碍物且不在禁忌表中）
        /// </summary>
        private List<ACSNode> GetValidNeighbors(ACSNode node)
        {
            List<ACSNode> neighbors = new List<ACSNode>();
            
            // 检查26个方向的邻居（3D网格）
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    for (int z = -1; z <= 1; z++)
                    {
                        // 跳过自身
                        if (x == 0 && y == 0 && z == 0)
                            continue;
                            
                        int checkX = node.X + x;
                        int checkY = node.Y + y;
                        int checkZ = node.Z + z;
                        
                        // 检查是否在网格范围内
                        if (checkX >= 0 && checkX < gridSizeX &&
                            checkY >= 0 && checkY < gridSizeY &&
                            checkZ >= 0 && checkZ < gridSizeZ)
                        {
                            ACSNode neighbor = grid[checkX, checkY, checkZ];
                            
                            // 检查是否为障碍物
                            if (!neighbor.IsObstacle)
                            {
                                // 检查直线是否与障碍物相交（防止穿墙）
                                if (parameters.checkLineOfSight && 
                                    Physics.Linecast(node.WorldPosition, neighbor.WorldPosition, obstacleLayer))
                                {
                                    continue;
                                }
                                
                                neighbors.Add(neighbor);
                            }
                        }
                    }
                }
            }
            
            return neighbors;
        }

        /// <summary>
        /// 局部信息素更新
        /// </summary>
        private void UpdatePheromoneLocally(ACSNode fromNode, ACSNode toNode)
        {
            if (fromNode == null || toNode == null) return;
            
            // 局部信息素蒸发
            float newPheromone = (1 - parameters.rho) * fromNode.Pheromone + parameters.rho * parameters.initialPheromone;
            fromNode.Pheromone = newPheromone;
        }

        /// <summary>
        /// 信息素蒸发
        /// </summary>
        private void EvaporatePheromones()
        {
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        ACSNode node = grid[x, y, z];
                        if (!node.IsObstacle)
                        {
                            // 信息素蒸发
                            node.Pheromone *= (1 - parameters.rho);
                            
                            // 确保信息素不会低于初始值
                            if (node.Pheromone < parameters.initialPheromone)
                            {
                                node.Pheromone = parameters.initialPheromone;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 由最佳蚂蚁进行信息素沉积
        /// </summary>
        private void DepositPheromonesByBestAnt()
        {
            // 找到本次迭代的最佳蚂蚁
            ACSAnt bestAnt = FindBestAnt();
            if (bestAnt == null || !bestAnt.ReachedTarget || bestAnt.Path.Count < 2)
                return;
                
            // 计算信息素增量（与路径长度成反比）
            float deltaTau = parameters.Q / bestAnt.PathLength;
            
            // 沿最佳路径沉积信息素
            for (int i = 0; i < bestAnt.Path.Count - 1; i++)
            {
                ACSNode fromNode = bestAnt.Path[i];
                ACSNode toNode = bestAnt.Path[i + 1];
                
                // 增加信息素
                fromNode.Pheromone += deltaTau;
                
                // 确保信息素不会超过最大值
                if (fromNode.Pheromone > parameters.maxPheromone)
                {
                    fromNode.Pheromone = parameters.maxPheromone;
                }
            }
            
            // 如果启用了全局最优更新，也让全局最优蚂蚁沉积信息素
            if (parameters.useGlobalBestUpdate && bestPathNodes.Count > 1)
            {
                float globalDeltaTau = parameters.Q / bestPathLength;
                
                for (int i = 0; i < bestPathNodes.Count - 1; i++)
                {
                    ACSNode fromNode = bestPathNodes[i];
                    ACSNode toNode = bestPathNodes[i + 1];
                    
                    fromNode.Pheromone += globalDeltaTau * 0.5f; // 全局最优的权重可以低一些
                    
                    if (fromNode.Pheromone > parameters.maxPheromone)
                    {
                        fromNode.Pheromone = parameters.maxPheromone;
                    }
                }
            }
        }

        /// <summary>
        /// 找到当前迭代中最好的蚂蚁
        /// </summary>
        private ACSAnt FindBestAnt()
        {
            ACSAnt bestAnt = null;
            float shortestPath = float.MaxValue;
            
            foreach (var ant in ants)
            {
                if (ant.ReachedTarget && ant.PathLength < shortestPath)
                {
                    shortestPath = ant.PathLength;
                    bestAnt = ant;
                }
            }
            
            return bestAnt;
        }

        /// <summary>
        /// 更新最佳路径
        /// </summary>
        private void UpdateBestPath()
        {
            ACSAnt bestAnt = FindBestAnt();
            if (bestAnt != null && bestAnt.ReachedTarget && bestAnt.PathLength < bestPathLength)
            {
                bestPathLength = bestAnt.PathLength;
                bestPathNodes = new List<ACSNode>(bestAnt.Path);
                
                // 转换为世界位置
                bestPath = new List<Vector3>();
                foreach (var node in bestPathNodes)
                {
                    bestPath.Add(node.WorldPosition);
                }
            }
        }

        /// <summary>
        /// 停止ACS算法
        /// </summary>
        public void StopACS()
        {
            isRunning = false;
        }

        /// <summary>
        /// 重置ACS算法
        /// </summary>
        public void ResetACS()
        {
            isRunning = false;
            currentIteration = 0;
            
            // 重置信息素
            ResetPheromones();
            
            // 重置最佳路径
            bestPathNodes = new List<ACSNode>();
            bestPath = new List<Vector3>();
            bestPathLength = float.MaxValue;
            UpdateBestPathRenderer();
            
            // 清除蚂蚁路径可视化
            foreach (var renderer in antRenderers)
            {
                if (renderer != null)
                {
                    renderer.enabled = false;
                    renderer.positionCount = 0;
                }
            }
            
            OnIterationUpdated?.Invoke(0);
        }

        /// <summary>
        /// 重置所有信息素
        /// </summary>
        public void ResetPheromones()
        {
            if (grid == null) return;
            
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        if (!grid[x, y, z].IsObstacle)
                        {
                            grid[x, y, z].Pheromone = parameters.initialPheromone;
                        }
                    }
                }
            }
        }

        #region 可视化方法

        /// <summary>
        /// 可视化网格
        /// </summary>
        private void VisualizeGrid()
        {
            ClearNodeVisualizations();
            
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        ACSNode node = grid[x, y, z];
                        
                        // 只可视化关键节点或按间隔可视化以提高性能
                        if ((x % parameters.visualizationSkip + 
                             y % parameters.visualizationSkip + 
                             z % parameters.visualizationSkip) > 0 && 
                             !node.IsObstacle && 
                             node != startNode && 
                             node != targetNode)
                        {
                            continue;
                        }
                        
                        GameObject nodeObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        nodeObj.transform.position = node.WorldPosition;
                        nodeObj.transform.localScale = Vector3.one * nodeSize * 0.9f;
                        nodeObj.transform.parent = transform;
                        nodeObj.name = $"Node_{x}_{y}_{z}";
                        
                        // 设置节点颜色
                        Renderer renderer = nodeObj.GetComponent<Renderer>();
                        renderer.material = new Material(Shader.Find("Unlit/Color"));
                        
                        if (node.IsObstacle)
                        {
                            renderer.material.color = obstacleColor;
                        }
                        else if (node == startNode)
                        {
                            renderer.material.color = startColor;
                        }
                        else if (node == targetNode)
                        {
                            renderer.material.color = targetColor;
                        }
                        else if (visualizePheromones)
                        {
                            // 基于信息素浓度显示颜色
                            float pheromoneRatio = Mathf.InverseLerp(
                                parameters.initialPheromone, 
                                parameters.maxPheromone, 
                                node.Pheromone
                            );
                            renderer.material.color = Color.Lerp(nodeColor, Color.blue, pheromoneRatio);
                        }
                        else
                        {
                            renderer.material.color = nodeColor;
                        }
                        
                        nodeVisualizations.Add(nodeObj);
                    }
                }
            }
            
            // 设置自动隐藏可视化
            if (visualizationDuration > 0)
            {
                StartCoroutine(HideVisualizationAfterDelay(visualizationDuration));
            }
        }

        /// <summary>
        /// 更新节点可视化（如起始点和目标点变化时）
        /// </summary>
        private void UpdateNodeVisualizations()
        {
            if (nodeVisualizations.Count == 0) return;
            
            foreach (var obj in nodeVisualizations)
            {
                if (obj == null) continue;
                
                ACSNode node = GetNodeFromWorldPosition(obj.transform.position);
                if (node == null) continue;
                
                Renderer renderer = obj.GetComponent<Renderer>();
                
                if (node == startNode)
                {
                    renderer.material.color = startColor;
                }
                else if (node == targetNode)
                {
                    renderer.material.color = targetColor;
                }
                else if (node.IsObstacle)
                {
                    renderer.material.color = obstacleColor;
                }
                else if (visualizePheromones)
                {
                    float pheromoneRatio = Mathf.InverseLerp(
                        parameters.initialPheromone, 
                        parameters.maxPheromone, 
                        node.Pheromone
                    );
                    renderer.material.color = Color.Lerp(nodeColor, Color.blue, pheromoneRatio);
                }
                else
                {
                    renderer.material.color = nodeColor;
                }
            }
        }

        /// <summary>
        /// 可视化蚂蚁路径
        /// </summary>
        private void VisualizeAntPaths()
        {
            if (!visualizeAllAnts || ants.Count != antRenderers.Count) return;
            
            for (int i = 0; i < ants.Count; i++)
            {
                var ant = ants[i];
                var renderer = antRenderers[i];
                
                if (ant.ReachedTarget && ant.Path.Count > 1)
                {
                    renderer.enabled = true;
                    renderer.positionCount = ant.Path.Count;
                    
                    Vector3[] positions = new Vector3[ant.Path.Count];
                    for (int j = 0; j < ant.Path.Count; j++)
                    {
                        positions[j] = ant.Path[j].WorldPosition;
                    }
                    
                    renderer.SetPositions(positions);
                }
                else
                {
                    renderer.enabled = false;
                }
            }
        }

        /// <summary>
        /// 更新最佳路径渲染器
        /// </summary>
        private void UpdateBestPathRenderer()
        {
            if (bestPath == null || bestPath.Count <= 1)
            {
                bestPathRenderer.enabled = false;
                return;
            }
            
            bestPathRenderer.enabled = true;
            bestPathRenderer.positionCount = bestPath.Count;
            bestPathRenderer.SetPositions(bestPath.ToArray());
            
            // 设置路径颜色
            bestPathRenderer.material = new Material(Shader.Find("Unlit/Color"));
            bestPathRenderer.material.color = pathColor;
        }

        /// <summary>
        /// 延迟后隐藏可视化
        /// </summary>
        private IEnumerator HideVisualizationAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            ClearNodeVisualizations();
        }

        /// <summary>
        /// 清除节点可视化
        /// </summary>
        private void ClearNodeVisualizations()
        {
            foreach (var obj in nodeVisualizations)
            {
                if (obj != null)
                {
                    Destroy(obj);
                }
            }
            nodeVisualizations.Clear();
        }

        /// <summary>
        /// 清除所有可视化
        /// </summary>
        private void ClearVisualizations()
        {
            ClearNodeVisualizations();
            
            foreach (var renderer in antRenderers)
            {
                if (renderer != null)
                {
                    Destroy(renderer.gameObject);
                }
            }
            antRenderers.Clear();
        }

        #endregion
    }
}
