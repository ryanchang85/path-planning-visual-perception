using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GeneticPathfinding
{
    public class GAPathManager : MonoBehaviour
    {
        public GAParameters parameters = new GAParameters();
        public GAPathController controller;
        
        private Vector3 startPoint;
        private Vector3 targetPoint;
        private bool startSet = false;
        private bool targetSet = false;
        
        private List<PathChromosome> population;
        private PathChromosome bestChromosome;
        private float bestFitness = float.MinValue;
        
        // 可视化组件
        private LineRenderer bestPathRenderer;
        private LineRenderer currentPathRenderer;
        private GameObject startMarker;
        private GameObject targetMarker;
        
        private void Awake()
        {
            // 创建路径渲染器
            bestPathRenderer = CreateLineRenderer(parameters.BestPathColor);
            currentPathRenderer = CreateLineRenderer(parameters.CurrentPathColor);
            
            // 创建起点和终点标记
            startMarker = CreateMarker(parameters.StartColor);
            targetMarker = CreateMarker(parameters.TargetColor);
            
            // 初始隐藏
            bestPathRenderer.enabled = false;
            currentPathRenderer.enabled = false;
            startMarker.SetActive(false);
            targetMarker.SetActive(false);
        }
        
        // 创建线渲染器
        private LineRenderer CreateLineRenderer(Color color)
        {
            GameObject obj = new GameObject("PathRenderer");
            obj.transform.parent = transform;
            LineRenderer lr = obj.AddComponent<LineRenderer>();
            lr.widthMultiplier = parameters.PathWidth;
            lr.positionCount = 0;
            lr.material = new Material(Shader.Find("Unlit/Color"));
            lr.material.color = color;
            return lr;
        }
        
        // 创建标记点
        private GameObject CreateMarker(Color color)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.transform.parent = transform;
            obj.transform.localScale = Vector3.one * 0.5f;
            Renderer renderer = obj.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Unlit/Color"));
            renderer.material.color = color;
            return obj;
        }
        
        /// <summary>
        /// 设置起始点
        /// </summary>
        public void SetStartPoint(Vector3 worldPosition)
        {
            startPoint = worldPosition;
            startSet = true;
            
            // 更新标记位置
            startMarker.transform.position = worldPosition;
            startMarker.SetActive(true);
            
            // 确保起始点不在障碍物内
            if (IsObstacle(worldPosition))
            {
                Debug.LogWarning("起始点位于障碍物内！");
            }
        }
        
        /// <summary>
        /// 设置目标点
        /// </summary>
        public void SetTargetPoint(Vector3 worldPosition)
        {
            targetPoint = worldPosition;
            targetSet = true;
            
            // 更新标记位置
            targetMarker.transform.position = worldPosition;
            targetMarker.SetActive(true);
            
            // 确保目标点不在障碍物内
            if (IsObstacle(worldPosition))
            {
                Debug.LogWarning("目标点位于障碍物内！");
            }
        }
        
        /// <summary>
        /// 检查位置是否为障碍物
        /// </summary>
        private bool IsObstacle(Vector3 position)
        {
            return Physics.CheckSphere(position, parameters.ObstacleCheckRadius, parameters.ObstacleLayer);
        }
        
        /// <summary>
        /// 运行遗传算法
        /// </summary>
        public IEnumerator RunGA(Action<List<Vector3>> onComplete)
        {
            // 验证起始点和目标点
            if (!startSet || !targetSet)
            {
                Debug.LogError("起始点或目标点未设置！");
                onComplete?.Invoke(null);
                yield break;
            }
            
            if (Vector3.Distance(startPoint, targetPoint) < parameters.MinDistanceThreshold)
            {
                Debug.Log("起始点和目标点距离过近！");
                onComplete?.Invoke(new List<Vector3> { startPoint, targetPoint });
                yield break;
            }
            
            if (IsObstacle(startPoint) || IsObstacle(targetPoint))
            {
                Debug.LogError("起始点或目标点位于障碍物内！");
                onComplete?.Invoke(null);
                yield break;
            }
            
            // 初始化种群
            InitializePopulation();
            
            // 重置最佳路径
            bestChromosome = null;
            bestFitness = float.MinValue;
            
            // 运行遗传算法迭代
            for (int generation = 0; generation < parameters.MaxGenerations; generation++)
            {
                // 更新控制器的当前代数
                controller?.UpdateGenerationCount(generation);
                
                // 评估种群适应度
                EvaluatePopulation();
                
                // 选择最佳染色体并可视化
                SelectBestChromosome();
                VisualizePaths();
                
                // 检查是否找到足够好的解
                if (bestFitness > parameters.FitnessThreshold)
                {
                    Debug.Log($"在第 {generation} 代找到满意解！");
                    break;
                }
                
                // 创建下一代种群
                CreateNextGeneration();
                
                // 等待一帧，保持UI响应
                yield return null;
            }
            
            // 返回最佳路径
            List<Vector3> bestPath = bestChromosome?.GetPathPoints() ?? new List<Vector3>();
            onComplete?.Invoke(bestPath);
        }
        
        /// <summary>
        /// 初始化种群
        /// </summary>
        private void InitializePopulation()
        {
            population = new List<PathChromosome>();
            
            for (int i = 0; i < parameters.PopulationSize; i++)
            {
                // 创建新染色体
                PathChromosome chromosome = new PathChromosome(
                    startPoint, 
                    targetPoint, 
                    parameters.MinWaypoints, 
                    parameters.MaxWaypoints,
                    parameters.MaxWaypointDistance,
                    parameters.WaypointRange
                );
                
                population.Add(chromosome);
            }
        }
        
        /// <summary>
        /// 评估种群适应度
        /// </summary>
        private void EvaluatePopulation()
        {
            foreach (var chromosome in population)
            {
                CalculateFitness(chromosome);
            }
        }
        
        /// <summary>
        /// 计算染色体适应度
        /// </summary>
        private void CalculateFitness(PathChromosome chromosome)
        {
            List<Vector3> pathPoints = chromosome.GetPathPoints();
            
            // 基本适应度：距离越短越好
            float pathLength = 0;
            for (int i = 0; i < pathPoints.Count - 1; i++)
            {
                pathLength += Vector3.Distance(pathPoints[i], pathPoints[i + 1]);
            }
            
            // 对过长路径的惩罚
            float lengthFitness = 1.0f / (1.0f + pathLength);
            
            // 障碍物惩罚：与障碍物距离越近惩罚越大
            float obstaclePenalty = 0;
            int obstacleCollisions = 0;
            
            // 检查路径段是否与障碍物相交
            for (int i = 0; i < pathPoints.Count - 1; i++)
            {
                Vector3 start = pathPoints[i];
                Vector3 end = pathPoints[i + 1];
                float segmentLength = Vector3.Distance(start, end);
                
                // 沿路径段采样检查障碍物
                int samples = Mathf.Max(2, Mathf.RoundToInt(segmentLength / parameters.ObstacleCheckInterval));
                for (int s = 0; s <= samples; s++)
                {
                    float t = (float)s / samples;
                    Vector3 point = Vector3.Lerp(start, end, t);
                    
                    // 检查是否在障碍物内
                    if (IsObstacle(point))
                    {
                        obstacleCollisions++;
                        break;
                    }
                    
                    // 计算与最近障碍物的距离
                    Collider[] colliders = Physics.OverlapSphere(point, parameters.ObstacleInfluenceRadius, parameters.ObstacleLayer);
                    if (colliders.Length > 0)
                    {
                        float minDistance = float.MaxValue;
                        foreach (var collider in colliders)
                        {
                            float distance = Vector3.Distance(point, collider.ClosestPoint(point));
                            minDistance = Mathf.Min(minDistance, distance);
                        }
                        
                        // 距离越近，惩罚越大
                        obstaclePenalty += (parameters.ObstacleInfluenceRadius - minDistance) / parameters.ObstacleInfluenceRadius;
                    }
                }
            }
            
            // 对与障碍物碰撞的路径给予严重惩罚
            if (obstacleCollisions > 0)
            {
                obstaclePenalty += obstacleCollisions * parameters.ObstacleCollisionPenalty;
            }
            
            // 路径平滑度奖励：角度变化越小越好
            float smoothnessReward = 0;
            if (pathPoints.Count > 2)
            {
                float totalAngle = 0;
                int angleCount = 0;
                
                for (int i = 1; i < pathPoints.Count - 1; i++)
                {
                    Vector3 dir1 = (pathPoints[i] - pathPoints[i - 1]).normalized;
                    Vector3 dir2 = (pathPoints[i + 1] - pathPoints[i]).normalized;
                    float angle = Vector3.Angle(dir1, dir2);
                    
                    totalAngle += angle;
                    angleCount++;
                }
                
                if (angleCount > 0)
                {
                    float avgAngle = totalAngle / angleCount;
                    // 平均角度越小，平滑度奖励越高
                    smoothnessReward = 1.0f - (avgAngle / 180.0f);
                    smoothnessReward *= parameters.SmoothnessWeight;
                }
            }
            
            // 计算最终适应度
            chromosome.Fitness = lengthFitness * (1.0f / (1.0f + obstaclePenalty)) + smoothnessReward;
        }
        
        /// <summary>
        /// 选择最佳染色体
        /// </summary>
        private void SelectBestChromosome()
        {
            foreach (var chromosome in population)
            {
                if (chromosome.Fitness > bestFitness)
                {
                    bestFitness = chromosome.Fitness;
                    bestChromosome = new PathChromosome(chromosome); // 深度复制
                }
            }
        }
        
        /// <summary>
        /// 创建下一代种群
        /// </summary>
        private void CreateNextGeneration()
        {
            List<PathChromosome> newPopulation = new List<PathChromosome>();
            
            // 按适应度排序
            population.Sort((a, b) => b.Fitness.CompareTo(a.Fitness));
            
            // 保留精英个体
            int eliteCount = Mathf.RoundToInt(parameters.ElitismRate * parameters.PopulationSize);
            for (int i = 0; i < eliteCount; i++)
            {
                newPopulation.Add(new PathChromosome(population[i]));
            }
            
            // 创建剩余个体
            while (newPopulation.Count < parameters.PopulationSize)
            {
                // 选择父母
                PathChromosome parent1 = SelectParent();
                PathChromosome parent2 = SelectParent();
                
                PathChromosome child = null;
                
                // 交叉
                if (UnityEngine.Random.value < parameters.CrossoverRate)
                {
                    child = Crossover(parent1, parent2);
                }
                else
                {
                    // 不交叉则随机选择一个父本
                    child = new PathChromosome(UnityEngine.Random.value < 0.5f ? parent1 : parent2);
                }
                
                // 变异
                Mutate(child);
                
                newPopulation.Add(child);
            }
            
            // 替换种群
            population = newPopulation;
        }
        
        /// <summary>
        /// 选择父本（轮盘赌选择）
        /// </summary>
        private PathChromosome SelectParent()
        {
            // 计算总适应度
            float totalFitness = 0;
            foreach (var chromosome in population)
            {
                totalFitness += chromosome.Fitness;
            }
            
            // 随机选择一个值
            float randomValue = UnityEngine.Random.Range(0, totalFitness);
            
            // 轮盘赌选择
            float cumulativeFitness = 0;
            foreach (var chromosome in population)
            {
                cumulativeFitness += chromosome.Fitness;
                if (cumulativeFitness >= randomValue)
                {
                    return chromosome;
                }
            }
            
            // 如果所有适应度为0，随机选择
            return population[UnityEngine.Random.Range(0, population.Count)];
        }
        
        /// <summary>
        /// 交叉操作
        /// </summary>
        private PathChromosome Crossover(PathChromosome parent1, PathChromosome parent2)
        {
            // 取两个父本的路径点
            List<Vector3> parent1Points = parent1.Waypoints;
            List<Vector3> parent2Points = parent2.Waypoints;
            
            // 随机选择交叉点
            int crossPoint1 = UnityEngine.Random.Range(0, parent1Points.Count);
            int crossPoint2 = UnityEngine.Random.Range(0, parent2Points.Count);
            
            // 创建子路径点：父本1的前半部分 + 父本2的后半部分
            List<Vector3> childPoints = new List<Vector3>();
            childPoints.AddRange(parent1Points.GetRange(0, crossPoint1));
            childPoints.AddRange(parent2Points.GetRange(crossPoint2, parent2Points.Count - crossPoint2));
            
            // 确保子路径点数量在合理范围内
            if (childPoints.Count < parameters.MinWaypoints)
            {
                // 添加额外的点
                while (childPoints.Count < parameters.MinWaypoints)
                {
                    int insertIndex = UnityEngine.Random.Range(1, childPoints.Count);
                    Vector3 point = Vector3.Lerp(
                        childPoints[insertIndex - 1], 
                        childPoints[insertIndex], 
                        UnityEngine.Random.Range(0.3f, 0.7f)
                    );
                    childPoints.Insert(insertIndex, point);
                }
            }
            else if (childPoints.Count > parameters.MaxWaypoints)
            {
                // 移除多余的点
                while (childPoints.Count > parameters.MaxWaypoints)
                {
                    int removeIndex = UnityEngine.Random.Range(1, childPoints.Count - 1);
                    childPoints.RemoveAt(removeIndex);
                }
            }
            
            // 创建新染色体
            return new PathChromosome(startPoint, targetPoint, childPoints);
        }
        
        /// <summary>
        /// 变异操作
        /// </summary>
        private void Mutate(PathChromosome chromosome)
        {
            List<Vector3> waypoints = chromosome.Waypoints;
            
            // 对每个路径点进行变异
            for (int i = 0; i < waypoints.Count; i++)
            {
                if (UnityEngine.Random.value < parameters.MutationRate)
                {
                    // 随机扰动路径点
                    Vector3 mutation = UnityEngine.Random.insideUnitSphere * parameters.MutationStrength;
                    Vector3 newPoint = waypoints[i] + mutation;
                    
                    // 确保新点不会离原路径太远
                    if (i > 0)
                    {
                        float distToPrev = Vector3.Distance(newPoint, waypoints[i - 1]);
                        if (distToPrev > parameters.MaxWaypointDistance)
                        {
                            newPoint = Vector3.Lerp(waypoints[i - 1], newPoint, parameters.MaxWaypointDistance / distToPrev);
                        }
                    }
                    
                    if (i < waypoints.Count - 1)
                    {
                        float distToNext = Vector3.Distance(newPoint, waypoints[i + 1]);
                        if (distToNext > parameters.MaxWaypointDistance)
                        {
                            newPoint = Vector3.Lerp(waypoints[i + 1], newPoint, parameters.MaxWaypointDistance / distToNext);
                        }
                    }
                    
                    waypoints[i] = newPoint;
                }
            }
            
            // 添加新路径点的变异
            if (waypoints.Count < parameters.MaxWaypoints && UnityEngine.Random.value < parameters.AddWaypointMutationRate)
            {
                int insertIndex = UnityEngine.Random.Range(1, waypoints.Count);
                Vector3 newPoint = Vector3.Lerp(
                    waypoints[insertIndex - 1], 
                    waypoints[insertIndex], 
                    UnityEngine.Random.Range(0.2f, 0.8f)
                );
                // 随机偏移一点
                newPoint += UnityEngine.Random.insideUnitSphere * parameters.NewWaypointVariance;
                waypoints.Insert(insertIndex, newPoint);
            }
            
            // 移除路径点的变异
            if (waypoints.Count > parameters.MinWaypoints && UnityEngine.Random.value < parameters.RemoveWaypointMutationRate)
            {
                int removeIndex = UnityEngine.Random.Range(1, waypoints.Count - 1);
                waypoints.RemoveAt(removeIndex);
            }
        }
        
        /// <summary>
        /// 可视化路径
        /// </summary>
        private void VisualizePaths()
        {
            // 可视化最佳路径
            if (bestChromosome != null)
            {
                List<Vector3> bestPath = bestChromosome.GetPathPoints();
                bestPathRenderer.positionCount = bestPath.Count;
                bestPathRenderer.SetPositions(bestPath.ToArray());
                bestPathRenderer.enabled = true;
            }
            
            // 可视化当前种群中的随机路径
            if (population.Count > 0)
            {
                PathChromosome randomChromosome = population[UnityEngine.Random.Range(0, population.Count)];
                List<Vector3> randomPath = randomChromosome.GetPathPoints();
                currentPathRenderer.positionCount = randomPath.Count;
                currentPathRenderer.SetPositions(randomPath.ToArray());
                currentPathRenderer.enabled = true;
            }
        }
        
        /// <summary>
        /// 重置算法
        /// </summary>
        public void ResetAlgorithm()
        {
            population = null;
            bestChromosome = null;
            bestFitness = float.MinValue;
            
            // 隐藏路径渲染
            bestPathRenderer.enabled = false;
            currentPathRenderer.enabled = false;
        }
    }
}
