using System.Collections.Generic;
using UnityEngine;

namespace GWOPathfinding
{
    public class WolfAgent
    {
        // 起始点和目标点
        private Vector3 startPoint;
        private Vector3 targetPoint;
        
        // 路径点列表
        public List<Vector3> Waypoints { get; set; }
        
        // 适应度值
        public float Fitness { get; set; }
        
        /// <summary>
        /// 构造函数：随机生成路径点
        /// </summary>
        public WolfAgent(Vector3 start, Vector3 target, int minWaypoints, int maxWaypoints, 
                         float maxStepDistance, float waypointRange)
        {
            startPoint = start;
            targetPoint = target;
            Fitness = 0;
            
            // 随机生成路径点数量
            int waypointCount = Random.Range(minWaypoints, maxWaypoints + 1);
            Waypoints = new List<Vector3>();
            
            // 生成路径点
            Vector3 lastPoint = startPoint;
            Vector3 directionToTarget = (targetPoint - startPoint).normalized;
            
            for (int i = 0; i < waypointCount; i++)
            {
                // 计算下一个路径点的大致方向
                Vector3 randomDir = Random.insideUnitSphere * 0.5f;
                Vector3 nextDir = (directionToTarget + randomDir).normalized;
                
                // 计算最大可能距离
                float remainingDistance = Vector3.Distance(lastPoint, targetPoint);
                float stepDistance = Mathf.Min(maxStepDistance, remainingDistance * 0.8f);
                
                // 随机距离
                stepDistance = Random.Range(stepDistance * 0.3f, stepDistance);
                
                // 计算下一个点
                Vector3 nextPoint = lastPoint + nextDir * stepDistance;
                
                // 添加随机偏移
                nextPoint += Random.insideUnitSphere * waypointRange * 0.2f;
                
                // 确保不会超出目标点太远
                if (Vector3.Distance(nextPoint, targetPoint) < maxStepDistance * 0.5f && i == waypointCount - 1)
                {
                    nextPoint = Vector3.Lerp(nextPoint, targetPoint, 0.5f);
                }
                
                Waypoints.Add(nextPoint);
                lastPoint = nextPoint;
            }
        }
        
        /// <summary>
        /// 复制构造函数
        /// </summary>
        public WolfAgent(WolfAgent other)
        {
            startPoint = other.startPoint;
            targetPoint = other.targetPoint;
            Waypoints = new List<Vector3>(other.Waypoints);
            Fitness = other.Fitness;
        }
        
        /// <summary>
        /// 获取完整路径（包含起始点和目标点）
        /// </summary>
        public List<Vector3> GetCompletePath()
        {
            List<Vector3> path = new List<Vector3>();
            path.Add(startPoint);
            path.AddRange(Waypoints);
            path.Add(targetPoint);
            return path;
        }
    }
}
    