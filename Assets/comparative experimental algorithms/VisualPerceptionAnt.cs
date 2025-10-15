using System;
using System.Collections.Generic;
using UnityEngine;

namespace VPPFA
{
    public class VisualPerceptionAnt
    {
        // 蚂蚁的路径
        public List<Vector3> Path { get; private set; }
        
        // 路径长度
        public float PathLength { get; private set; }
        
        // 是否到达目标
        public bool ReachedTarget { get; private set; }
        
        // 当前方向
        public Vector3 CurrentDirection { get; private set; }
        
        // 当前感知范围
        public float CurrentPerceptionRange { get; private set; }
        
        // 已访问的位置（用于避免循环）
        private HashSet<Vector3Int> visitedPositions = new HashSet<Vector3Int>();
        
        /// <summary>
        /// 重置蚂蚁状态
        /// </summary>
        public void Reset(Vector3 startPoint)
        {
            Path = new List<Vector3> { startPoint };
            PathLength = 0;
            ReachedTarget = false;
            visitedPositions.Clear();
            
            // 添加起始点到已访问集合
            Vector3Int startGridPos = GetGridPosition(startPoint, 1.0f); // 1.0f网格大小用于循环检测
            visitedPositions.Add(startGridPos);
            
            // 初始方向为随机方向
            CurrentDirection = UnityEngine.Random.onUnitSphere;
            CurrentDirection.y = 0; // 初始在水平面上
            if (CurrentDirection.sqrMagnitude < 0.01f)
            {
                CurrentDirection = Vector3.forward;
            }
            CurrentDirection.Normalize();
        }
        
        /// <summary>
        /// 搜索路径
        /// </summary>
        public void SearchPath(Vector3 target, LayerMask obstacleLayer, 
                              VisualPerceptionPFAParameters parameters, 
                              Dictionary<Vector3Int, float> pheromoneMap)
        {
            Vector3 currentPosition = Path[0];
            int steps = 0;
            
            // 继续搜索直到到达目标或达到最大步数
            while (steps < parameters.maxStepsPerAnt)
            {
                // 检查是否到达目标
                if (Vector3.Distance(currentPosition, target) < parameters.targetReachDistance)
                {
                    Path.Add(target);
                    PathLength += Vector3.Distance(currentPosition, target);
                    ReachedTarget = true;
                    break;
                }
                
                // 视觉感知 - 检测前方障碍物
                List<ObstacleInfo> perceivedObstacles = PerceiveObstacles(currentPosition, obstacleLayer, parameters);
                
                // 计算势场力
                Vector3 totalForce = CalculateTotalForce(currentPosition, target, perceivedObstacles, 
                                                       parameters, pheromoneMap);
                
                // 确定下一步位置
                Vector3 nextPosition = currentPosition + totalForce.normalized * parameters.stepSize;
                
                // 检查下一步是否为障碍物
                if (IsPositionObstacle(nextPosition, obstacleLayer, parameters.obstacleCheckRadius))
                {
                    // 如果是障碍物，尝试寻找替代位置
                    bool foundAlternative = false;
                    for (int i = 1; i <= 5; i++)
                    {
                        // 围绕原方向旋转寻找替代方向
                        float angle = i * 15f;
                        Vector3 leftDir = Quaternion.Euler(0, angle, 0) * totalForce.normalized;
                        Vector3 rightDir = Quaternion.Euler(0, -angle, 0) * totalForce.normalized;
                        
                        Vector3 leftPos = currentPosition + leftDir * parameters.stepSize * 0.5f;
                        Vector3 rightPos = currentPosition + rightDir * parameters.stepSize * 0.5f;
                        
                        if (!IsPositionObstacle(leftPos, obstacleLayer, parameters.obstacleCheckRadius))
                        {
                            nextPosition = leftPos;
                            foundAlternative = true;
                            break;
                        }
                        else if (!IsPositionObstacle(rightPos, obstacleLayer, parameters.obstacleCheckRadius))
                        {
                            nextPosition = rightPos;
                            foundAlternative = true;
                            break;
                        }
                    }
                    
                    if (!foundAlternative)
                    {
                        // 如果找不到替代位置，随机选择一个方向
                        Vector3 randomDir = UnityEngine.Random.onUnitSphere;
                        randomDir.y = 0;
                        randomDir.Normalize();
                        nextPosition = currentPosition + randomDir * parameters.stepSize * 0.5f;
                    }
                }
                
                // 检查是否已访问过这个位置（避免循环）
                Vector3Int nextGridPos = GetGridPosition(nextPosition, parameters.loopCheckGridSize);
                if (visitedPositions.Contains(nextGridPos))
                {
                    // 如果已访问，尝试随机偏移
                    Vector3 randomOffset = UnityEngine.Random.insideUnitSphere * parameters.stepSize * 0.5f;
                    randomOffset.y = 0; // 保持在同一高度平面
                    nextPosition += randomOffset;
                    nextGridPos = GetGridPosition(nextPosition, parameters.loopCheckGridSize);
                    
                    // 如果仍然循环，终止路径搜索
                    if (visitedPositions.Contains(nextGridPos))
                    {
                        break;
                    }
                }
                
                // 添加到已访问集合
                visitedPositions.Add(nextGridPos);
                
                // 更新当前方向
                CurrentDirection = (nextPosition - currentPosition).normalized;
                
                // 更新感知范围（如果启用动态范围）
                if (parameters.useDynamicViewRange)
                {
                    UpdateDynamicPerceptionRange(perceivedObstacles, parameters);
                }
                else
                {
                    CurrentPerceptionRange = parameters.perceptionRange;
                }
                
                // 添加到路径
                Path.Add(nextPosition);
                PathLength += Vector3.Distance(currentPosition, nextPosition);
                currentPosition = nextPosition;
                
                steps++;
            }
        }
        
        /// <summary>
        /// 视觉感知 - 检测障碍物
        /// </summary>
        private List<ObstacleInfo> PerceiveObstacles(Vector3 position, LayerMask obstacleLayer, 
                                                  VisualPerceptionPFAParameters parameters)
        {
            List<ObstacleInfo> obstacles = new List<ObstacleInfo>();
            
            // 计算视野角度的半角
            float halfAngle = parameters.viewAngle * 0.5f * Mathf.Deg2Rad;
            
            // 如果启用动态视野范围，使用当前感知范围，否则使用参数中的固定值
            float perceptionRange = parameters.useDynamicViewRange ? CurrentPerceptionRange : parameters.perceptionRange;
            
            // 使用射线检测感知范围内的障碍物
            if (parameters.useRayPerception)
            {
                // 发射多条射线模拟视觉感知
                int rayCount = parameters.raysPerPerception;
                for (int i = 0; i < rayCount; i++)
                {
                    // 计算射线角度（从-半角到+半角）
                    float angle = halfAngle * (i / (float)(rayCount - 1) * 2 - 1);
                    Vector3 rayDirection = Quaternion.Euler(0, angle * Mathf.Rad2Deg, 0) * CurrentDirection;
                    
                    // 发射射线
                    if (Physics.Raycast(position, rayDirection, out RaycastHit hit, perceptionRange, obstacleLayer))
                    {
                        obstacles.Add(new ObstacleInfo 
                        { 
                            position = hit.point,
                            distance = hit.distance,
                            direction = rayDirection
                        });
                    }
                }
            }
            // 使用球形检测感知范围内的障碍物
            else
            {
                Collider[] colliders = Physics.OverlapSphere(position, perceptionRange, obstacleLayer);
                foreach (var collider in colliders)
                {
                    Vector3 obstaclePos = collider.ClosestPoint(position);
                    Vector3 dirToObstacle = (obstaclePos - position).normalized;
                    
                    // 检查是否在视野范围内
                    float angleToObstacle = Vector3.Angle(CurrentDirection, dirToObstacle);
                    if (angleToObstacle <= parameters.viewAngle * 0.5f)
                    {
                        float distance = Vector3.Distance(position, obstaclePos);
                        obstacles.Add(new ObstacleInfo
                        {
                            position = obstaclePos,
                            distance = distance,
                            direction = dirToObstacle
                        });
                    }
                }
            }
            
            return obstacles;
        }
        
        /// <summary>
        /// 更新动态感知范围
        /// </summary>
        private void UpdateDynamicPerceptionRange(List<ObstacleInfo> obstacles, VisualPerceptionPFAParameters parameters)
        {
            if (obstacles.Count == 0)
            {
                // 如果没有检测到障碍物，增加感知范围
                CurrentPerceptionRange = Mathf.Min(CurrentPerceptionRange + parameters.perceptionRangeStep, 
                                                  parameters.maxPerceptionRange);
            }
            else
            {
                // 如果检测到障碍物，减小感知范围
                CurrentPerceptionRange = Mathf.Max(CurrentPerceptionRange - parameters.perceptionRangeStep * 2, 
                                                  parameters.minPerceptionRange);
            }
        }
        
        /// <summary>
        /// 计算总作用力（吸引力 + 排斥力 + 信息素引导力）
        /// </summary>
        private Vector3 CalculateTotalForce(Vector3 currentPosition, Vector3 target, 
                                          List<ObstacleInfo> obstacles,
                                          VisualPerceptionPFAParameters parameters,
                                          Dictionary<Vector3Int, float> pheromoneMap)
        {
            // 目标吸引力
            Vector3 attractionForce = CalculateAttractionForce(currentPosition, target, parameters);
            
            // 障碍物排斥力
            Vector3 repulsionForce = CalculateRepulsionForce(currentPosition, obstacles, parameters);
            
            // 信息素引导力
            Vector3 pheromoneForce = CalculatePheromoneForce(currentPosition, target, parameters, pheromoneMap);
            
            // 随机扰动（探索）
            Vector3 randomForce = UnityEngine.Random.onUnitSphere * parameters.randomnessFactor;
            randomForce.y = 0; // 保持在水平面上
            
            // 计算总力
            Vector3 totalForce = 
                attractionForce * parameters.attractionWeight +
                repulsionForce * parameters.repulsionWeight +
                pheromoneForce * parameters.pheromoneWeight +
                randomForce;
            
            // 可以添加路径平滑力，使路径更平滑
            if (Path.Count > 1)
            {
                Vector3 smoothForce = CalculateSmoothnessForce(currentPosition, parameters);
                totalForce += smoothForce * parameters.smoothnessWeight;
            }
            
            return totalForce;
        }
        
        /// <summary>
        /// 计算目标吸引力
        /// </summary>
        private Vector3 CalculateAttractionForce(Vector3 currentPosition, Vector3 target, 
                                               VisualPerceptionPFAParameters parameters)
        {
            Vector3 direction = (target - currentPosition).normalized;
            float distance = Vector3.Distance(currentPosition, target);
            
            // 吸引力与距离成正比（或使用其他函数）
            return direction * Mathf.Min(distance, parameters.maxAttractionDistance) * parameters.attractionCoefficient;
        }
        
        /// <summary>
        /// 计算障碍物排斥力
        /// </summary>
        private Vector3 CalculateRepulsionForce(Vector3 currentPosition, List<ObstacleInfo> obstacles, 
                                              VisualPerceptionPFAParameters parameters)
        {
            Vector3 totalRepulsion = Vector3.zero;
            
            foreach (var obstacle in obstacles)
            {
                // 排斥力与距离成反比（距离越近排斥力越大）
                float distanceFactor = Mathf.Clamp01(1 - (obstacle.distance / parameters.obstacleInfluenceRange));
                float repulsionStrength = (1 / (obstacle.distance + 0.01f)) * parameters.repulsionCoefficient * distanceFactor;
                
                // 排斥方向：从障碍物指向外
                Vector3 repulsionDirection = -obstacle.direction;
                
                // 添加向上的分量，避免与地面障碍物纠缠
                if (obstacle.position.y < currentPosition.y + 0.5f)
                {
                    repulsionDirection.y += 0.3f;
                    repulsionDirection.Normalize();
                }
                
                totalRepulsion += repulsionDirection * repulsionStrength;
            }
            
            return totalRepulsion;
        }
        
        /// <summary>
        /// 计算信息素引导力
        /// </summary>
        private Vector3 CalculatePheromoneForce(Vector3 currentPosition, Vector3 target, 
                                              VisualPerceptionPFAParameters parameters,
                                              Dictionary<Vector3Int, float> pheromoneMap)
        {
            Vector3 pheromoneForce = Vector3.zero;
            
            // 检查周围网格点的信息素
            int checkRange = parameters.pheromoneCheckRange;
            for (int x = -checkRange; x <= checkRange; x++)
            {
                for (int z = -checkRange; z <= checkRange; z++)
                {
                    // 只检查当前位置周围的点
                    if (x == 0 && z == 0) continue;
                    
                    // 计算网格位置
                    Vector3Int currentGridPos = GetGridPosition(currentPosition, parameters.pheromoneGridSize);
                    Vector3Int neighborGridPos = new Vector3Int(
                        currentGridPos.x + x,
                        currentGridPos.y,
                        currentGridPos.z + z
                    );
                    
                    // 如果该位置有信息素
                    if (pheromoneMap.TryGetValue(neighborGridPos, out float pheromoneAmount))
                    {
                        // 计算该网格点的世界位置
                        Vector3 neighborWorldPos = new Vector3(
                            neighborGridPos.x * parameters.pheromoneGridSize,
                            currentPosition.y, // 保持相同高度
                            neighborGridPos.z * parameters.pheromoneGridSize
                        );
                        
                        // 计算方向和距离
                        Vector3 directionToNeighbor = (neighborWorldPos - currentPosition).normalized;
                        float distance = Vector3.Distance(currentPosition, neighborWorldPos);
                        
                        // 信息素影响力随距离衰减
                        float distanceFactor = 1 / (distance + 1);
                        
                        // 添加到信息素力
                        pheromoneForce += directionToNeighbor * pheromoneAmount * distanceFactor;
                    }
                }
            }
            
            return pheromoneForce.normalized;
        }
        
        /// <summary>
        /// 计算路径平滑力
        /// </summary>
        private Vector3 CalculateSmoothnessForce(Vector3 currentPosition, VisualPerceptionPFAParameters parameters)
        {
            // 基于前一步的方向计算平滑力，使路径转折更小
            Vector3 previousDirection = (currentPosition - Path[Path.Count - 2]).normalized;
            return previousDirection;
        }
        
        /// <summary>
        /// 检查位置是否为障碍物
        /// </summary>
        private bool IsPositionObstacle(Vector3 position, LayerMask obstacleLayer, float checkRadius)
        {
            // 使用球形检测检查是否有障碍物
            return Physics.CheckSphere(position, checkRadius, obstacleLayer);
        }
        
        /// <summary>
        /// 将世界位置转换为网格位置（用于循环检测）
        /// </summary>
        private Vector3Int GetGridPosition(Vector3 worldPosition, float gridSize)
        {
            return new Vector3Int(
                Mathf.RoundToInt(worldPosition.x / gridSize),
                Mathf.RoundToInt(worldPosition.y / gridSize),
                Mathf.RoundToInt(worldPosition.z / gridSize)
            );
        }
    }
    
    /// <summary>
    /// 障碍物信息类
    /// </summary>
    public class ObstacleInfo
    {
        public Vector3 position;    // 障碍物位置
        public float distance;      // 距离当前位置的距离
        public Vector3 direction;   // 从当前位置到障碍物的方向
    }
}
