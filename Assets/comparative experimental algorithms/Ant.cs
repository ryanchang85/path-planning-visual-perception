using System;
using System.Collections.Generic;
using UnityEngine;

namespace ACO
{
    public class Ant
    {
        // 蚂蚁当前所在的节点
        public Node CurrentNode { get; private set; }
        
        // 蚂蚁已经访问过的节点
        public HashSet<Node> VisitedNodes { get; private set; }
        
        // 蚂蚁找到的路径
        public List<Node> Path { get; private set; }
        
        // 路径的总长度
        public float PathLength { get; private set; }
        
        // 路径是否有效（到达目标）
        public bool PathValid { get; private set; }
        
        public Ant()
        {
            VisitedNodes = new HashSet<Node>();
            Path = new List<Node>();
            PathLength = 0;
            PathValid = false;
        }
        
        // 初始化蚂蚁的位置
        public void Initialize(Node startNode)
        {
            CurrentNode = startNode;
            VisitedNodes.Clear();
            Path.Clear();
            PathLength = 0;
            PathValid = false;
            
            VisitedNodes.Add(startNode);
            Path.Add(startNode);
        }
        
        // 选择下一个要移动的节点
        public Node SelectNextNode(ACOParameters parameters, Node targetNode)
        {
            // 计算每个相邻节点的选择概率
            Dictionary<Node, float> probabilities = new Dictionary<Node, float>();
            float totalProbability = 0f;
            
            foreach (Node neighbor in CurrentNode.Neighbors)
            {
                // 跳过不可通行的节点或已访问的节点（如果不允许回溯）
                if (!neighbor.IsWalkable || 
                    (!parameters.AllowBacktracking && VisitedNodes.Contains(neighbor)))
                {
                    continue;
                }
                
                // 计算选择概率：信息素^alpha * 启发式信息^beta
                float pheromoneFactor = Mathf.Pow(neighbor.Pheromone, parameters.Alpha);
                float heuristicFactor = Mathf.Pow(neighbor.Heuristic, parameters.Beta);
                float probability = pheromoneFactor * heuristicFactor;
                
                probabilities[neighbor] = probability;
                totalProbability += probability;
            }
            
            // 如果没有可选择的节点，返回null
            if (probabilities.Count == 0 || totalProbability <= 0)
                return null;
            
            // 轮盘赌选择法选择下一个节点
            float randomValue = UnityEngine.Random.Range(0f, totalProbability);
            float cumulativeProbability = 0f;
            
            foreach (var pair in probabilities)
            {
                cumulativeProbability += pair.Value;
                if (cumulativeProbability >= randomValue)
                {
                    return pair.Key;
                }
            }
            
            // 理论上不会到达这里，返回最后一个节点作为 fallback
            return probabilities.Keys.GetEnumerator().Current;
        }
        
        // 移动到下一个节点
        public bool MoveToNextNode(ACOParameters parameters, Node targetNode)
        {
            Node nextNode = SelectNextNode(parameters, targetNode);
            
            if (nextNode == null)
                return false;
            
            // 更新路径信息
            PathLength += CurrentNode.DistanceTo(nextNode);
            CurrentNode = nextNode;
            Path.Add(nextNode);
            VisitedNodes.Add(nextNode);
            
            // 检查是否到达目标节点
            if (nextNode == targetNode)
            {
                PathValid = true;
                return false; // 已到达目标，不再继续移动
            }
            
            // 检查路径长度是否超过限制
            if (Path.Count >= parameters.MaxPathLength)
            {
                return false;
            }
            
            return true;
        }
        
        // 构建完整路径
        public void BuildPath(ACOParameters parameters, Node targetNode)
        {
            while (MoveToNextNode(parameters, targetNode))
            {
                // 持续移动直到到达目标或无法继续
            }
        }
        
        // 在路径上沉积信息素
        public void DepositPheromone(float Q)
        {
            if (PathLength <= 0 || !PathValid)
                return;
            
            // 信息素沉积量与路径长度成反比
            float pheromoneToDeposit = Q / PathLength;
            
            foreach (Node node in Path)
            {
                node.Pheromone += pheromoneToDeposit;
            }
        }
    }
}
