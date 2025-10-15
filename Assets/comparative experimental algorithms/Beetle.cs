using System;
using System.Collections.Generic;
using UnityEngine;

namespace BASPathfinding
{
    public class Beetle
    {
        // 天牛的当前路径
        public List<Vector3> Path { get; private set; }
        
        // 适应度值（越小越好）
        public float Fitness { get; set; }
        
        // 随机方向向量（天牛朝向）
        private Vector3 randomDirection;
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public Beetle(List<Vector3> initialPath)
        {
            Path = new List<Vector3>(initialPath);
            Fitness = float.MaxValue;
            randomDirection = UnityEngine.Random.onUnitSphere;
        }
        
        /// <summary>
        /// 天牛移动（搜索新路径）
        /// </summary>
        public void Move(float stepSize, float antennaLength, Vector3 target)
        {
            // 复制当前路径进行修改
            List<Vector3> newPath = new List<Vector3>(Path);
            
            // 随机选择一个路径点进行修改（不修改起点和终点）
            if (newPath.Count > 2)
            {
                int pointIndex = UnityEngine.Random.Range(1, newPath.Count - 1);
                
                // 生成天牛触角方向（基于随机方向）
                Vector3 dir = randomDirection.normalized;
                
                // 计算两个触角的位置
                Vector3 leftAntenna = newPath[pointIndex] + dir * antennaLength * 0.5f;
                Vector3 rightAntenna = newPath[pointIndex] - dir * antennaLength * 0.5f;
                
                // 评估两个触角位置的优劣（距离目标越近越好）
                float leftFitness = Vector3.Distance(leftAntenna, target);
                float rightFitness = Vector3.Distance(rightAntenna, target);
                
                // 确定移动方向
                Vector3 moveDir = (leftFitness < rightFitness) ? dir : -dir;
                
                // 加入目标方向引导
                Vector3 toTargetDir = (target - newPath[pointIndex]).normalized;
                moveDir = (moveDir + toTargetDir * 0.3f).normalized;
                
                // 计算新位置
                Vector3 newPosition = newPath[pointIndex] + moveDir * stepSize;
                
                // 应用移动
                newPath[pointIndex] = newPosition;
                
                // 有一定概率添加新的路径点
                if (UnityEngine.Random.value < 0.1f && newPath.Count < 15)
                {
                    int insertIndex = UnityEngine.Random.Range(1, newPath.Count - 1);
                    Vector3 insertPoint = Vector3.Lerp(newPath[insertIndex], newPath[insertIndex + 1], 0.5f);
                    newPath.Insert(insertIndex + 1, insertPoint);
                }
                
                // 有一定概率移除冗余路径点
                if (UnityEngine.Random.value < 0.05f && newPath.Count > 4)
                {
                    int removeIndex = UnityEngine.Random.Range(1, newPath.Count - 1);
                    newPath.RemoveAt(removeIndex);
                }
            }
            
            // 更新路径
            Path = newPath;
            
            // 轻微调整天牛朝向，增加探索多样性
            randomDirection = (randomDirection + UnityEngine.Random.onUnitSphere * 0.1f).normalized;
        }
    }
}
