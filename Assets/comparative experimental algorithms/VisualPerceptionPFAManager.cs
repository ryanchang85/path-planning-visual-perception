using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace VPPFA
{
    public class VisualPerceptionPFAManager : MonoBehaviour
    {
        [Header("算法参数")]
        public VisualPerceptionPFAParameters parameters = new VisualPerceptionPFAParameters();
        
        [Header("环境设置")]
        public Vector3 environmentSize = new Vector3(50, 20, 50);
        public LayerMask obstacleLayer;
        public LayerMask groundLayer;
        
        [Header("可视化设置")]
        public Color startPointColor = Color.green;
        public Color targetPointColor = Color.red;
        public Color bestPathColor = Color.cyan;
        public Color antPathColor = new Color(0.5f, 0.5f, 0.5f, 0.3f);
        public Color perceptionRangeColor = new Color(0.2f, 0.8f, 0.2f, 0.1f);
        public Color repulsionFieldColor = new Color(0.8f, 0.2f, 0.2f, 0.1f);
        public Color attractionFieldColor = new Color(0.2f, 0.2f, 0.8f, 0.1f);
        public float pathWidth = 0.1f;
        
        // 事件
        public event Action<int> OnIterationUpdated;
        public event Action<List<Vector3>> OnPathFound;
        
        // 核心数据
        private List<VisualPerceptionAnt> ants;
        private Vector3 startPoint;
        private Vector3 targetPoint;
        private List<Vector3> bestPath;
        private float bestPathLength = float.MaxValue;
        private Dictionary<Vector3Int, float> pheromoneMap = new Dictionary<Vector3Int, float>();
        
        // 可视化对象
        private LineRenderer bestPathRenderer;
        private List<LineRenderer> antPathRenderers = new List<LineRenderer>();
        private List<GameObject> perceptionVisualizations = new List<GameObject>();
        private GameObject startPointMarker;
        private GameObject targetPointMarker;
        
        // 状态控制
        private bool isRunning = false;
        private int currentIteration = 0;
        
        private void Awake()
        {
            // 初始化路径渲染器
            InitializeRenderers();
            
            // 初始化标记点
            InitializeMarkers();
        }
        
        private void Start()
        {
            // 设置默认起始点和目标点
            Vector3 center = transform.position;
            startPoint = center - new Vector3(0, 0, environmentSize.z / 4);
            targetPoint = center + new Vector3(0, 0, environmentSize.z / 4);
            
            UpdateMarkers();
        }
        
        /// <summary>
        /// 初始化路径渲染器
        /// </summary>
        private void InitializeRenderers()
        {
            // 最佳路径渲染器
            bestPathRenderer = new GameObject("BestPathRenderer").AddComponent<LineRenderer>();
            bestPathRenderer.transform.parent = transform;
            bestPathRenderer.material = new Material(Shader.Find("Sprites/Default"));
            bestPathRenderer.material.color = bestPathColor;
            bestPathRenderer.widthMultiplier = pathWidth * 2;
            bestPathRenderer.enabled = false;
        }
        
        /// <summary>
        /// 初始化标记点
        /// </summary>
        private void InitializeMarkers()
        {
            // 起始点标记
            startPointMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            startPointMarker.name = "StartPointMarker";
            startPointMarker.transform.parent = transform;
            startPointMarker.transform.localScale = Vector3.one * 0.5f;
            startPointMarker.GetComponent<Renderer>().material.color = startPointColor;
            Destroy(startPointMarker.GetComponent<Collider>());
            
            // 目标点标记
            targetPointMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            targetPointMarker.name = "TargetPointMarker";
            targetPointMarker.transform.parent = transform;
            targetPointMarker.transform.localScale = Vector3.one * 0.5f;
            targetPointMarker.GetComponent<Renderer>().material.color = targetPointColor;
            Destroy(targetPointMarker.GetComponent<Collider>());
        }
        
        /// <summary>
        /// 更新标记点位置
        /// </summary>
        private void UpdateMarkers()
        {
            if (startPointMarker != null)
                startPointMarker.transform.position = startPoint;
                
            if (targetPointMarker != null)
                targetPointMarker.transform.position = targetPoint;
        }
        
        /// <summary>
        /// 设置起始点
        /// </summary>
        public void SetStartPoint(Vector3 point)
        {
            // 约束在环境范围内
            startPoint = ConstrainPointToEnvironment(point);
            
            // 如果在地面层上，尝试投射到地面
            if (groundLayer != 0)
            {
                if (Physics.Raycast(startPoint + Vector3.up * 10, Vector3.down, out RaycastHit hit, 20, groundLayer))
                {
                    startPoint = hit.point + Vector3.up * 0.1f;
                }
            }
            
            UpdateMarkers();
        }
        
        /// <summary>
        /// 设置目标点
        /// </summary>
        public void SetTargetPoint(Vector3 point)
        {
            // 约束在环境范围内
            targetPoint = ConstrainPointToEnvironment(point);
            
            // 如果在地面层上，尝试投射到地面
            if (groundLayer != 0)
            {
                if (Physics.Raycast(targetPoint + Vector3.up * 10, Vector3.down, out RaycastHit hit, 20, groundLayer))
                {
                    targetPoint = hit.point + Vector3.up * 0.1f;
                }
            }
            
            UpdateMarkers();
        }
        
        /// <summary>
        /// 将点约束在环境范围内
        /// </summary>
        private Vector3 ConstrainPointToEnvironment(Vector3 point)
        {
            Vector3 center = transform.position;
            Vector3 halfSize = environmentSize / 2;
            
            float x = Mathf.Clamp(point.x, center.x - halfSize.x, center.x + halfSize.x);
            float y = Mathf.Clamp(point.y, center.y - halfSize.y, center.y + halfSize.y);
            float z = Mathf.Clamp(point.z, center.z - halfSize.z, center.z + halfSize.z);
            
            return new Vector3(x, y, z);
        }
        
        /// <summary>
        /// 更新环境数据（重新检测障碍物等）
        /// </summary>
        public void UpdateEnvironmentData()
        {
            // 清除现有信息素
            pheromoneMap.Clear();
            
            // 重置路径
            bestPath = null;
            bestPathLength = float.MaxValue;
            UpdateBestPathVisualization();
            
            // 清除蚂蚁路径可视化
            ClearAntPathVisualizations();
        }
        
        /// <summary>
        /// 运行视觉感知势场力蚁群算法
        /// </summary>
        public IEnumerator RunVPPFA(Action<List<Vector3>> onComplete)
        {
            // 验证起始点和目标点
            if (Vector3.Distance(startPoint, targetPoint) < 1f)
            {
                Debug.LogWarning("起始点和目标点太近");
                onComplete?.Invoke(new List<Vector3> { startPoint, targetPoint });
                yield break;
            }
            
            // 初始化
            isRunning = true;
            currentIteration = 0;
            bestPath = null;
            bestPathLength = float.MaxValue;
            
            // 初始化信息素地图
            if (pheromoneMap.Count == 0)
            {
                InitializePheromoneMap();
            }
            
            // 初始化蚂蚁群
            InitializeAnts();
            
            // 主循环
            while (currentIteration < parameters.maxIterations && isRunning)
            {
                // 每只蚂蚁搜索路径
                foreach (var ant in ants)
                {
                    ant.Reset(startPoint);
                    ant.SearchPath(targetPoint, obstacleLayer, parameters, pheromoneMap);
                }
                
                // 更新最佳路径
                UpdateBestPath();
                
                // 蒸发信息素
                EvaporatePheromones();
                
                // 蚂蚁释放信息素
                DepositPheromones();
                
                // 更新可视化
                UpdateVisualization();
                
                // 触发迭代更新事件
                OnIterationUpdated?.Invoke(currentIteration);
                
                // 每N次迭代触发一次路径找到事件
                if (currentIteration % 10 == 0 && bestPath != null)
                {
                    OnPathFound?.Invoke(new List<Vector3>(bestPath));
                }
                
                // 等待一帧或多帧，控制算法速度
                for (int i = 0; i < parameters.iterationsPerFrame; i++)
                {
                    yield return null;
                }
                
                currentIteration++;
            }
            
            // 完成后更新最终可视化
            UpdateVisualization(true);
            
            // 触发完成事件
            onComplete?.Invoke(bestPath != null ? new List<Vector3>(bestPath) : null);
            
            isRunning = false;
        }
        
        /// <summary>
        /// 初始化信息素地图
        /// </summary>
        private void InitializePheromoneMap()
        {
            pheromoneMap.Clear();
            
            // 可以根据环境预先设置一些初始信息素
            // 例如在起始点和目标点之间的直线上设置初始信息素
            int steps = Mathf.RoundToInt(Vector3.Distance(startPoint, targetPoint) / parameters.pheromoneGridSize);
            for (int i = 0; i <= steps; i++)
            {
                Vector3 point = Vector3.Lerp(startPoint, targetPoint, (float)i / steps);
                Vector3Int gridPos = GetGridPosition(point);
                pheromoneMap[gridPos] = parameters.initialPheromone;
            }
        }
        
        /// <summary>
        /// 初始化蚂蚁群
        /// </summary>
        private void InitializeAnts()
        {
            ants = new List<VisualPerceptionAnt>();
            
            for (int i = 0; i < parameters.antCount; i++)
            {
                ants.Add(new VisualPerceptionAnt());
            }
            
            // 初始化蚂蚁路径渲染器
            InitializeAntPathRenderers();
        }
        
        /// <summary>
        /// 初始化蚂蚁路径渲染器
        /// </summary>
        private void InitializeAntPathRenderers()
        {
            // 清除现有渲染器
            ClearAntPathVisualizations();
            
            // 创建新的渲染器
            for (int i = 0; i < ants.Count; i++)
            {
                GameObject pathObj = new GameObject($"AntPath_{i}");
                pathObj.transform.parent = transform;
                LineRenderer renderer = pathObj.AddComponent<LineRenderer>();
                renderer.material = new Material(Shader.Find("Sprites/Default"));
                renderer.material.color = antPathColor;
                renderer.widthMultiplier = pathWidth;
                renderer.enabled = parameters.visualizeAllAnts;
                
                antPathRenderers.Add(renderer);
            }
        }
        
        /// <summary>
        /// 更新最佳路径
        /// </summary>
        private void UpdateBestPath()
        {
            foreach (var ant in ants)
            {
                if (ant.ReachedTarget && ant.PathLength < bestPathLength)
                {
                    bestPathLength = ant.PathLength;
                    bestPath = new List<Vector3>(ant.Path);
                }
            }
        }
        
        /// <summary>
        /// 蒸发信息素
        /// </summary>
        private void EvaporatePheromones()
        {
            List<Vector3Int> keys = new List<Vector3Int>(pheromoneMap.Keys);
            
            foreach (var key in keys)
            {
                pheromoneMap[key] *= (1 - parameters.pheromoneEvaporationRate);
                
                // 如果信息素浓度太低，移除它以节省内存
                if (pheromoneMap[key] < parameters.minPheromone)
                {
                    pheromoneMap.Remove(key);
                }
            }
        }
        
        /// <summary>
        /// 蚂蚁释放信息素
        /// </summary>
        private void DepositPheromones()
        {
            foreach (var ant in ants)
            {
                if (ant.ReachedTarget && ant.Path.Count > 1)
                {
                    // 信息素量与路径长度成反比
                    float pheromoneAmount = parameters.pheromoneDepositAmount / ant.PathLength;
                    
                    // 在路径上的每个点释放信息素
                    foreach (var point in ant.Path)
                    {
                        Vector3Int gridPos = GetGridPosition(point);
                        
                        if (pheromoneMap.ContainsKey(gridPos))
                        {
                            pheromoneMap[gridPos] += pheromoneAmount;
                        }
                        else
                        {
                            pheromoneMap[gridPos] = parameters.initialPheromone + pheromoneAmount;
                        }
                        
                        // 限制最大信息素浓度
                        if (pheromoneMap[gridPos] > parameters.maxPheromone)
                        {
                            pheromoneMap[gridPos] = parameters.maxPheromone;
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// 将世界位置转换为网格位置
        /// </summary>
        private Vector3Int GetGridPosition(Vector3 worldPosition)
        {
            return new Vector3Int(
                Mathf.RoundToInt(worldPosition.x / parameters.pheromoneGridSize),
                Mathf.RoundToInt(worldPosition.y / parameters.pheromoneGridSize),
                Mathf.RoundToInt(worldPosition.z / parameters.pheromoneGridSize)
            );
        }
        
        /// <summary>
        /// 更新可视化
        /// </summary>
        public void UpdateVisualization(bool finalUpdate = false)
        {
            // 更新最佳路径可视化
            UpdateBestPathVisualization();
            
            // 更新蚂蚁路径可视化
            UpdateAntPathVisualizations(finalUpdate);
            
            // 更新感知范围可视化
            UpdatePerceptionVisualizations();
        }
        
        /// <summary>
        /// 更新最佳路径可视化
        /// </summary>
        private void UpdateBestPathVisualization()
        {
            if (bestPath == null || bestPath.Count < 2)
            {
                bestPathRenderer.enabled = false;
                return;
            }
            
            bestPathRenderer.enabled = true;
            bestPathRenderer.positionCount = bestPath.Count;
            bestPathRenderer.SetPositions(bestPath.ToArray());
        }
        
        /// <summary>
        /// 更新蚂蚁路径可视化
        /// </summary>
        private void UpdateAntPathVisualizations(bool finalUpdate)
        {
            // 如果不可视化所有蚂蚁路径，或者是最终更新只保留最佳路径，则隐藏
            if (!parameters.visualizeAllAnts || (finalUpdate && !parameters.keepAllPathsOnComplete))
            {
                foreach (var renderer in antPathRenderers)
                {
                    renderer.enabled = false;
                }
                return;
            }
            
            // 确保渲染器数量与蚂蚁数量匹配
            while (antPathRenderers.Count < ants.Count)
            {
                GameObject pathObj = new GameObject($"AntPath_{antPathRenderers.Count}");
                pathObj.transform.parent = transform;
                LineRenderer renderer = pathObj.AddComponent<LineRenderer>();
                renderer.material = new Material(Shader.Find("Sprites/Default"));
                renderer.material.color = antPathColor;
                renderer.widthMultiplier = pathWidth;
                renderer.enabled = true;
                
                antPathRenderers.Add(renderer);
            }
            
            // 更新每个蚂蚁的路径
            for (int i = 0; i < ants.Count; i++)
            {
                if (i < antPathRenderers.Count)
                {
                    LineRenderer renderer = antPathRenderers[i];
                    
                    if (ants[i].Path.Count < 2)
                    {
                        renderer.enabled = false;
                        continue;
                    }
                    
                    renderer.enabled = true;
                    renderer.positionCount = ants[i].Path.Count;
                    renderer.SetPositions(ants[i].Path.ToArray());
                }
            }
        }
        
        /// <summary>
        /// 更新感知范围可视化
        /// </summary>
        private void UpdatePerceptionVisualizations()
        {
            // 清除现有可视化
            ClearPerceptionVisualizations();
            
            // 如果不可视化感知范围，或者算法未运行，则返回
            if (!parameters.visualizePerception || !isRunning || ants == null || ants.Count == 0)
            {
                return;
            }
            
            // 只可视化部分蚂蚁的感知范围以提高性能
            int antsToVisualize = Mathf.Min(parameters.maxAntsToVisualize, ants.Count);
            
            for (int i = 0; i < antsToVisualize; i++)
            {
                if (ants[i].Path.Count == 0) continue;
                
                Vector3 position = ants[i].Path[ants[i].Path.Count - 1];
                Vector3 direction = ants[i].CurrentDirection;
                float range = ants[i].CurrentPerceptionRange;
                float angle = parameters.viewAngle;
                
                // 创建感知范围可视化（锥形）
                GameObject cone = CreatePerceptionCone(position, direction, range, angle);
                perceptionVisualizations.Add(cone);
            }
        }
        
        /// <summary>
        /// 创建感知范围锥形可视化
        /// </summary>
        private GameObject CreatePerceptionCone(Vector3 position, Vector3 direction, float range, float angle)
        {
            GameObject cone = new GameObject("PerceptionCone");
            cone.transform.parent = transform;
            cone.transform.position = position;
            
            // 使锥形面向蚂蚁的前进方向
            cone.transform.rotation = Quaternion.LookRotation(direction);
            
            // 创建锥形网格
            MeshFilter meshFilter = cone.AddComponent<MeshFilter>();
            MeshRenderer meshRenderer = cone.AddComponent<MeshRenderer>();
            
            meshRenderer.material = new Material(Shader.Find("Sprites/Default"));
            meshRenderer.material.color = perceptionRangeColor;
            meshRenderer.material.renderQueue = 3000; // 确保在其他物体前面渲染
            
            meshFilter.mesh = CreateConeMesh(range, angle, 16);
            
            return cone;
        }
        
        /// <summary>
        /// 创建锥形网格
        /// </summary>
        private Mesh CreateConeMesh(float height, float angle, int segments)
        {
            Mesh mesh = new Mesh();
            
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            
            // 锥形顶点
            vertices.Add(Vector3.zero); // 顶点
            
            float radius = height * Mathf.Tan(angle * Mathf.Deg2Rad / 2);
            
            // 底部顶点
            for (int i = 0; i < segments; i++)
            {
                float rad = (float)i / segments * Mathf.PI * 2;
                vertices.Add(new Vector3(
                    Mathf.Cos(rad) * radius,
                    0,
                    Mathf.Sin(rad) * radius + height
                ));
            }
            
            // 创建三角形
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                triangles.Add(0);
                triangles.Add(next + 1);
                triangles.Add(i + 1);
            }
            
            mesh.vertices = vertices.ToArray();
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateNormals();
            
            return mesh;
        }
        
        /// <summary>
        /// 清除蚂蚁路径可视化
        /// </summary>
        private void ClearAntPathVisualizations()
        {
            foreach (var renderer in antPathRenderers)
            {
                if (renderer != null && renderer.gameObject != null)
                {
                    Destroy(renderer.gameObject);
                }
            }
            
            antPathRenderers.Clear();
        }
        
        /// <summary>
        /// 清除感知范围可视化
        /// </summary>
        private void ClearPerceptionVisualizations()
        {
            foreach (var obj in perceptionVisualizations)
            {
                if (obj != null)
                {
                    Destroy(obj);
                }
            }
            
            perceptionVisualizations.Clear();
        }
        
        /// <summary>
        /// 停止算法
        /// </summary>
        public void StopVPPFA()
        {
            isRunning = false;
        }
        
        /// <summary>
        /// 重置算法
        /// </summary>
        public void ResetVPPFA()
        {
            isRunning = false;
            currentIteration = 0;
            
            // 清除蚂蚁
            ants?.Clear();
            
            // 清除信息素
            pheromoneMap.Clear();
            
            // 重置路径
            bestPath = null;
            bestPathLength = float.MaxValue;
            
            // 更新可视化
            UpdateVisualization();
            
            // 触发迭代更新事件
            OnIterationUpdated?.Invoke(0);
        }
        
        private void OnDrawGizmosSelected()
        {
            // 绘制环境边界
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(transform.position, environmentSize);
        }
    }
}
