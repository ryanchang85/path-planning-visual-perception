using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IGAPathfinding
{
    public class IGAPathManager : MonoBehaviour
    {
        [Header("环境设置")]
        public Terrain targetTerrain;
        public List<GameObject> obstacles = new List<GameObject>();
        public Vector3 startPoint = new Vector3(-50, 0, 0);
        public Vector3 endPoint = new Vector3(50, 0, 0);
        public Vector3 environmentCenter = Vector3.zero;
        public Vector3 environmentSize = new Vector3(100, 50, 100);
        public LayerMask obstacleLayer;
        
        [Header("遗传算法参数")]
        public int populationSize = 30;
        public int pathSegmentCount = 10;
        public float mutationRate = 0.05f;
        public float crossoverRate = 0.8f;
        public float elitismRate = 0.1f;
        public float maxMutationStep = 3.0f;
        public int maxGenerations = 50;
        
        [Header("路径评价参数")]
        public float lengthWeight = 0.3f;
        public float smoothnessWeight = 0.2f;
        public float safetyWeight = 0.3f;
        public float terrainFitnessWeight = 0.2f;
        public float minObstacleDistance = 2.0f;
        
        [Header("可视化设置")]
        public bool visualizePaths = true;
        public bool visualizeBestPath = true;
        public bool visualizeObstacles = false;
        public Color[] pathColors;
        public Color bestPathColor = Color.green;
        public Color startPointColor = Color.blue;
        public Color endPointColor = Color.red;
        public float pathWidth = 0.15f;
        public float pointSize = 0.5f;
        
        [Header("调试设置")]
        public bool drawDebugGizmos = true;
        public bool logGenerationStats = false;
        
        // 事件系统
        public event Action<List<PathChromosome>> OnGenerationReady;
        public event Action<PathChromosome> OnBestPathFound;
        public event Action<int, float, float> OnGenerationUpdated;
        public event Action<string> OnStatusChanged;
        
        // 遗传算法核心数据
        private List<PathChromosome> currentPopulation;
        private PathChromosome bestPath;
        private int currentGeneration = 0;
        private float bestFitness = 0;
        private float averageFitness = 0;
        
        // 可视化组件
        private List<LineRenderer> pathRenderers = new List<LineRenderer>();
        private LineRenderer bestPathRenderer;
        private GameObject startMarker;
        private GameObject endMarker;
        
        // 状态控制
        private bool isRunning = false;
        private bool isWaitingForUserInput = false;
        
        private void Awake()
        {
            InitializeVisualizationComponents();
        }
        
        private void Start()
        {
            // 确保起点和终点在地形上
            SnapPointToSurface(ref startPoint);
            SnapPointToSurface(ref endPoint);
            
            UpdateMarkers();
            
            OnStatusChanged?.Invoke("系统就绪 - 准备生成初始种群");
        }
        
        /// <summary>
        /// 初始化可视化组件
        /// </summary>
        private void InitializeVisualizationComponents()
        {
            // 创建路径渲染器
            for (int i = 0; i < populationSize; i++)
            {
                GameObject pathObj = new GameObject($"PathRenderer_{i}");
                pathObj.transform.parent = transform;
                LineRenderer lr = pathObj.AddComponent<LineRenderer>();
                lr.material = new Material(Shader.Find("Sprites/Default"));
                lr.widthMultiplier = pathWidth;
                lr.enabled = false;
                pathRenderers.Add(lr);
            }
            
            // 创建最佳路径渲染器
            GameObject bestPathObj = new GameObject("BestPathRenderer");
            bestPathObj.transform.parent = transform;
            bestPathRenderer = bestPathObj.AddComponent<LineRenderer>();
            bestPathRenderer.material = new Material(Shader.Find("Sprites/Default"));
            bestPathRenderer.material.color = bestPathColor;
            bestPathRenderer.widthMultiplier = pathWidth * 2;
            bestPathRenderer.enabled = false;
            
            // 创建起点标记
            startMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            startMarker.name = "StartMarker";
            startMarker.transform.parent = transform;
            startMarker.transform.localScale = Vector3.one * pointSize;
            startMarker.GetComponent<Renderer>().material.color = startPointColor;
            Destroy(startMarker.GetComponent<Collider>());
            
            // 创建终点标记
            endMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            endMarker.name = "EndMarker";
            endMarker.transform.parent = transform;
            endMarker.transform.localScale = Vector3.one * pointSize;
            endMarker.GetComponent<Renderer>().material.color = endPointColor;
            Destroy(endMarker.GetComponent<Collider>());
            
            // 初始化路径颜色
            if (pathColors == null || pathColors.Length == 0)
            {
                pathColors = new Color[10];
                for (int i = 0; i < 10; i++)
                {
                    pathColors[i] = new Color(Random.value, Random.value, Random.value);
                }
            }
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
        /// 将点吸附到地形表面
        /// </summary>
        private void SnapPointToSurface(ref Vector3 point)
        {
            if (targetTerrain != null)
            {
                Vector3 terrainPoint = point;
                terrainPoint.y = targetTerrain.SampleHeight(point) + targetTerrain.transform.position.y;
                point = terrainPoint + Vector3.up * 0.1f;
                return;
            }
            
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
        /// 设置起点
        /// </summary>
        public void SetStartPoint(Vector3 point)
        {
            startPoint = ConstrainPointToEnvironment(point);
            SnapPointToSurface(ref startPoint);
            UpdateMarkers();
            OnStatusChanged?.Invoke("起点已更新");
        }
        
        /// <summary>
        /// 设置终点
        /// </summary>
        public void SetEndPoint(Vector3 point)
        {
            endPoint = ConstrainPointToEnvironment(point);
            SnapPointToSurface(ref endPoint);
            UpdateMarkers();
            OnStatusChanged?.Invoke("终点已更新");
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
        /// 开始遗传算法
        /// </summary>
        public void StartEvolution()
        {
            if (isRunning) return;
            
            isRunning = true;
            currentGeneration = 0;
            bestFitness = 0;
            bestPath = null;
            
            // 初始化种群
            currentPopulation = GenerateInitialPopulation();
            
            // 评估初始种群
            EvaluatePopulation(currentPopulation);
            
            // 更新最佳路径
            UpdateBestPath();
            
            // 可视化初始种群
            VisualizePaths();
            
            // 通知UI新一代已准备好
            OnGenerationReady?.Invoke(currentPopulation);
            OnGenerationUpdated?.Invoke(currentGeneration, bestFitness, averageFitness);
            OnStatusChanged?.Invoke($"第 {currentGeneration} 代已生成 - 等待评价");
            
            isWaitingForUserInput = true;
        }
        
        /// <summary>
        /// 生成初始种群
        /// </summary>
        private List<PathChromosome> GenerateInitialPopulation()
        {
            List<PathChromosome> population = new List<PathChromosome>();
            
            for (int i = 0; i < populationSize; i++)
            {
                PathChromosome chromosome = new PathChromosome();
                chromosome.genes = new Vector3[pathSegmentCount];
                
                // 生成从起点到终点的随机路径点
                for (int j = 0; j < pathSegmentCount; j++)
                {
                    float t = j / (float)pathSegmentCount;
                    Vector3 randomPoint = Vector3.Lerp(startPoint, endPoint, t);
                    
                    // 添加随机偏移
                    randomPoint += new Vector3(
                        UnityEngine.Random.Range(-environmentSize.x * 0.3f, environmentSize.x * 0.3f),
                        0,
                        UnityEngine.Random.Range(-environmentSize.z * 0.3f, environmentSize.z * 0.3f)
                    );
                    
                    // 约束在环境内并吸附到表面
                    randomPoint = ConstrainPointToEnvironment(randomPoint);
                    SnapPointToSurface(ref randomPoint);
                    
                    chromosome.genes[j] = randomPoint;
                }
                
                population.Add(chromosome);
            }
            
            return population;
        }
        
        /// <summary>
        /// 评估种群中所有路径
        /// </summary>
        private void EvaluatePopulation(List<PathChromosome> population)
        {
            averageFitness = 0;
            
            foreach (var chromosome in population)
            {
                // 计算完整路径点（包括起点和终点）
                List<Vector3> fullPath = new List<Vector3>();
                fullPath.Add(startPoint);
                fullPath.AddRange(chromosome.genes);
                fullPath.Add(endPoint);
                
                // 计算各项适应度指标
                float lengthFitness = CalculateLengthFitness(fullPath);
                float smoothnessFitness = CalculateSmoothnessFitness(fullPath);
                float safetyFitness = CalculateSafetyFitness(fullPath);
                float terrainFitness = CalculateTerrainFitness(fullPath);
                
                // 综合适应度（加权求和）
                chromosome.fitness = 
                    lengthFitness * lengthWeight +
                    smoothnessFitness * smoothnessWeight +
                    safetyFitness * safetyWeight +
                    terrainFitness * terrainFitnessWeight;
                
                // 存储各项指标
                chromosome.lengthFitness = lengthFitness;
                chromosome.smoothnessFitness = smoothnessFitness;
                chromosome.safetyFitness = safetyFitness;
                chromosome.terrainFitness = terrainFitness;
                
                averageFitness += chromosome.fitness;
            }
            
            // 计算平均适应度
            averageFitness /= population.Count;
        }
        
        /// <summary>
        /// 计算路径长度适应度（越短越好）
        /// </summary>
        private float CalculateLengthFitness(List<Vector3> path)
        {
            float totalLength = 0;
            
            for (int i = 0; i < path.Count - 1; i++)
            {
                totalLength += Vector3.Distance(path[i], path[i + 1]);
            }
            
            // 计算直线距离作为基准
            float straightDistance = Vector3.Distance(startPoint, endPoint);
            
            // 归一化长度适应度（直线距离时为1，越长越小）
            return Mathf.Clamp01(straightDistance / totalLength);
        }
        
        /// <summary>
        /// 计算路径平滑度适应度（越平滑越好）
        /// </summary>
        private float CalculateSmoothnessFitness(List<Vector3> path)
        {
            if (path.Count <= 2) return 1.0f;
            
            float totalAngle = 0;
            int angleCount = 0;
            
            for (int i = 1; i < path.Count - 1; i++)
            {
                Vector3 prevDir = (path[i] - path[i - 1]).normalized;
                Vector3 nextDir = (path[i + 1] - path[i]).normalized;
                
                float angle = Vector3.Angle(prevDir, nextDir);
                totalAngle += angle;
                angleCount++;
            }
            
            // 计算平均角度
            float averageAngle = totalAngle / angleCount;
            
            // 角度越小越平滑，适应度越高
            return Mathf.Clamp01(1 - averageAngle / 180.0f);
        }
        
        /// <summary>
        /// 计算路径安全性适应度（离障碍物越远越好）
        /// </summary>
        private float CalculateSafetyFitness(List<Vector3> path)
        {
            float totalSafety = 0;
            int sampleCount = 0;
            
            // 采样路径上的点
            foreach (var point in path)
            {
                // 检查与障碍物的距离
                float closestDistance = Mathf.Infinity;
                
                // 使用物理检测寻找最近的障碍物
                Collider[] colliders = Physics.OverlapSphere(point, minObstacleDistance * 2, obstacleLayer);
                if (colliders.Length > 0)
                {
                    foreach (var collider in colliders)
                    {
                        float distance = Vector3.Distance(point, collider.ClosestPoint(point));
                        closestDistance = Mathf.Min(closestDistance, distance);
                    }
                }
                else
                {
                    closestDistance = minObstacleDistance * 2;
                }
                
                // 计算该点的安全分数
                float pointSafety = Mathf.Clamp01(closestDistance / minObstacleDistance);
                totalSafety += pointSafety;
                sampleCount++;
            }
            
            return totalSafety / sampleCount;
        }
        
        /// <summary>
        /// 计算地形适应度（基于地形特征）
        /// </summary>
        private float CalculateTerrainFitness(List<Vector3> path)
        {
            if (targetTerrain == null) return 1.0f;
            
            float totalTerrainFitness = 0;
            int sampleCount = 0;
            
            foreach (var point in path)
            {
                // 计算该点的地形坡度
                float slope = CalculateTerrainSlope(point);
                
                // 理想坡度是平缓但不是完全平坦（10-20度）
                float idealSlopeMin = 10;
                float idealSlopeMax = 20;
                
                float terrainFitness;
                if (slope < idealSlopeMin)
                {
                    // 低于理想坡度，越接近理想值分数越高
                    terrainFitness = slope / idealSlopeMin;
                }
                else if (slope > idealSlopeMax)
                {
                    // 高于理想坡度，越接近理想值分数越高
                    terrainFitness = 1 - (slope - idealSlopeMax) / (90 - idealSlopeMax);
                }
                else
                {
                    // 在理想范围内，分数为1
                    terrainFitness = 1.0f;
                }
                
                totalTerrainFitness += terrainFitness;
                sampleCount++;
            }
            
            return totalTerrainFitness / sampleCount;
        }
        
        /// <summary>
        /// 计算地形坡度
        /// </summary>
        private float CalculateTerrainSlope(Vector3 point)
        {
            if (targetTerrain == null) return 0;
            
            // 获取地形法线
            Vector3 terrainNormal = targetTerrain.terrainData.GetInterpolatedNormal(
                Mathf.InverseLerp(0, targetTerrain.terrainData.size.x, point.x - targetTerrain.transform.position.x),
                Mathf.InverseLerp(0, targetTerrain.terrainData.size.z, point.z - targetTerrain.transform.position.z)
            );
            
            // 计算坡度（与水平面的夹角）
            return 90 - Vector3.Angle(terrainNormal, Vector3.up);
        }
        
        /// <summary>
        /// 处理用户评价并生成下一代
        /// </summary>
        public void ProcessUserEvaluation(List<float> userScores)
        {
            if (!isWaitingForUserInput || userScores.Count != currentPopulation.Count) return;
            
            // 应用用户评价到适应度
            ApplyUserScores(userScores);
            
            // 检查是否达到最大代数
            if (currentGeneration >= maxGenerations)
            {
                FinishEvolution();
                return;
            }
            
            // 生成下一代
            currentPopulation = GenerateNextGeneration(currentPopulation);
            
            // 评估新一代
            EvaluatePopulation(currentPopulation);
            
            // 更新最佳路径
            UpdateBestPath();
            
            // 可视化新一代
            VisualizePaths();
            
            // 增加代数计数
            currentGeneration++;
            
            // 通知UI
            OnGenerationReady?.Invoke(currentPopulation);
            OnGenerationUpdated?.Invoke(currentGeneration, bestFitness, averageFitness);
            OnStatusChanged?.Invoke($"第 {currentGeneration} 代已生成 - 等待评价");
            
            if (logGenerationStats)
            {
                Debug.Log($"Generation {currentGeneration}: Best Fitness = {bestFitness:F4}, Average Fitness = {averageFitness:F4}");
            }
        }
        
        /// <summary>
        /// 应用用户评分到路径适应度
        /// </summary>
        private void ApplyUserScores(List<float> userScores)
        {
            // 归一化用户评分
            float maxScore = Mathf.Max(userScores.ToArray());
            if (maxScore <= 0) maxScore = 1;
            
            // 结合算法评分和用户评分（各占50%）
            for (int i = 0; i < currentPopulation.Count; i++)
            {
                float normalizedUserScore = userScores[i] / maxScore;
                currentPopulation[i].fitness = (currentPopulation[i].fitness + normalizedUserScore) / 2;
            }
        }
        
        /// <summary>
        /// 生成下一代种群
        /// </summary>
        private List<PathChromosome> GenerateNextGeneration(List<PathChromosome> currentPopulation)
        {
            List<PathChromosome> nextPopulation = new List<PathChromosome>();
            
            // 排序当前种群（按适应度降序）
            currentPopulation.Sort((a, b) => b.fitness.CompareTo(a.fitness));
            
            // 精英选择：保留最优秀的个体
            int eliteCount = Mathf.Max(1, Mathf.RoundToInt(populationSize * elitismRate));
            for (int i = 0; i < eliteCount; i++)
            {
                nextPopulation.Add(CloneChromosome(currentPopulation[i]));
            }
            
            // 生成剩余个体
            while (nextPopulation.Count < populationSize)
            {
                // 选择父母
                PathChromosome parent1 = SelectParent(currentPopulation);
                PathChromosome parent2 = SelectParent(currentPopulation);
                
                // 交叉
                PathChromosome child = parent1;
                if (UnityEngine.Random.value < crossoverRate)
                {
                    child = Crossover(parent1, parent2);
                }
                
                // 变异
                if (UnityEngine.Random.value < mutationRate)
                {
                    Mutate(child);
                }
                
                nextPopulation.Add(child);
            }
            
            return nextPopulation;
        }
        
        /// <summary>
        /// 选择父母（轮盘赌选择）
        /// </summary>
        private PathChromosome SelectParent(List<PathChromosome> population)
        {
            // 计算总适应度
            float totalFitness = 0;
            foreach (var chromosome in population)
            {
                totalFitness += chromosome.fitness;
            }
            
            // 随机选择一个位置
            float randomValue = UnityEngine.Random.Range(0, totalFitness);
            
            // 轮盘赌选择
            float currentSum = 0;
            foreach (var chromosome in population)
            {
                currentSum += chromosome.fitness;
                if (currentSum >= randomValue)
                {
                    return CloneChromosome(chromosome);
                }
            }
            
            // 如果所有适应度为0，随机选择
            return CloneChromosome(population[UnityEngine.Random.Range(0, population.Count)]);
        }
        
        /// <summary>
        /// 交叉操作
        /// </summary>
        private PathChromosome Crossover(PathChromosome parent1, PathChromosome parent2)
        {
            PathChromosome child = new PathChromosome();
            child.genes = new Vector3[pathSegmentCount];
            
            // 多点交叉
            int crossoverPoint1 = UnityEngine.Random.Range(1, pathSegmentCount / 2);
            int crossoverPoint2 = UnityEngine.Random.Range(pathSegmentCount / 2, pathSegmentCount - 1);
            
            for (int i = 0; i < pathSegmentCount; i++)
            {
                if (i < crossoverPoint1 || i > crossoverPoint2)
                {
                    child.genes[i] = parent1.genes[i];
                }
                else
                {
                    child.genes[i] = parent2.genes[i];
                }
            }
            
            return child;
        }
        
        /// <summary>
        /// 变异操作
        /// </summary>
        private void Mutate(PathChromosome chromosome)
        {
            // 每个基因都有一定概率变异
            for (int i = 0; i < pathSegmentCount; i++)
            {
                if (UnityEngine.Random.value < mutationRate)
                {
                    // 添加随机偏移
                    Vector3 mutation = new Vector3(
                        UnityEngine.Random.Range(-maxMutationStep, maxMutationStep),
                        0,
                        UnityEngine.Random.Range(-maxMutationStep, maxMutationStep)
                    );
                    
                    Vector3 newPoint = chromosome.genes[i] + mutation;
                    
                    // 约束在环境内并吸附到表面
                    newPoint = ConstrainPointToEnvironment(newPoint);
                    SnapPointToSurface(ref newPoint);
                    
                    chromosome.genes[i] = newPoint;
                }
            }
        }
        
        /// <summary>
        /// 克隆染色体
        /// </summary>
        private PathChromosome CloneChromosome(PathChromosome original)
        {
            PathChromosome clone = new PathChromosome();
            clone.genes = new Vector3[original.genes.Length];
            Array.Copy(original.genes, clone.genes, original.genes.Length);
            clone.fitness = original.fitness;
            clone.lengthFitness = original.lengthFitness;
            clone.smoothnessFitness = original.smoothnessFitness;
            clone.safetyFitness = original.safetyFitness;
            clone.terrainFitness = original.terrainFitness;
            return clone;
        }
        
        /// <summary>
        /// 更新最佳路径
        /// </summary>
        private void UpdateBestPath()
        {
            foreach (var chromosome in currentPopulation)
            {
                if (chromosome.fitness > bestFitness)
                {
                    bestFitness = chromosome.fitness;
                    bestPath = CloneChromosome(chromosome);
                    OnBestPathFound?.Invoke(bestPath);
                }
            }
        }
        
        /// <summary>
        /// 可视化路径
        /// </summary>
        private void VisualizePaths()
        {
            // 可视化所有路径
            for (int i = 0; i < currentPopulation.Count && i < pathRenderers.Count; i++)
            {
                if (!visualizePaths)
                {
                    pathRenderers[i].enabled = false;
                    continue;
                }
                
                // 创建完整路径（包括起点和终点）
                List<Vector3> fullPath = new List<Vector3>();
                fullPath.Add(startPoint);
                fullPath.AddRange(currentPopulation[i].genes);
                fullPath.Add(endPoint);
                
                // 设置路径渲染器
                pathRenderers[i].positionCount = fullPath.Count;
                pathRenderers[i].SetPositions(fullPath.ToArray());
                pathRenderers[i].material.color = pathColors[i % pathColors.Length];
                pathRenderers[i].enabled = true;
            }
            
            // 可视化最佳路径
            if (bestPath != null && visualizeBestPath)
            {
                List<Vector3> bestFullPath = new List<Vector3>();
                bestFullPath.Add(startPoint);
                bestFullPath.AddRange(bestPath.genes);
                bestFullPath.Add(endPoint);
                
                bestPathRenderer.positionCount = bestFullPath.Count;
                bestPathRenderer.SetPositions(bestFullPath.ToArray());
                bestPathRenderer.enabled = true;
            }
            else
            {
                bestPathRenderer.enabled = false;
            }
        }
        
        /// <summary>
        /// 完成进化过程
        /// </summary>
        private void FinishEvolution()
        {
            isRunning = false;
            isWaitingForUserInput = false;
            
            OnStatusChanged?.Invoke($"进化完成 - 共 {currentGeneration} 代，最佳适应度: {bestFitness:F4}");
            Debug.Log($"Evolution finished after {currentGeneration} generations. Best fitness: {bestFitness:F4}");
        }
        
        /// <summary>
        /// 停止进化
        /// </summary>
        public void StopEvolution()
        {
            isRunning = false;
            isWaitingForUserInput = false;
            
            // 清除路径可视化
            foreach (var renderer in pathRenderers)
            {
                renderer.enabled = false;
            }
            
            bestPathRenderer.enabled = false;
            
            OnStatusChanged?.Invoke("进化已停止");
        }
        
        /// <summary>
        /// 重置进化过程
        /// </summary>
        public void ResetEvolution()
        {
            StopEvolution();
            currentGeneration = 0;
            bestFitness = 0;
            averageFitness = 0;
            bestPath = null;
            currentPopulation = null;
            
            OnGenerationUpdated?.Invoke(0, 0, 0);
            OnStatusChanged?.Invoke("已重置 - 准备生成初始种群");
        }
        
        /// <summary>
        /// 获取完整路径点列表
        /// </summary>
        public List<Vector3> GetFullPath(PathChromosome chromosome)
        {
            List<Vector3> fullPath = new List<Vector3>();
            fullPath.Add(startPoint);
            fullPath.AddRange(chromosome.genes);
            fullPath.Add(endPoint);
            return fullPath;
        }
        
        private void OnDrawGizmos()
        {
            if (!drawDebugGizmos) return;
            
            // 绘制环境边界
            Gizmos.color = Color.gray;
            Gizmos.DrawWireCube(environmentCenter, environmentSize);
            
            // 绘制起点和终点
            Gizmos.color = startPointColor;
            Gizmos.DrawSphere(startPoint, pointSize * 0.5f);
            
            Gizmos.color = endPointColor;
            Gizmos.DrawSphere(endPoint, pointSize * 0.5f);
            
            // 绘制障碍物范围
            if (visualizeObstacles)
            {
                Gizmos.color = new Color(1, 0, 0, 0.3f);
                foreach (var obstacle in obstacles)
                {
                    if (obstacle != null)
                    {
                        Collider collider = obstacle.GetComponent<Collider>();
                        if (collider != null)
                        {
                            if (collider is BoxCollider boxCollider)
                            {
                                Gizmos.DrawCube(obstacle.transform.position + boxCollider.center, boxCollider.size);
                            }
                            else if (collider is SphereCollider sphereCollider)
                            {
                                Gizmos.DrawSphere(obstacle.transform.position + sphereCollider.center, sphereCollider.radius);
                            }
                            else
                            {
                                Gizmos.DrawSphere(obstacle.transform.position, 1.0f);
                            }
                        }
                    }
                }
            }
        }
    }
}
