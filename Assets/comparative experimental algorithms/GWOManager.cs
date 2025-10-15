using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GWOPathfinding
{
    public class GWOManager : MonoBehaviour
    {
        [Header("算法参数")]
        public GWOParameters parameters = new GWOParameters();
        
        [Header("引用")]
        public GWOController controller;
        public LayerMask obstacleLayer;
        
        [Header("路径可视化")]
        public Color alphaColor = Color.red;      // α狼路径颜色
        public Color betaColor = Color.blue;       // β狼路径颜色
        public Color deltaColor = Color.green;     // δ狼路径颜色
        public Color wolfColor = Color.gray;       // 普通狼路径颜色
        public float pathWidth = 0.1f;
        public bool visualizeAllWolves = false;
        
        // 算法核心组件
        private List<WolfAgent> wolves;           // 灰狼种群
        private WolfAgent alphaWolf;              // α狼（最优解）
        private WolfAgent betaWolf;               // β狼（次优解）
        private WolfAgent deltaWolf;              // δ狼（第三优解）
        
        // 路径点
        private Vector3 startPoint;
        private Vector3 targetPoint;
        
        // 可视化组件
        private List<LineRenderer> wolfRenderers = new List<LineRenderer>();
        private LineRenderer bestPathRenderer;
        
        // 算法状态
        private int currentIteration = 0;
        private bool isRunning = false;

        private void Awake()
        {
            // 初始化最佳路径渲染器
            bestPathRenderer = gameObject.AddComponent<LineRenderer>();
            bestPathRenderer.enabled = false;
            bestPathRenderer.widthMultiplier = pathWidth * 1.5f;
            bestPathRenderer.positionCount = 0;
            bestPathRenderer.material = new Material(Shader.Find("Unlit/Color"));
            bestPathRenderer.material.color = alphaColor;
        }

        private void Start()
        {
            // 自动查找控制器
            if (controller == null)
                controller = FindObjectOfType<GWOController>();
                
            // 设置默认起始点和目标点
            SetStartPoint(transform.position - Vector3.forward * 10);
            SetTargetPoint(transform.position + Vector3.forward * 10);
        }
        
        /// <summary>
        /// 初始化灰狼种群
        /// </summary>
        private void InitializeWolves()
        {
            wolves = new List<WolfAgent>();
            wolfRenderers.Clear();
            
            // 清除现有渲染器
            foreach (var renderer in GetComponents<LineRenderer>())
            {
                if (renderer != bestPathRenderer)
                    Destroy(renderer);
            }
            
            // 创建灰狼个体
            for (int i = 0; i < parameters.populationSize; i++)
            {
                // 创建灰狼
                WolfAgent wolf = new WolfAgent(
                    startPoint, 
                    targetPoint, 
                    parameters.minWaypoints, 
                    parameters.maxWaypoints, 
                    parameters.maxStepDistance,
                    parameters.waypointRange
                );
                
                wolves.Add(wolf);
                
                // 创建路径渲染器
                if (visualizeAllWolves)
                {
                    LineRenderer renderer = gameObject.AddComponent<LineRenderer>();
                    renderer.widthMultiplier = pathWidth;
                    renderer.positionCount = 0;
                    renderer.material = new Material(Shader.Find("Unlit/Color"));
                    renderer.material.color = wolfColor;
                    wolfRenderers.Add(renderer);
                }
            }
            
            // 初始评估
            EvaluateFitness();
            UpdateLeaders();
        }
        
        /// <summary>
        /// 评估所有灰狼的适应度
        /// </summary>
        private void EvaluateFitness()
        {
            foreach (var wolf in wolves)
            {
                CalculateFitness(wolf);
            }
        }
        
        /// <summary>
        /// 计算单个灰狼的适应度
        /// </summary>
        private void CalculateFitness(WolfAgent wolf)
        {
            List<Vector3> path = wolf.GetCompletePath();
            float pathLength = 0;
            int collisions = 0;
            float smoothness = 0;
            
            // 计算路径长度和碰撞
            for (int i = 0; i < path.Count - 1; i++)
            {
                Vector3 from = path[i];
                Vector3 to = path[i + 1];
                float segmentLength = Vector3.Distance(from, to);
                pathLength += segmentLength;
                
                // 检查障碍物碰撞
                if (Physics.Linecast(from, to, obstacleLayer))
                {
                    collisions++;
                }
                
                // 计算路径平滑度（相邻线段的角度）
                if (i > 0)
                {
                    Vector3 prevDir = (from - path[i - 1]).normalized;
                    Vector3 currDir = (to - from).normalized;
                    smoothness += Vector3.Angle(prevDir, currDir);
                }
            }
            
            // 基础适应度（路径长度）
            float lengthFitness = 1 / (1 + pathLength);
            
            // 碰撞惩罚
            float collisionPenalty = 1 / (1 + collisions * parameters.collisionPenalty);
            
            // 平滑度奖励
            float smoothnessReward = 1;
            if (path.Count > 3)
            {
                smoothnessReward = 1 / (1 + smoothness / (path.Count - 2) * parameters.smoothnessWeight);
            }
            
            // 综合适应度
            wolf.Fitness = lengthFitness * collisionPenalty * smoothnessReward;
        }
        
        /// <summary>
        /// 更新狼群领导者（α, β, δ）
        /// </summary>
        private void UpdateLeaders()
        {
            // 按适应度排序
            var sortedWolves = new List<WolfAgent>(wolves);
            sortedWolves.Sort((a, b) => b.Fitness.CompareTo(a.Fitness));
            
            // 更新领导者
            alphaWolf = sortedWolves[0];
            betaWolf = sortedWolves[1];
            deltaWolf = sortedWolves[2];
        }
        
        /// <summary>
        /// 执行灰狼优化算法迭代
        /// </summary>
        private void PerformIteration()
        {
            // 更新控制参数a（随迭代次数线性减小）
            float a = 2 - currentIteration * (2f / parameters.maxIterations);
            
            foreach (var wolf in wolves)
            {
                // 跳过领导者，它们不更新位置
                if (wolf == alphaWolf || wolf == betaWolf || wolf == deltaWolf)
                    continue;
                    
                // 计算新位置（路径点）
                List<Vector3> newWaypoints = new List<Vector3>();
                
                for (int i = 0; i < wolf.Waypoints.Count; i++)
                {
                    // 确保索引在范围内（处理不同长度的路径）
                    int alphaIndex = Mathf.Min(i, alphaWolf.Waypoints.Count - 1);
                    int betaIndex = Mathf.Min(i, betaWolf.Waypoints.Count - 1);
                    int deltaIndex = Mathf.Min(i, deltaWolf.Waypoints.Count - 1);
                    
                    // 计算与领导者的距离
                    Vector3 D_alpha = Vector3.Distance(alphaWolf.Waypoints[alphaIndex], wolf.Waypoints[i]) * 
                                     (Vector3.one - 2 * UnityEngine.Random.insideUnitSphere);
                    Vector3 D_beta = Vector3.Distance(betaWolf.Waypoints[betaIndex], wolf.Waypoints[i]) * 
                                    (Vector3.one - 2 * UnityEngine.Random.insideUnitSphere);
                    Vector3 D_delta = Vector3.Distance(deltaWolf.Waypoints[deltaIndex], wolf.Waypoints[i]) * 
                                     (Vector3.one - 2 * UnityEngine.Random.insideUnitSphere);
                    
                    // 计算新位置
                    Vector3 X1 = alphaWolf.Waypoints[alphaIndex] - a * D_alpha;
                    Vector3 X2 = betaWolf.Waypoints[betaIndex] - a * D_beta;
                    Vector3 X3 = deltaWolf.Waypoints[deltaIndex] - a * D_delta;
                    
                    // 新位置是三个位置的平均值
                    Vector3 newWaypoint = (X1 + X2 + X3) / 3f;
                    
                    // 应用随机扰动（探索）
                    if (UnityEngine.Random.value < parameters.explorationRate)
                    {
                        newWaypoint += UnityEngine.Random.insideUnitSphere * parameters.explorationRange;
                    }
                    
                    newWaypoints.Add(newWaypoint);
                }
                
                // 应用变异
                if (UnityEngine.Random.value < parameters.mutationRate)
                {
                    MutateWaypoints(newWaypoints);
                }
                
                // 更新路径点
                wolf.Waypoints = newWaypoints;
            }
            
            // 评估新路径
            EvaluateFitness();
            UpdateLeaders();
            
            // 增加迭代计数
            currentIteration++;
        }
        
        /// <summary>
        /// 对路径点进行变异操作
        /// </summary>
        private void MutateWaypoints(List<Vector3> waypoints)
        {
            // 随机选择变异类型
            int mutationType = UnityEngine.Random.Range(0, 3);
            
            switch (mutationType)
            {
                case 0: // 随机改变一个路径点
                    if (waypoints.Count > 0)
                    {
                        int index = UnityEngine.Random.Range(0, waypoints.Count);
                        waypoints[index] += UnityEngine.Random.insideUnitSphere * parameters.mutationRange;
                    }
                    break;
                    
                case 1: // 添加一个新路径点
                    if (waypoints.Count < parameters.maxWaypoints)
                    {
                        int index = UnityEngine.Random.Range(0, waypoints.Count);
                        Vector3 newPoint = Vector3.Lerp(waypoints[index], 
                                                      waypoints[Mathf.Min(index + 1, waypoints.Count - 1)], 
                                                      0.5f);
                        newPoint += UnityEngine.Random.insideUnitSphere * parameters.mutationRange * 0.5f;
                        waypoints.Insert(index + 1, newPoint);
                    }
                    break;
                    
                case 2: // 移除一个路径点
                    if (waypoints.Count > parameters.minWaypoints)
                    {
                        int index = UnityEngine.Random.Range(0, waypoints.Count);
                        waypoints.RemoveAt(index);
                    }
                    break;
            }
        }
        
        /// <summary>
        /// 运行GWO算法
        /// </summary>
        public IEnumerator RunGWO(Action<List<Vector3>> onComplete)
        {
            if (isRunning) yield break;
            isRunning = true;
            
            // 初始化
            currentIteration = 0;
            InitializeWolves();
            UpdateVisualization();
            
            // 主循环
            while (currentIteration < parameters.maxIterations && isRunning)
            {
                // 执行一次迭代
                PerformIteration();
                
                // 更新UI和可视化
                controller?.UpdateIterationCount(currentIteration);
                UpdateVisualization();
                
                // 等待一帧
                yield return null;
            }
            
            isRunning = false;
            onComplete?.Invoke(alphaWolf?.GetCompletePath());
        }
        
        /// <summary>
        /// 停止算法
        /// </summary>
        public void StopGWO()
        {
            isRunning = false;
        }
        
        /// <summary>
        /// 重置算法
        /// </summary>
        public void ResetGWO()
        {
            StopGWO();
            currentIteration = 0;
            controller?.UpdateIterationCount(0);
            
            if (wolves != null)
            {
                wolves.Clear();
            }
            
            UpdateVisualization();
        }
        
        /// <summary>
        /// 设置起始点
        /// </summary>
        public void SetStartPoint(Vector3 point)
        {
            startPoint = point;
        }
        
        /// <summary>
        /// 设置目标点
        /// </summary>
        public void SetTargetPoint(Vector3 point)
        {
            targetPoint = point;
        }
        
        /// <summary>
        /// 更新路径可视化
        /// </summary>
        private void UpdateVisualization()
        {
            // 更新最佳路径
            if (alphaWolf != null)
            {
                List<Vector3> bestPath = alphaWolf.GetCompletePath();
                bestPathRenderer.positionCount = bestPath.Count;
                bestPathRenderer.SetPositions(bestPath.ToArray());
                bestPathRenderer.enabled = true;
            }
            
            // 更新所有狼的路径可视化
            if (visualizeAllWolves && wolves != null && wolfRenderers.Count == wolves.Count)
            {
                for (int i = 0; i < wolves.Count; i++)
                {
                    List<Vector3> path = wolves[i].GetCompletePath();
                    wolfRenderers[i].positionCount = path.Count;
                    wolfRenderers[i].SetPositions(path.ToArray());
                    
                    // 为领导者设置特殊颜色
                    if (wolves[i] == alphaWolf)
                        wolfRenderers[i].material.color = alphaColor;
                    else if (wolves[i] == betaWolf)
                        wolfRenderers[i].material.color = betaColor;
                    else if (wolves[i] == deltaWolf)
                        wolfRenderers[i].material.color = deltaColor;
                    else
                        wolfRenderers[i].material.color = wolfColor;
                }
            }
        }
    }
}
    