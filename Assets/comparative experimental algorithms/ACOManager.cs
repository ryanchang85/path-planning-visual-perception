using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACO
{
    public class ACOManager : MonoBehaviour
    {
        [Header("ACO参数设置")]
        public ACOParameters parameters;
        
        [Header("环境设置")]
        public LayerMask obstacleLayer;
        public float nodeSize = 1f;
        public Vector3 gridSize = new Vector3(50, 10, 50);
        
        [Header("可视化设置")]
        public bool visualizeNodes = false;
        public bool visualizeBestPath = true;
        public Color nodeColor = Color.white;
        public Color obstacleColor = Color.red;
        public Color pathColor = Color.green;
        public float pathLineWidth = 0.1f;
        
        // 节点网格
        private Node[,,] nodeGrid;
        
        // 所有节点的列表
        private List<Node> allNodes = new List<Node>();
        
        // 蚂蚁群
        private Ant[] ants;
        
        // 最佳路径信息
        private List<Node> bestPath;
        private float bestPathLength = float.MaxValue;
        
        // 起始点和目标点
        private Node startNode;
        private Node targetNode;
        
        // 可视化相关
        private LineRenderer pathRenderer;
        
        private void Awake()
        {
            // 初始化路径渲染器
            pathRenderer = gameObject.AddComponent<LineRenderer>();
            pathRenderer.enabled = visualizeBestPath;
            pathRenderer.widthMultiplier = pathLineWidth;
            pathRenderer.material = new Material(Shader.Find("Unlit/Color"));
            pathRenderer.material.color = pathColor;
        }
        
        private void Start()
        {
            // 初始化网格
            InitializeGrid();
            
            // 初始化蚂蚁
            InitializeAnts();
        }
        
        // 初始化节点网格
        public void InitializeGrid()
        {
            // 计算网格尺寸
            int gridSizeX = Mathf.RoundToInt(gridSize.x / nodeSize);
            int gridSizeY = Mathf.RoundToInt(gridSize.y / nodeSize);
            int gridSizeZ = Mathf.RoundToInt(gridSize.z / nodeSize);
            
            nodeGrid = new Node[gridSizeX, gridSizeY, gridSizeZ];
            allNodes.Clear();
            
            // 网格的中心偏移
            Vector3 centerOffset = new Vector3(
                -gridSize.x / 2 + nodeSize / 2,
                -gridSize.y / 2 + nodeSize / 2,
                -gridSize.z / 2 + nodeSize / 2);
            
            // 创建网格节点
            for (int x = 0; x < gridSizeX; x++)
            {
                for (int y = 0; y < gridSizeY; y++)
                {
                    for (int z = 0; z < gridSizeZ; z++)
                    {
                        // 计算节点在世界空间中的位置
                        Vector3 worldPosition = new Vector3(
                            x * nodeSize, 
                            y * nodeSize, 
                            z * nodeSize) + transform.position + centerOffset;
                        
                        // 检查该位置是否有障碍物
                        bool isWalkable = !Physics.CheckBox(
                            worldPosition, 
                            Vector3.one * (nodeSize / 2 - 0.05f), 
                            Quaternion.identity, 
                            obstacleLayer);
                        
                        // 创建新节点
                        Node node = new Node(worldPosition, new Vector3Int(x, y, z), isWalkable);
                        nodeGrid[x, y, z] = node;
                        allNodes.Add(node);
                    }
                }
            }
            
            // 设置节点的邻居
            SetNodeNeighbors();
            
            // 初始化信息素
            ResetPheromones();
        }
        
        // 设置每个节点的邻居
        private void SetNodeNeighbors()
        {
            int gridSizeX = nodeGrid.GetLength(0);
            int gridSizeY = nodeGrid.GetLength(1);
            int gridSizeZ = nodeGrid.GetLength(2);
            
            // 定义26个可能的邻居方向（3D空间）
            Vector3Int[] directions = new Vector3Int[26];
            int index = 0;
            
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    for (int z = -1; z <= 1; z++)
                    {
                        if (x == 0 && y == 0 && z == 0)
                            continue; // 跳过自身
                            
                        directions[index++] = new Vector3Int(x, y, z);
                    }
                }
            }
            
            // 为每个节点找到所有有效邻居
            foreach (Node node in allNodes)
            {
                List<Node> neighbors = new List<Node>();
                
                foreach (Vector3Int dir in directions)
                {
                    int x = node.GridPosition.x + dir.x;
                    int y = node.GridPosition.y + dir.y;
                    int z = node.GridPosition.z + dir.z;
                    
                    // 检查是否在网格范围内
                    if (x >= 0 && x < gridSizeX && 
                        y >= 0 && y < gridSizeY && 
                        z >= 0 && z < gridSizeZ)
                    {
                        Node neighbor = nodeGrid[x, y, z];
                        if (neighbor.IsWalkable)
                        {
                            neighbors.Add(neighbor);
                        }
                    }
                }
                
                node.Neighbors = neighbors.ToArray();
            }
        }
        
        // 初始化蚂蚁
        private void InitializeAnts()
        {
            ants = new Ant[parameters.AntCount];
            for (int i = 0; i < parameters.AntCount; i++)
            {
                ants[i] = new Ant();
            }
        }
        
        // 重置所有信息素
        public void ResetPheromones()
        {
            foreach (Node node in allNodes)
            {
                node.ResetPheromone(parameters.InitialPheromone);
            }
        }
        
        // 设置起始点
        public void SetStartPoint(Vector3 worldPosition)
        {
            startNode = GetNodeFromWorldPosition(worldPosition);
            UpdateHeuristics();
        }
        
        // 设置目标点
        public void SetTargetPoint(Vector3 worldPosition)
        {
            targetNode = GetNodeFromWorldPosition(worldPosition);
            UpdateHeuristics();
        }
        
        // 从世界位置获取对应的节点
        public Node GetNodeFromWorldPosition(Vector3 worldPosition)
        {
            // 计算相对于网格中心的位置
            Vector3 localPosition = worldPosition - transform.position;
            
            // 计算网格坐标
            float x = (localPosition.x + gridSize.x / 2) / gridSize.x;
            float y = (localPosition.y + gridSize.y / 2) / gridSize.y;
            float z = (localPosition.z + gridSize.z / 2) / gridSize.z;
            
            // 限制在0-1范围内
            x = Mathf.Clamp01(x);
            y = Mathf.Clamp01(y);
            z = Mathf.Clamp01(z);
            
            // 转换为网格索引
            int gridX = Mathf.RoundToInt((nodeGrid.GetLength(0) - 1) * x);
            int gridY = Mathf.RoundToInt((nodeGrid.GetLength(1) - 1) * y);
            int gridZ = Mathf.RoundToInt((nodeGrid.GetLength(2) - 1) * z);
            
            return nodeGrid[gridX, gridY, gridZ];
        }
        
        // 更新所有节点的启发式信息
        private void UpdateHeuristics()
        {
            if (targetNode == null)
                return;
                
            foreach (Node node in allNodes)
            {
                node.UpdateHeuristic(targetNode, parameters);
            }
        }
        
        // 执行一次蚁群算法迭代
        public bool RunIteration()
        {
            if (startNode == null || targetNode == null || 
                !startNode.IsWalkable || !targetNode.IsWalkable)
            {
                Debug.LogError("起始点或目标点无效！");
                return false;
            }
            
            // 重置所有蚂蚁
            foreach (Ant ant in ants)
            {
                ant.Initialize(startNode);
            }
            
            // 让所有蚂蚁构建路径
            foreach (Ant ant in ants)
            {
                ant.BuildPath(parameters, targetNode);
            }
            
            // 蒸发信息素
            EvaporatePheromones();
            
            // 蚂蚁沉积信息素
            foreach (Ant ant in ants)
            {
                ant.DepositPheromone(parameters.Q);
            }
            
            // 更新最佳路径
            UpdateBestPath();
            
            // 可视化最佳路径
            VisualizeBestPath();
            
            return true;
        }
        
        // 执行完整的蚁群算法
        public IEnumerator RunACO(Action<List<Vector3>> onComplete)
        {
            bestPath = null;
            bestPathLength = float.MaxValue;
            
            for (int i = 0; i < parameters.MaxIterations; i++)
            {
                if (!RunIteration())
                    break;
                    
                // 每帧执行一次迭代，避免卡顿
                yield return null;
            }
            
            // 算法完成，返回最佳路径
            if (bestPath != null && onComplete != null)
            {
                List<Vector3> pathPositions = new List<Vector3>();
                foreach (Node node in bestPath)
                {
                    pathPositions.Add(node.Position);
                }
                onComplete(pathPositions);
            }
        }
        
        // 蒸发信息素
        private void EvaporatePheromones()
        {
            foreach (Node node in allNodes)
            {
                node.Pheromone *= (1 - parameters.Rho);
            }
        }
        
        // 更新最佳路径
        private void UpdateBestPath()
        {
            foreach (Ant ant in ants)
            {
                if (ant.PathValid && ant.PathLength < bestPathLength)
                {
                    bestPathLength = ant.PathLength;
                    bestPath = new List<Node>(ant.Path);
                }
            }
        }
        
        // 可视化最佳路径
        private void VisualizeBestPath()
        {
            if (bestPath == null || !visualizeBestPath)
            {
                pathRenderer.enabled = false;
                return;
            }
            
            pathRenderer.enabled = true;
            pathRenderer.positionCount = bestPath.Count;
            
            Vector3[] positions = new Vector3[bestPath.Count];
            for (int i = 0; i < bestPath.Count; i++)
            {
                positions[i] = bestPath[i].Position;
            }
            
            pathRenderer.SetPositions(positions);
        }
        
        // 绘制Gizmos以可视化节点和路径
        private void OnDrawGizmos()
        {
            // 绘制网格边界
            Gizmos.DrawWireCube(transform.position, gridSize);
            
            // 如果节点网格未初始化，直接返回
            if (nodeGrid == null || !visualizeNodes)
                return;
            
            // 绘制所有节点
            foreach (Node node in allNodes)
            {
                Gizmos.color = node.IsWalkable ? nodeColor : obstacleColor;
                
                // 对起始点和目标点使用特殊颜色
                if (node == startNode)
                    Gizmos.color = Color.blue;
                else if (node == targetNode)
                    Gizmos.color = Color.yellow;
                
                // 绘制节点
                Gizmos.DrawCube(node.Position, Vector3.one * (nodeSize - 0.1f));
            }
        }
    }
}
