using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BASPathfinding
{
    public class BASManager : MonoBehaviour
    {
        public BASParameters parameters = new BASParameters();
        public BASController controller;
        
        private Vector3 startPoint;
        private Vector3 targetPoint;
        private List<Beetle> beetles;
        private List<Vector3> bestPath;
        private float bestFitness = float.MaxValue;
        
        // 可视化组件
        private LineRenderer bestPathRenderer;
        private List<LineRenderer> beetleRenderers = new List<LineRenderer>();
        private GameObject startMarker;
        private GameObject targetMarker;
        
        private bool isRunning = false;
        
        private void Awake()
        {
            // 初始化路径渲染器
            bestPathRenderer = gameObject.AddComponent<LineRenderer>();
            bestPathRenderer.enabled = false;
            bestPathRenderer.widthMultiplier = parameters.pathWidth;
            bestPathRenderer.positionCount = 0;
            bestPathRenderer.material = new Material(Shader.Find("Unlit/Color"));
            bestPathRenderer.material.color = parameters.bestPathColor;
            
            // 创建起始点和目标点标记
            startMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            startMarker.transform.localScale = Vector3.one * 0.5f;
            startMarker.GetComponent<Renderer>().material.color = parameters.startColor;
            startMarker.name = "StartMarker";
            
            targetMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            targetMarker.transform.localScale = Vector3.one * 0.5f;
            targetMarker.GetComponent<Renderer>().material.color = parameters.targetColor;
            targetMarker.name = "TargetMarker";
        }
        
        private void Start()
        {
            // 如果没有指定控制器，尝试在场景中查找
            if (controller == null)
            {
                controller = FindObjectOfType<BASController>();
            }
            
            // 初始化起始点和目标点
            SetStartPoint(transform.position - new Vector3(0, 0, 10));
            SetTargetPoint(transform.position + new Vector3(0, 0, 10));
        }
        
        /// <summary>
        /// 设置起始点
        /// </summary>
        public void SetStartPoint(Vector3 position)
        {
            startPoint = position;
            startMarker.transform.position = position;
        }
        
        /// <summary>
        /// 设置目标点
        /// </summary>
        public void SetTargetPoint(Vector3 position)
        {
            targetPoint = position;
            targetMarker.transform.position = position;
        }
        
        /// <summary>
        /// 运行天牛须搜索算法
        /// </summary>
        public IEnumerator RunBAS(Action<List<Vector3>> onComplete)
        {
            // 验证起始点和目标点
            if (startPoint == targetPoint)
            {
                Debug.Log("起始点和目标点相同！");
                onComplete?.Invoke(new List<Vector3> { startPoint });
                yield break;
            }
            
            isRunning = true;
            bestFitness = float.MaxValue;
            bestPath = new List<Vector3>();
            
            // 初始化天牛种群
            InitializeBeetles();
            
            // 初始化渲染器
            InitializeRenderers();
            
            // 主循环
            for (int iter = 0; iter < parameters.maxIterations && isRunning; iter++)
            {
                // 更新控制器迭代计数
                controller?.UpdateIterationCount(iter);
                
                // 计算当前步长（随迭代减小）
                float currentStepSize = parameters.initialStepSize * 
                                      Mathf.Pow(parameters.stepDecayRate, iter);
                
                // 每只天牛进行搜索
                foreach (var beetle in beetles)
                {
                    // 天牛移动
                    beetle.Move(currentStepSize, parameters.antennaLength, targetPoint);
                    
                    // 评估新路径
                    float fitness = EvaluateFitness(beetle.Path);
                    beetle.Fitness = fitness;
                    
                    // 更新最优路径
                    if (fitness < bestFitness)
                    {
                        bestFitness = fitness;
                        bestPath = new List<Vector3>(beetle.Path);
                    }
                }
                
                // 可视化更新
                UpdateVisualization();
                
                // 检查是否找到足够好的解
                if (bestPath.Count > 0 && 
                    Vector3.Distance(bestPath[bestPath.Count - 1], targetPoint) < parameters.targetThreshold)
                {
                    Debug.Log($"提前收敛，迭代次数: {iter}");
                    break;
                }
                
                yield return null; // 等待下一帧
            }
            
            // 平滑最终路径
            if (bestPath != null && bestPath.Count > 0)
            {
                bestPath = SmoothPath(bestPath);
            }
            
            // 更新最终可视化
            UpdateVisualization();
            
            // 算法完成回调
            onComplete?.Invoke(bestPath);
            isRunning = false;
        }
        
        /// <summary>
        /// 初始化天牛种群
        /// </summary>
        private void InitializeBeetles()
        {
            beetles = new List<Beetle>();
            
            for (int i = 0; i < parameters.beetleCount; i++)
            {
                // 生成初始路径点
                List<Vector3> initialPath = GenerateInitialPath();
                beetles.Add(new Beetle(initialPath));
            }
        }
        
        /// <summary>
        /// 生成初始路径
        /// </summary>
        private List<Vector3> GenerateInitialPath()
        {
            List<Vector3> path = new List<Vector3>();
            path.Add(startPoint);
            
            // 生成路径点
            int waypointCount = Random.Range(parameters.minWaypoints, parameters.maxWaypoints + 1);
            Vector3 current = startPoint;
            Vector3 direction = (targetPoint - startPoint).normalized;
            
            for (int i = 0; i < waypointCount; i++)
            {
                // 计算剩余距离
                float remainingDistance = Vector3.Distance(current, targetPoint);
                if (remainingDistance < parameters.minStepDistance)
                    break;
                    
                // 随机步长
                float step = Random.Range(parameters.minStepDistance, 
                                         Mathf.Min(parameters.maxStepDistance, remainingDistance * 0.8f));
                
                // 添加随机偏移
                Vector3 randomOffset = Random.insideUnitSphere * parameters.waypointRange;
                randomOffset.y *= parameters.heightInfluence; // 减少Y方向的随机偏移
                
                // 计算新点
                Vector3 nextPoint = current + direction * step + randomOffset;
                path.Add(nextPoint);
                current = nextPoint;
            }
            
            // 确保最后一个点接近目标
            if (Vector3.Distance(current, targetPoint) > parameters.targetThreshold)
            {
                path.Add(targetPoint);
            }
            
            return path;
        }
        
        /// <summary>
        /// 评估路径适应度
        /// </summary>
        private float EvaluateFitness(List<Vector3> path)
        {
            if (path.Count < 2)
                return float.MaxValue;
                
            float fitness = 0;
            float pathLength = 0;
            
            // 计算路径长度和碰撞惩罚
            for (int i = 0; i < path.Count - 1; i++)
            {
                Vector3 from = path[i];
                Vector3 to = path[i + 1];
                float segmentLength = Vector3.Distance(from, to);
                pathLength += segmentLength;
                
                // 检查路径段是否与障碍物碰撞
                if (CheckCollision(from, to))
                {
                    fitness += segmentLength * parameters.collisionPenalty;
                }
                else
                {
                    fitness += segmentLength;
                }
                
                // 添加平滑度惩罚（转角过大）
                if (i > 0)
                {
                    Vector3 prevDir = (from - path[i - 1]).normalized;
                    Vector3 currDir = (to - from).normalized;
                    float angle = Vector3.Angle(prevDir, currDir);
                    fitness += angle * parameters.smoothnessWeight * 0.01f;
                }
            }
            
            // 添加目标接近度奖励
            float distanceToTarget = Vector3.Distance(path[path.Count - 1], targetPoint);
            fitness += distanceToTarget * parameters.targetProximityWeight;
            
            return fitness;
        }
        
        /// <summary>
        /// 检查两点之间是否有碰撞
        /// </summary>
        private bool CheckCollision(Vector3 from, Vector3 to)
        {
            float distance = Vector3.Distance(from, to);
            int steps = Mathf.Max(2, Mathf.RoundToInt(distance / parameters.collisionCheckInterval));
            
            for (int i = 1; i < steps; i++)
            {
                Vector3 point = Vector3.Lerp(from, to, (float)i / steps);
                
                if (Physics.CheckSphere(point, parameters.collisionCheckRadius, parameters.obstacleLayer))
                {
                    return true;
                }
            }
            
            // 检查终点
            if (Physics.CheckSphere(to, parameters.collisionCheckRadius, parameters.obstacleLayer))
            {
                return true;
            }
            
            return false;
        }
        
        /// <summary>
        /// 平滑路径
        /// </summary>
        private List<Vector3> SmoothPath(List<Vector3> path)
        {
            if (path.Count <= 3)
                return path;
                
            List<Vector3> smoothed = new List<Vector3>();
            smoothed.Add(path[0]); // 保留起点
            
            // 对中间点进行平滑处理
            for (int i = 1; i < path.Count - 1; i++)
            {
                Vector3 prev = path[i - 1];
                Vector3 curr = path[i];
                Vector3 next = path[i + 1];
                
                // 简单加权平均平滑
                Vector3 smoothedPoint = (prev * 0.2f + curr * 0.6f + next * 0.2f);
                smoothed.Add(smoothedPoint);
            }
            
            smoothed.Add(path[path.Count - 1]); // 保留终点
            return smoothed;
        }
        
        /// <summary>
        /// 初始化渲染器
        /// </summary>
        private void InitializeRenderers()
        {
            // 清除现有渲染器
            foreach (var renderer in beetleRenderers)
            {
                Destroy(renderer);
            }
            beetleRenderers.Clear();
            
            // 为每只天牛创建渲染器
            if (parameters.visualizeAllBeetles)
            {
                for (int i = 0; i < beetles.Count; i++)
                {
                    GameObject go = new GameObject($"BeetleRenderer_{i}");
                    go.transform.parent = transform;
                    LineRenderer lr = go.AddComponent<LineRenderer>();
                    lr.widthMultiplier = parameters.pathWidth * 0.5f;
                    lr.positionCount = 0;
                    lr.material = new Material(Shader.Find("Unlit/Color"));
                    lr.material.color = parameters.beetlePathColor;
                    beetleRenderers.Add(lr);
                }
            }
        }
        
        /// <summary>
        /// 更新可视化
        /// </summary>
        private void UpdateVisualization()
        {
            // 更新最佳路径
            if (bestPath != null && bestPath.Count > 0)
            {
                bestPathRenderer.enabled = true;
                bestPathRenderer.positionCount = bestPath.Count;
                bestPathRenderer.SetPositions(bestPath.ToArray());
            }
            
            // 更新所有天牛路径
            if (parameters.visualizeAllBeetles && beetles != null && beetleRenderers.Count == beetles.Count)
            {
                for (int i = 0; i < beetles.Count; i++)
                {
                    beetleRenderers[i].positionCount = beetles[i].Path.Count;
                    beetleRenderers[i].SetPositions(beetles[i].Path.ToArray());
                }
            }
        }
        
        /// <summary>
        /// 停止BAS算法
        /// </summary>
        public void StopBAS()
        {
            isRunning = false;
        }
        
        /// <summary>
        /// 重置BAS算法
        /// </summary>
        public void ResetBAS()
        {
            isRunning = false;
            bestFitness = float.MaxValue;
            bestPath?.Clear();
            
            // 重置渲染器
            bestPathRenderer.enabled = false;
            bestPathRenderer.positionCount = 0;
            
            foreach (var renderer in beetleRenderers)
            {
                renderer.positionCount = 0;
            }
        }
        
        // 绘制Gizmos辅助线
        private void OnDrawGizmos()
        {
            if (bestPath != null && bestPath.Count > 1)
            {
                Gizmos.color = parameters.gizmoColor;
                for (int i = 0; i < bestPath.Count - 1; i++)
                {
                    Gizmos.DrawLine(bestPath[i], bestPath[i + 1]);
                }
            }
        }
    }
}
