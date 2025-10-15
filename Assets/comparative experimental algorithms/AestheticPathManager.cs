using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AestheticPathfinding
{
    public class AestheticPathManager : MonoBehaviour
    {
        [Header("环境设置")]
        public Terrain targetTerrain; // 地形引用
        public List<MeshFilter> buildingMeshFilters = new List<MeshFilter>(); // 建筑网格过滤器
        public List<Landmark> keyLandmarks = new List<Landmark>(); // 关键地标（优先可见的建筑）
        public Vector3 environmentCenter = Vector3.zero;
        public Vector3 environmentSize = new Vector3(200, 50, 200);
        public LayerMask obstacleLayer;
        public LayerMask buildingLayer;
        
        [Header("算法参数")]
        public AestheticPathParameters parameters = new AestheticPathParameters();
        
        [Header("可视化设置")]
        public bool visualizeCurvature = false;
        public bool visualizeVisibility = true;
        public bool visualizePath = true;
        public bool visualizeNodes = false;
        public Gradient curvatureGradient;
        public Gradient visibilityGradient;
        public Color pathColor = Color.cyan;
        public Color startPointColor = Color.green;
        public Color endPointColor = Color.red;
        public Color landmarkColor = Color.yellow;
        public float nodeGizmoSize = 0.3f;
        public float pathWidth = 0.2f;
        
        [Header("调试设置")]
        public bool drawDebugGizmos = false;
        public int debugSampleCount = 10;
        
        // 事件系统
        public event Action<int> OnProgressUpdated;
        public event Action<List<Vector3>> OnPathFound;
        public event Action<string> OnStatusChanged;
        
        // 核心数据结构
        private Dictionary<Vector3Int, AestheticPathNode> nodeGrid = new Dictionary<Vector3Int, AestheticPathNode>();
        private List<Vector3> finalPath;
        private Vector3 startPoint;
        private Vector3 endPoint;
        
        // 可见性分析缓存
        private Dictionary<Vector3Int, Dictionary<int, float>> visibilityCache = new Dictionary<Vector3Int, Dictionary<int, float>>();
        
        // 可视化组件
        private LineRenderer pathRenderer;
        private GameObject startMarker;
        private GameObject endMarker;
        private List<GameObject> landmarkMarkers = new List<GameObject>();
        
        // 状态控制
        private bool isProcessing = false;
        
        private void Awake()
        {
            InitializeVisualizationComponents();
        }
        
        private void Start()
        {
            // 设置默认起点和终点
            startPoint = environmentCenter - new Vector3(0, 0, environmentSize.z / 3);
            endPoint = environmentCenter + new Vector3(0, 0, environmentSize.z / 3);
            
            UpdateMarkers();
            CreateLandmarkMarkers();
            
            OnStatusChanged?.Invoke("系统就绪");
        }
        
        /// <summary>
        /// 初始化可视化组件
        /// </summary>
        private void InitializeVisualizationComponents()
        {
            // 路径渲染器
            pathRenderer = new GameObject("PathRenderer").AddComponent<LineRenderer>();
            pathRenderer.transform.parent = transform;
            pathRenderer.material = new Material(Shader.Find("Sprites/Default"));
            pathRenderer.material.color = pathColor;
            pathRenderer.widthMultiplier = pathWidth;
            pathRenderer.enabled = false;
            
            // 起点标记
            startMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            startMarker.name = "StartMarker";
            startMarker.transform.parent = transform;
            startMarker.transform.localScale = Vector3.one * 0.5f;
            startMarker.GetComponent<Renderer>().material.color = startPointColor;
            Destroy(startMarker.GetComponent<Collider>());
            
            // 终点标记
            endMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            endMarker.name = "EndMarker";
            endMarker.transform.parent = transform;
            endMarker.transform.localScale = Vector3.one * 0.5f;
            endMarker.GetComponent<Renderer>().material.color = endPointColor;
            Destroy(endMarker.GetComponent<Collider>());
        }
        
        /// <summary>
        /// 创建地标标记
        /// </summary>
        private void CreateLandmarkMarkers()
        {
            // 清除现有标记
            foreach (var marker in landmarkMarkers)
            {
                Destroy(marker);
            }
            landmarkMarkers.Clear();
            
            // 创建新标记
            foreach (var landmark in keyLandmarks)
            {
                if (landmark == null || landmark.landmarkObject == null) continue;
                
                GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                marker.name = $"LandmarkMarker_{landmark.landmarkObject.name}";
                marker.transform.parent = transform;
                marker.transform.position = landmark.landmarkObject.transform.position + Vector3.up * 0.5f;
                marker.transform.localScale = new Vector3(0.6f, 1f, 0.6f);
                marker.GetComponent<Renderer>().material.color = landmarkColor;
                Destroy(marker.GetComponent<Collider>());
                
                landmarkMarkers.Add(marker);
            }
        }
        
        /// <summary>
        /// 设置起点
        /// </summary>
        public void SetStartPoint(Vector3 point)
        {
            startPoint = ConstrainPointToEnvironment(point);
            SnapPointToSurface(ref startPoint);
            UpdateMarkers();
            OnStatusChanged?.Invoke("起点已设置");
        }
        
        /// <summary>
        /// 设置终点
        /// </summary>
        public void SetEndPoint(Vector3 point)
        {
            endPoint = ConstrainPointToEnvironment(point);
            SnapPointToSurface(ref endPoint);
            UpdateMarkers();
            OnStatusChanged?.Invoke("终点已设置");
        }
        
        /// <summary>
        /// 更新标记位置
        /// </summary>
        private void UpdateMarkers()
        {
            startMarker.transform.position = startPoint;
            endMarker.transform.position = endPoint;
        }
        
        /// <summary>
        /// 将点约束在环境范围内
        /// </summary>
        private Vector3 ConstrainPointToEnvironment(Vector3 point)
        {
            Vector3 halfSize = environmentSize / 2;
            return new Vector3(
                Mathf.Clamp(point.x, environmentCenter.x - halfSize.x, environmentCenter.x + halfSize.x),
                Mathf.Clamp(point.y, environmentCenter.y - halfSize.y, environmentCenter.y + halfSize.y),
                Mathf.Clamp(point.z, environmentCenter.z - halfSize.z, environmentCenter.z + halfSize.z)
            );
        }
        
        /// <summary>
        /// 将点吸附到表面
        /// </summary>
        private void SnapPointToSurface(ref Vector3 point)
        {
            // 尝试吸附到地形
            if (targetTerrain != null)
            {
                Vector3 terrainPoint = point;
                terrainPoint.y = targetTerrain.SampleHeight(point) + targetTerrain.transform.position.y;
                point = terrainPoint + Vector3.up * 0.1f;
                return;
            }
            
            // 尝试吸附到网格表面
            if (Physics.Raycast(point + Vector3.up * 10, Vector3.down, out RaycastHit hit, 20, obstacleLayer))
            {
                point = hit.point + Vector3.up * 0.1f;
            }
            else if (Physics.Raycast(point - Vector3.up * 10, Vector3.up, out hit, 20, obstacleLayer))
            {
                point = hit.point + Vector3.up * 0.1f;
            }
        }
        
        /// <summary>
        /// 开始路径规划
        /// </summary>
        public IEnumerator FindAestheticPath()
        {
            if (isProcessing) yield break;
            
            isProcessing = true;
            finalPath = null;
            pathRenderer.enabled = false;
            visibilityCache.Clear();
            
            OnStatusChanged?.Invoke("开始路径规划...");
            
            // 1. 初始化网格
            yield return StartCoroutine(InitializeNodeGrid());
            OnProgressUpdated?.Invoke(20);
            OnStatusChanged?.Invoke("网格初始化完成");
            yield return null;
            
            // 2. 计算高斯曲率
            yield return StartCoroutine(CalculateGaussianCurvatures());
            OnProgressUpdated?.Invoke(40);
            OnStatusChanged?.Invoke("曲率计算完成");
            yield return null;
            
            // 3. 计算建筑可见性
            yield return StartCoroutine(CalculateBuildingVisibility());
            OnProgressUpdated?.Invoke(70);
            OnStatusChanged?.Invoke("可见性分析完成");
            yield return null;
            
            // 4. 计算美学分数
            yield return StartCoroutine(CalculateAestheticScores());
            OnProgressUpdated?.Invoke(80);
            OnStatusChanged?.Invoke("美学评分完成");
            yield return null;
            
            // 5. 寻找最优路径
            FindOptimalPath();
            OnProgressUpdated?.Invoke(90);
            yield return null;
            
            // 6. 可视化路径
            VisualizePath();
            
            // 7. 触发路径找到事件
            OnPathFound?.Invoke(finalPath);
            OnProgressUpdated?.Invoke(100);
            OnStatusChanged?.Invoke(finalPath != null ? "路径规划完成" : "无法找到有效路径");
            
            isProcessing = false;
        }
        
        /// <summary>
        /// 初始化节点网格
        /// </summary>
        private IEnumerator InitializeNodeGrid()
        {
            nodeGrid.Clear();
            
            Vector3 start = environmentCenter - environmentSize / 2;
            Vector3 end = environmentCenter + environmentSize / 2;
            
            int stepsX = Mathf.RoundToInt(environmentSize.x / parameters.nodeDistance);
            int stepsZ = Mathf.RoundToInt(environmentSize.z / parameters.nodeDistance);
            
            for (int x = 0; x <= stepsX; x++)
            {
                for (int z = 0; z <= stepsZ; z++)
                {
                    // 计算节点世界位置
                    float posX = start.x + (x / (float)stepsX) * environmentSize.x;
                    float posZ = start.z + (z / (float)stepsZ) * environmentSize.z;
                    Vector3 position = new Vector3(posX, start.y, posZ);
                    
                    // 吸附到表面
                    SnapPointToSurface(ref position);
                    
                    // 检查是否为障碍物
                    bool isObstacle = Physics.CheckSphere(position, parameters.obstacleCheckRadius, obstacleLayer);
                    
                    // 创建节点
                    Vector3Int gridPos = new Vector3Int(x, 0, z);
                    nodeGrid[gridPos] = new AestheticPathNode
                    {
                        gridPosition = gridPos,
                        worldPosition = position,
                        isObstacle = isObstacle
                    };
                }
                
                // 每处理10列网格，让出一帧以避免卡顿
                if (x % 10 == 0)
                {
                    yield return null;
                }
            }
        }
        
        /// <summary>
        /// 计算高斯曲率
        /// </summary>
        private IEnumerator CalculateGaussianCurvatures()
        {
            int totalNodes = nodeGrid.Count;
            int processed = 0;
            
            foreach (var node in nodeGrid.Values)
            {
                if (node.isObstacle) continue;
                
                // 计算该点的高斯曲率
                node.gaussianCurvature = CalculatePointCurvature(node.worldPosition);
                
                processed++;
                if (processed % 50 == 0)
                {
                    yield return null;
                }
            }
        }
        
        /// <summary>
        /// 计算点的高斯曲率
        /// </summary>
        private float CalculatePointCurvature(Vector3 point)
        {
            // 如果有地形，使用地形数据计算
            if (targetTerrain != null)
            {
                return CalculateTerrainCurvature(point);
            }
            
            // 否则使用网格数据计算
            return CalculateMeshCurvature(point);
        }
        
        /// <summary>
        /// 计算地形上某点的高斯曲率
        /// </summary>
        private float CalculateTerrainCurvature(Vector3 point)
        {
            // 将世界坐标转换为地形局部坐标
            Vector3 terrainPoint = point - targetTerrain.transform.position;
            int resolution = targetTerrain.terrainData.heightmapResolution;
            float size = targetTerrain.terrainData.size.x;
            
            float x = Mathf.Clamp01(terrainPoint.x / size);
            float z = Mathf.Clamp01(terrainPoint.z / size);
            
            int xIndex = Mathf.RoundToInt(x * (resolution - 1));
            int zIndex = Mathf.RoundToInt(z * (resolution - 1));
            
            // 采样周围点的高度以计算曲率
            float[,] heights = targetTerrain.terrainData.GetHeights(
                Mathf.Max(0, xIndex - 1), 
                Mathf.Max(0, zIndex - 1), 
                3, 3
            );
            
            // 使用二阶导数近似计算高斯曲率
            if (heights.GetLength(0) >= 3 && heights.GetLength(1) >= 3)
            {
                float h00 = heights[0, 0];
                float h01 = heights[0, 1];
                float h02 = heights[0, 2];
                float h10 = heights[1, 0];
                float h11 = heights[1, 1];
                float h12 = heights[1, 2];
                float h20 = heights[2, 0];
                float h21 = heights[2, 1];
                float h22 = heights[2, 2];
                
                // 计算二阶导数
                float d2h_dx2 = h21 - 2 * h11 + h01;
                float d2h_dz2 = h12 - 2 * h11 + h10;
                float d2h_dxdz = 0.25f * ((h22 - h20) - (h02 - h00));
                
                // 高斯曲率近似
                float gaussianCurvature = (d2h_dx2 * d2h_dz2 - d2h_dxdz * d2h_dxdz) / 
                                         Mathf.Pow(1 + d2h_dx2 + d2h_dz2, 2);
                
                // 归一化曲率值
                return Mathf.Clamp(gaussianCurvature * 1000, -1, 1);
            }
            
            return 0;
        }
        
        /// <summary>
        /// 计算网格上某点的高斯曲率
        /// </summary>
        private float CalculateMeshCurvature(Vector3 point)
        {
            // 找到最近的三角形
            List<Vector3> nearbyNormals = new List<Vector3>();
            
            // 检查所有网格
            foreach (var meshFilter in buildingMeshFilters)
            {
                if (meshFilter == null || meshFilter.sharedMesh == null) continue;
                
                Mesh mesh = meshFilter.sharedMesh;
                Transform meshTransform = meshFilter.transform;
                
                // 射线检测找到最近的三角形
                if (Physics.Raycast(point + Vector3.up * 5, Vector3.down, out RaycastHit hit, 10, 
                                    1 << meshFilter.gameObject.layer))
                {
                    if (hit.collider.gameObject == meshFilter.gameObject)
                    {
                        // 收集周围三角形的法向量
                        CollectNeighborNormals(mesh, meshTransform, hit.triangleIndex, nearbyNormals, 2);
                    }
                }
            }
            
            // 如果找到足够的法向量，计算曲率
            if (nearbyNormals.Count >= 5)
            {
                // 使用法向量变化率近似曲率
                Vector3 averageNormal = Vector3.zero;
                foreach (var normal in nearbyNormals)
                {
                    averageNormal += normal;
                }
                averageNormal.Normalize();
                
                float curvature = 0;
                foreach (var normal in nearbyNormals)
                {
                    curvature += Vector3.Angle(averageNormal, normal);
                }
                curvature /= nearbyNormals.Count;
                
                // 归一化并映射到[-1, 1]范围
                return Mathf.Clamp((curvature - 30) / 30, -1, 1);
            }
            
            return 0;
        }
        
        /// <summary>
        /// 收集相邻三角形的法向量
        /// </summary>
        private void CollectNeighborNormals(Mesh mesh, Transform transform, int triangleIndex, 
                                           List<Vector3> normals, int depth)
        {
            if (depth <= 0) return;
            
            // 获取三角形的三个顶点
            int[] triangles = mesh.triangles;
            int v0 = triangles[triangleIndex * 3];
            int v1 = triangles[triangleIndex * 3 + 1];
            int v2 = triangles[triangleIndex * 3 + 2];
            
            // 获取三角形法向量（转换到世界空间）
            Vector3 normal = transform.TransformDirection(mesh.normals[v0] + 
                                                       mesh.normals[v1] + 
                                                       mesh.normals[v2]).normalized;
            
            if (!normals.Contains(normal))
            {
                normals.Add(normal);
            }
            
            // 查找共享边的三角形（相邻三角形）
            for (int i = 0; i < triangles.Length; i += 3)
            {
                if (i / 3 == triangleIndex) continue;
                
                int i0 = triangles[i];
                int i1 = triangles[i + 1];
                int i2 = triangles[i + 2];
                
                // 检查是否共享任何边
                bool sharesEdge = (i0 == v0 && i1 == v1) || (i0 == v1 && i1 == v0) ||
                                 (i1 == v1 && i2 == v2) || (i1 == v2 && i2 == v1) ||
                                 (i2 == v2 && i0 == v0) || (i2 == v0 && i0 == v2);
                
                if (sharesEdge)
                {
                    CollectNeighborNormals(mesh, transform, i / 3, normals, depth - 1);
                }
            }
        }
        
        /// <summary>
        /// 计算建筑可见性
        /// </summary>
        private IEnumerator CalculateBuildingVisibility()
        {
            if (keyLandmarks.Count == 0)
            {
                // 如果没有地标，直接返回
                yield break;
            }
            
            int totalNodes = nodeGrid.Count;
            int processed = 0;
            int landmarkCount = keyLandmarks.Count;
            
            foreach (var node in nodeGrid.Values)
            {
                if (node.isObstacle) continue;
                
                // 计算每个地标的可见性
                float totalVisibility = 0;
                float weightedVisibility = 0;
                float totalWeight = 0;
                
                for (int i = 0; i < keyLandmarks.Count; i++)
                {
                    var landmark = keyLandmarks[i];
                    if (landmark == null || landmark.landmarkObject == null) continue;
                    
                    // 获取地标位置（使用最高点）
                    Vector3 landmarkPosition = GetLandmarkHighestPoint(landmark);
                    
                    // 计算视线
                    bool isVisible = CheckVisibility(node.worldPosition + Vector3.up * parameters.viewerHeight, 
                                                   landmarkPosition, 
                                                   parameters.visibilityCheckResolution);
                    
                    // 计算距离衰减
                    float distance = Vector3.Distance(node.worldPosition, landmarkPosition);
                    float distanceFactor = Mathf.Clamp01(1 - (distance / parameters.maxVisibilityDistance));
                    
                    // 可见性分数（可见性 × 距离因子 × 地标权重）
                    float visibilityScore = (isVisible ? 1 : 0) * distanceFactor * landmark.importanceWeight;
                    
                    // 存储可见性信息
                    if (!visibilityCache.ContainsKey(node.gridPosition))
                    {
                        visibilityCache[node.gridPosition] = new Dictionary<int, float>();
                    }
                    visibilityCache[node.gridPosition][i] = visibilityScore;
                    
                    totalVisibility += isVisible ? 1 : 0;
                    weightedVisibility += visibilityScore;
                    totalWeight += landmark.importanceWeight;
                }
                
                // 计算平均可见性
                node.visibilityScore = totalWeight > 0 ? weightedVisibility / totalWeight : 0;
                
                processed++;
                if (processed % 20 == 0)
                {
                    yield return null;
                }
            }
        }
        
        /// <summary>
        /// 获取地标的最高点（用于可见性计算）
        /// </summary>
        private Vector3 GetLandmarkHighestPoint(Landmark landmark)
        {
            if (landmark.useSpecificPoint)
            {
                return landmark.viewPoint;
            }
            
            // 获取渲染器的边界
            Renderer renderer = landmark.landmarkObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                return landmark.landmarkObject.transform.TransformPoint(renderer.bounds.center + 
                                                                       Vector3.up * renderer.bounds.extents.y);
            }
            
            // 如果没有渲染器，使用对象位置
            return landmark.landmarkObject.transform.position + Vector3.up * 5; // 默认高度
        }
        
        /// <summary>
        /// 检查两点之间的可见性（考虑障碍物）
        /// </summary>
        private bool CheckVisibility(Vector3 fromPoint, Vector3 toPoint, int resolution)
        {
            // 射线检测直接可见性
            if (!Physics.Linecast(fromPoint, toPoint, obstacleLayer | buildingLayer))
            {
                return true;
            }
            
            // 如果直接不可见，使用多段检测提高准确性
            Vector3 direction = toPoint - fromPoint;
            float distance = direction.magnitude;
            direction.Normalize();
            
            // 分段检测
            for (int i = 1; i < resolution; i++)
            {
                float t = i / (float)resolution;
                Vector3 point = fromPoint + direction * distance * t;
                
                if (Physics.Linecast(fromPoint, point, obstacleLayer))
                {
                    return false;
                }
            }
            
            return !Physics.Linecast(fromPoint, toPoint, obstacleLayer);
        }
        
        /// <summary>
        /// 计算美学分数
        /// </summary>
        private IEnumerator CalculateAestheticScores()
        {
            // 首先归一化所有节点的曲率值
            NormalizeCurvatures();
            
            int totalNodes = nodeGrid.Count;
            int processed = 0;
            
            foreach (var node in nodeGrid.Values)
            {
                if (node.isObstacle) continue;
                
                // 1. 计算地形美学分数（基于高斯曲率）
                float terrainAesthetic = CalculateTerrainAestheticScore(node);
                
                // 2. 建筑可见性已经计算完成 (node.visibilityScore)
                
                // 3. 结合地形美学和建筑可见性
                node.aestheticScore = Mathf.Lerp(terrainAesthetic, node.visibilityScore, 
                                                parameters.visibilityWeight);
                
                // 4. 计算路径成本因子（美学分数越高，成本越低）
                node.pathCostFactor = 1 - (node.aestheticScore * parameters.aestheticInfluence);
                node.pathCostFactor = Mathf.Clamp(node.pathCostFactor, 
                                                parameters.minCostFactor, 
                                                parameters.maxCostFactor);
                
                processed++;
                if (processed % 50 == 0)
                {
                    yield return null;
                }
            }
        }
        
        /// <summary>
        /// 归一化所有节点的曲率值
        /// </summary>
        private void NormalizeCurvatures()
        {
            float minCurvature = float.MaxValue;
            float maxCurvature = float.MinValue;
            
            // 找到曲率的最小值和最大值
            foreach (var node in nodeGrid.Values)
            {
                if (node.isObstacle) continue;
                
                minCurvature = Mathf.Min(minCurvature, node.gaussianCurvature);
                maxCurvature = Mathf.Max(maxCurvature, node.gaussianCurvature);
            }
            
            // 归一化曲率到[0, 1]范围
            float range = maxCurvature - minCurvature;
            if (range < 0.001f) range = 0.001f;
            
            foreach (var node in nodeGrid.Values)
            {
                if (node.isObstacle) continue;
                
                node.normalizedCurvature = (node.gaussianCurvature - minCurvature) / range;
            }
        }
        
        /// <summary>
        /// 计算地形美学分数
        /// </summary>
        private float CalculateTerrainAestheticScore(AestheticPathNode node)
        {
            // 基于高斯曲率的地形美学评估
            // 曲率绝对值中等的区域通常更具美学价值（既不太平坦也不太陡峭）
            
            float absCurvature = Mathf.Abs(node.gaussianCurvature);
            
            // 使用正态分布曲线来评估理想的曲率值
            float optimalCurvature = parameters.optimalCurvature;
            float curvatureDeviation = parameters.curvatureDeviation;
            
            // 计算高斯分布值
            float terrainScore = Mathf.Exp(-Mathf.Pow(absCurvature - optimalCurvature, 2) / 
                                         (2 * Mathf.Pow(curvatureDeviation, 2)));
            
            // 考虑周围环境的变化
            float contextScore = CalculateCurvatureContextScore(node);
            
            // 结合局部和上下文分数
            return Mathf.Lerp(terrainScore, contextScore, parameters.terrainContextWeight);
        }
        
        /// <summary>
        /// 计算曲率的上下文分数
        /// </summary>
        private float CalculateCurvatureContextScore(AestheticPathNode node)
        {
            // 计算周围节点的平均曲率
            int sampleCount = 0;
            float sumAbsCurvature = 0;
            
            // 检查周围8个方向的节点
            for (int x = -2; x <= 2; x++)
            {
                for (int z = -2; z <= 2; z++)
                {
                    if (x == 0 && z == 0) continue;
                    
                    Vector3Int neighborPos = new Vector3Int(
                        node.gridPosition.x + x,
                        0,
                        node.gridPosition.z + z
                    );
                    
                    if (nodeGrid.TryGetValue(neighborPos, out AestheticPathNode neighbor) && !neighbor.isObstacle)
                    {
                        sumAbsCurvature += Mathf.Abs(neighbor.gaussianCurvature);
                        sampleCount++;
                    }
                }
            }
            
            if (sampleCount == 0) return 0;
            
            // 计算与周围区域的差异
            float avgAbsCurvature = sumAbsCurvature / sampleCount;
            float curvatureDiff = Mathf.Abs(Mathf.Abs(node.gaussianCurvature) - avgAbsCurvature);
            
            // 适度的差异增加美学价值
            return Mathf.Clamp01(1 - Mathf.Abs(curvatureDiff - parameters.optimalCurvatureDifference) / 
                               parameters.curvatureDifferenceTolerance);
        }
        
        /// <summary>
        /// 寻找最优路径（A*算法结合美学评分）
        /// </summary>
        private void FindOptimalPath()
        {
            // 找到起点和终点附近的节点
            AestheticPathNode startNode = FindNearestNode(startPoint);
            AestheticPathNode endNode = FindNearestNode(endPoint);
            
            if (startNode == null || endNode == null || startNode.isObstacle || endNode.isObstacle)
            {
                Debug.LogWarning("起点或终点不可用");
                return;
            }
            
            // A*算法实现
            Dictionary<Vector3Int, AestheticPathNode> openSet = new Dictionary<Vector3Int, AestheticPathNode>();
            Dictionary<Vector3Int, AestheticPathNode> closedSet = new Dictionary<Vector3Int, AestheticPathNode>();
            
            openSet.Add(startNode.gridPosition, startNode);
            startNode.gCost = 0;
            startNode.hCost = CalculateHCost(startNode, endNode);
            
            while (openSet.Count > 0)
            {
                // 找到openSet中fCost最小的节点
                AestheticPathNode currentNode = GetLowestFCostNode(openSet);
                
                // 如果到达终点，回溯路径
                if (currentNode.gridPosition == endNode.gridPosition)
                {
                    finalPath = RetracePath(startNode, currentNode);
                    return;
                }
                
                // 从openSet移到closedSet
                openSet.Remove(currentNode.gridPosition);
                closedSet.Add(currentNode.gridPosition, currentNode);
                
                // 检查所有邻居
                foreach (var neighbor in GetNeighborNodes(currentNode))
                {
                    if (neighbor.isObstacle || closedSet.ContainsKey(neighbor.gridPosition))
                    {
                        continue;
                    }
                    
                    // 计算移动到邻居的成本（考虑美学因素）
                    float movementCost = Vector3.Distance(currentNode.worldPosition, neighbor.worldPosition);
                    float newGCost = currentNode.gCost + movementCost * neighbor.pathCostFactor;
                    
                    // 考虑转角成本（太急转弯会降低美学体验）
                    if (currentNode.parent != null)
                    {
                        Vector3 prevDir = (currentNode.worldPosition - currentNode.parent.worldPosition).normalized;
                        Vector3 nextDir = (neighbor.worldPosition - currentNode.worldPosition).normalized;
                        float angle = Vector3.Angle(prevDir, nextDir);
                        
                        // 角度越大，成本增加越多
                        newGCost += angle * parameters.turnCostFactor;
                    }
                    
                    // 如果找到更好的路径
                    if (!openSet.ContainsKey(neighbor.gridPosition) || newGCost < neighbor.gCost)
                    {
                        neighbor.gCost = newGCost;
                        neighbor.hCost = CalculateHCost(neighbor, endNode);
                        neighbor.parent = currentNode;
                        
                        if (!openSet.ContainsKey(neighbor.gridPosition))
                        {
                            openSet.Add(neighbor.gridPosition, neighbor);
                        }
                    }
                }
            }
            
            // 如果没有找到路径
            Debug.LogWarning("未找到有效路径");
        }
        
        /// <summary>
        /// 找到最近的节点
        /// </summary>
        private AestheticPathNode FindNearestNode(Vector3 position)
        {
            AestheticPathNode nearestNode = null;
            float minDistance = float.MaxValue;
            
            foreach (var node in nodeGrid.Values)
            {
                if (node.isObstacle) continue;
                
                float distance = Vector3.Distance(position, node.worldPosition);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestNode = node;
                }
            }
            
            return nearestNode;
        }
        
        /// <summary>
        /// 计算启发式成本
        /// </summary>
        private float CalculateHCost(AestheticPathNode node, AestheticPathNode targetNode)
        {
            // 欧几里得距离作为启发式，但受美学分数影响
            float distance = Vector3.Distance(node.worldPosition, targetNode.worldPosition);
            
            // 美学分数高的区域启发式成本降低
            float aestheticHeuristic = 1 - (node.aestheticScore * parameters.heuristicAestheticInfluence);
            
            return distance * parameters.heuristicWeight * aestheticHeuristic;
        }
        
        /// <summary>
        /// 获取openSet中fCost最小的节点
        /// </summary>
        private AestheticPathNode GetLowestFCostNode(Dictionary<Vector3Int, AestheticPathNode> nodes)
        {
            AestheticPathNode lowestCostNode = null;
            float lowestFCost = float.MaxValue;
            
            foreach (var node in nodes.Values)
            {
                if (node.FCost < lowestFCost)
                {
                    lowestFCost = node.FCost;
                    lowestCostNode = node;
                }
            }
            
            return lowestCostNode;
        }
        
        /// <summary>
        /// 获取节点的邻居
        /// </summary>
        private List<AestheticPathNode> GetNeighborNodes(AestheticPathNode node)
        {
            List<AestheticPathNode> neighbors = new List<AestheticPathNode>();
            
            // 检查8个方向的邻居
            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++)
                {
                    if (x == 0 && z == 0) continue; // 跳过自身
                    
                    Vector3Int neighborPos = new Vector3Int(
                        node.gridPosition.x + x,
                        0,
                        node.gridPosition.z + z
                    );
                    
                    if (nodeGrid.TryGetValue(neighborPos, out AestheticPathNode neighbor))
                    {
                        // 检查对角线移动是否会穿过障碍物
                        if (Mathf.Abs(x) == 1 && Mathf.Abs(z) == 1)
                        {
                            Vector3Int xNeighborPos = new Vector3Int(node.gridPosition.x + x, 0, node.gridPosition.z);
                            Vector3Int zNeighborPos = new Vector3Int(node.gridPosition.x, 0, node.gridPosition.z + z);
                            
                            // 如果相邻的x或z方向有障碍物，则不允许对角线移动
                            if (nodeGrid.TryGetValue(xNeighborPos, out AestheticPathNode xNeighbor) && xNeighbor.isObstacle)
                                continue;
                                
                            if (nodeGrid.TryGetValue(zNeighborPos, out AestheticPathNode zNeighbor) && zNeighbor.isObstacle)
                                continue;
                        }
                        
                        neighbors.Add(neighbor);
                    }
                }
            }
            
            return neighbors;
        }
        
        /// <summary>
        /// 回溯路径
        /// </summary>
        private List<Vector3> RetracePath(AestheticPathNode startNode, AestheticPathNode endNode)
        {
            List<Vector3> path = new List<Vector3>();
            AestheticPathNode currentNode = endNode;
            
            while (currentNode != startNode)
            {
                path.Add(currentNode.worldPosition);
                currentNode = currentNode.parent;
                
                if (currentNode == null)
                {
                    return new List<Vector3>(); // 路径中断
                }
            }
            
            path.Add(startNode.worldPosition);
            path.Reverse();
            
            // 路径平滑处理
            return SmoothPath(path);
        }
        
        /// <summary>
        /// 平滑路径
        /// </summary>
        private List<Vector3> SmoothPath(List<Vector3> path)
        {
            if (path.Count <= 2) return path;
            
            List<Vector3> smoothedPath = new List<Vector3>();
            smoothedPath.Add(path[0]);
            
            // 保留关键转折点
            for (int i = 1; i < path.Count - 1; i++)
            {
                Vector3 prevDir = (path[i] - path[i - 1]).normalized;
                Vector3 nextDir = (path[i + 1] - path[i]).normalized;
                
                // 如果方向变化超过阈值，则保留该点
                if (Vector3.Angle(prevDir, nextDir) > parameters.smoothAngleThreshold)
                {
                    smoothedPath.Add(path[i]);
                }
            }
            
            smoothedPath.Add(path[path.Count - 1]);
            
            // 进一步使用贝塞尔曲线平滑
            if (parameters.useBezierSmoothing && smoothedPath.Count >= 3)
            {
                return BezierSmooth(smoothedPath);
            }
            
            return smoothedPath;
        }
        
        /// <summary>
        /// 使用贝塞尔曲线平滑路径
        /// </summary>
        private List<Vector3> BezierSmooth(List<Vector3> path)
        {
            List<Vector3> bezierPath = new List<Vector3>();
            
            for (int i = 0; i < path.Count - 1; i++)
            {
                Vector3 p0 = i > 0 ? path[i - 1] : path[i];
                Vector3 p1 = path[i];
                Vector3 p2 = path[i + 1];
                Vector3 p3 = i < path.Count - 2 ? path[i + 2] : path[i + 1];
                
                // 在两个点之间生成多个贝塞尔曲线上的点
                for (int j = 0; j <= parameters.bezierSegmentCount; j++)
                {
                    float t = j / (float)parameters.bezierSegmentCount;
                    Vector3 point = CalculateBezierPoint(t, p0, p1, p2, p3);
                    bezierPath.Add(point);
                }
            }
            
            return bezierPath;
        }
        
        /// <summary>
        /// 计算贝塞尔曲线上的点
        /// </summary>
        private Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
        {
            float u = 1 - t;
            float tt = t * t;
            float uu = u * u;
            float uuu = uu * u;
            float ttt = tt * t;
            
            Vector3 p = uuu * p0;
            p += 3 * uu * t * p1;
            p += 3 * u * tt * p2;
            p += ttt * p3;
            
            return p;
        }
        
        /// <summary>
        /// 可视化路径
        /// </summary>
        private void VisualizePath()
        {
            if (finalPath == null || finalPath.Count < 2 || !visualizePath)
            {
                pathRenderer.enabled = false;
                return;
            }
            
            pathRenderer.enabled = true;
            pathRenderer.positionCount = finalPath.Count;
            pathRenderer.SetPositions(finalPath.ToArray());
        }
        
        /// <summary>
        /// 重置路径规划
        /// </summary>
        public void ResetPathfinding()
        {
            StopAllCoroutines();
            isProcessing = false;
            nodeGrid.Clear();
            visibilityCache.Clear();
            finalPath = null;
            pathRenderer.enabled = false;
            OnProgressUpdated?.Invoke(0);
            OnStatusChanged?.Invoke("已重置");
        }
        
        /// <summary>
        /// 刷新地标标记
        /// </summary>
        public void RefreshLandmarkMarkers()
        {
            CreateLandmarkMarkers();
            OnStatusChanged?.Invoke("地标已更新");
        }
        
        private void OnDrawGizmos()
        {
            if (!drawDebugGizmos) return;
            
            // 绘制环境边界
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(environmentCenter, environmentSize);
            
            // 绘制地标
            Gizmos.color = landmarkColor;
            foreach (var landmark in keyLandmarks)
            {
                if (landmark != null && landmark.landmarkObject != null)
                {
                    Vector3 pos = GetLandmarkHighestPoint(landmark);
                    Gizmos.DrawSphere(pos, 0.5f);
                    
                    // 绘制地标重要性
                    if (landmark.importanceWeight > 0)
                    {
                        Gizmos.DrawWireSphere(pos, landmark.importanceWeight * 2);
                    }
                }
            }
            
            // 绘制节点和曲率/可见性
            if (nodeGrid != null && visualizeNodes)
            {
                foreach (var node in nodeGrid.Values)
                {
                    if (node.isObstacle) continue;
                    
                    // 根据曲率或可见性设置颜色
                    Color color = Color.gray;
                    
                    if (visualizeCurvature)
                    {
                        // 曲率范围是[-1, 1]，映射到[0, 1]
                        float t = (node.gaussianCurvature + 1) / 2;
                        color = curvatureGradient.Evaluate(t);
                    }
                    else if (visualizeVisibility)
                    {
                        // 可见性范围是[0, 1]
                        color = visibilityGradient.Evaluate(node.visibilityScore);
                    }
                    
                    Gizmos.color = color;
                    Gizmos.DrawSphere(node.worldPosition, nodeGizmoSize);
                    
                    // 绘制节点之间的连接
                    if (node.parent != null)
                    {
                        Gizmos.DrawLine(node.worldPosition, node.parent.worldPosition);
                    }
                    
                    // 绘制可见性射线
                    if (visualizeVisibility && parameters.debugDrawVisibilityRays && 
                        visibilityCache.ContainsKey(node.gridPosition))
                    {
                        int index = 0;
                        foreach (var visibility in visibilityCache[node.gridPosition])
                        {
                            if (index < keyLandmarks.Count)
                            {
                                var landmark = keyLandmarks[index];
                                if (landmark != null && landmark.landmarkObject != null)
                                {
                                    Vector3 landmarkPos = GetLandmarkHighestPoint(landmark);
                                    Gizmos.color = visibility.Value > 0 ? Color.green : Color.red;
                                    Gizmos.DrawLine(node.worldPosition + Vector3.up * parameters.viewerHeight, landmarkPos);
                                }
                            }
                            index++;
                        }
                    }
                }
            }
        }
    }
}
