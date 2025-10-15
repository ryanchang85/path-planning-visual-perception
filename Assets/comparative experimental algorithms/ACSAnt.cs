using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACSPathfinding
{
    public class ACSAnt
    {
        // 蚂蚁的路径
        public List<ACSNode> Path { get; private set; }
        
        // 当前所在节点
        public ACSNode CurrentNode { get; private set; }
        
        // 上一个节点
        public ACSNode PreviousNode { get; private set; }
        
        // 路径长度
        public float PathLength { get; private set; }
        
        // 是否到达目标
        public bool ReachedTarget { get; private set; }
        
        // 禁忌表（已访问的节点）
        private HashSet<ACSNode>禁忌Table;
        
        // 目标节点
        private ACSNode targetNode;
        
        // 算法参数
        private ACSParameters parameters;

        /// <summary>
        /// 构造函数
        /// </summary>
        public ACSAnt(ACSNode startNode, ACSNode targetNode, ACSParameters parameters)
        {
            this.targetNode = targetNode;
            this.parameters = parameters;
            
            Path = new List<ACSNode>();
            禁忌Table = new HashSet<ACSNode>();
            
            Reset(startNode);
        }

        /// <summary>
        /// 重置蚂蚁状态
        /// </summary>
        public void Reset(ACSNode startNode)
        {
            Path.Clear();
            禁忌Table.Clear();
            
            CurrentNode = startNode;
            PreviousNode = null;
            Path.Add(startNode);
            禁忌Table.Add(startNode);
            
            PathLength = 0;
            ReachedTarget = CurrentNode == targetNode;
        }

        /// <summary>
        /// 选择下一个节点（ACS的核心决策）
        /// </summary>
        public ACSNode SelectNextNode(List<ACSNode> neighbors)
        {
            // 过滤掉禁忌表中的节点
            List<ACSNode> validNeighbors = new List<ACSNode>();
            foreach (var neighbor in neighbors)
            {
                if (!禁忌Table.Contains(neighbor))
                {
                    validNeighbors.Add(neighbor);
                }
            }
            
            if (validNeighbors.Count == 0)
            {
                return null; // 没有可用节点
            }
            
            // 检查是否有邻居是目标节点
            foreach (var neighbor in validNeighbors)
            {
                if (neighbor == targetNode)
                {
                    return neighbor; // 直接返回目标节点
                }
            }
            
            // ACS的伪随机比例选择策略
            float q = UnityEngine.Random.value;
            
            if (q <= parameters.q0)
            {
                //  exploitation: 选择启发式信息和信息素综合最优的节点
                return SelectBestNode(validNeighbors);
            }
            else
            {
                // exploration: 基于概率分布选择节点
                return SelectProbabilisticNode(validNeighbors);
            }
        }

        /// <summary>
        /// 选择最优节点（利用）
        /// </summary>
        private ACSNode SelectBestNode(List<ACSNode> neighbors)
        {
            ACSNode bestNode = null;
            float highestValue = -1;
            
            foreach (var node in neighbors)
            {
                // 计算评估值: (信息素)^α * (启发值)^β
                float value = Mathf.Pow(node.Pheromone, parameters.alpha) * 
                             Mathf.Pow(node.Heuristic, parameters.beta);
                             
                // 添加平滑度考虑
                if (PreviousNode != null && parameters.smoothnessWeight > 0)
                {
                    Vector3 prevDir = (CurrentNode.WorldPosition - PreviousNode.WorldPosition).normalized;
                    Vector3 nextDir = (node.WorldPosition - CurrentNode.WorldPosition).normalized;
                    float angle = Vector3.Angle(prevDir, nextDir);
                    float smoothnessFactor = Mathf.Cos(angle * Mathf.Deg2Rad);
                    
                    // 平滑度因子加权
                    value *= (1 + parameters.smoothnessWeight * smoothnessFactor);
                }
                
                if (value > highestValue)
                {
                    highestValue = value;
                    bestNode = node;
                }
            }
            
            return bestNode;
        }

        /// <summary>
        /// 基于概率分布选择节点（探索）
        /// </summary>
        private ACSNode SelectProbabilisticNode(List<ACSNode> neighbors)
        {
            // 计算总概率
            float total = 0;
            foreach (var node in neighbors)
            {
                total += Mathf.Pow(node.Pheromone, parameters.alpha) * 
                         Mathf.Pow(node.Heuristic, parameters.beta);
            }
            
            if (total <= 0)
            {
                // 总概率为零，随机选择
                return neighbors[UnityEngine.Random.Range(0, neighbors.Count)];
            }
            
            // 计算每个节点的选择概率
            List<float> probabilities = new List<float>();
            foreach (var node in neighbors)
            {
                float prob = (Mathf.Pow(node.Pheromone, parameters.alpha) * 
                             Mathf.Pow(node.Heuristic, parameters.beta)) / total;
                probabilities.Add(prob);
            }
            
            // 轮盘赌选择
            float randomValue = UnityEngine.Random.value;
            float cumulativeProbability = 0;
            
            for (int i = 0; i < neighbors.Count; i++)
            {
                cumulativeProbability += probabilities[i];
                if (randomValue <= cumulativeProbability)
                {
                    return neighbors[i];
                }
            }
            
            // 防止意外情况，返回最后一个节点
            return neighbors[neighbors.Count - 1];
        }

        /// <summary>
        /// 移动到下一个节点
        /// </summary>
        public void MoveToNextNode(ACSNode nextNode)
        {
            if (禁忌Table.Contains(nextNode))
            {
                return; // 已访问过的节点
            }
            
            // 更新路径信息
            PreviousNode = CurrentNode;
            CurrentNode = nextNode;
            
            Path.Add(nextNode);
            禁忌Table.Add(nextNode);
            
            // 更新路径长度
            PathLength += Vector3.Distance(PreviousNode.WorldPosition, CurrentNode.WorldPosition);
            
            // 检查是否到达目标
            ReachedTarget = CurrentNode == targetNode;
        }
    }
}
