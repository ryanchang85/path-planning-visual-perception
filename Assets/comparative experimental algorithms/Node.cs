using UnityEngine;

namespace ACO
{
    public class Node
    {
        // 节点在三维空间中的位置
        public Vector3 Position { get; private set; }
        
        // 节点的网格坐标
        public Vector3Int GridPosition { get; private set; }
        
        // 该节点是否可通行
        public bool IsWalkable { get; set; }
        
        // 该节点的信息素浓度
        public float Pheromone { get; set; }
        
        // 该节点的启发式信息（距离目标的估计成本）
        public float Heuristic { get; set; }
        
        // 相邻节点列表
        public Node[] Neighbors { get; set; }
        
        // 节点的高度代价（用于复杂地形）
        public float HeightCost { get; set; }
        
        public Node(Vector3 position, Vector3Int gridPosition, bool isWalkable)
        {
            Position = position;
            GridPosition = gridPosition;
            IsWalkable = isWalkable;
            Pheromone = 0;
            Heuristic = 0;
            Neighbors = new Node[0];
            HeightCost = 0;
        }
        
        // 计算到另一个节点的欧氏距离
        public float DistanceTo(Node other)
        {
            return Vector3.Distance(Position, other.Position);
        }
        
        // 重置节点的信息素
        public void ResetPheromone(float initialValue)
        {
            Pheromone = initialValue;
        }
        
        // 更新节点的启发式信息
        public void UpdateHeuristic(Node targetNode, ACOParameters parameters)
        {
            float distance = DistanceTo(targetNode);
            float heightDifference = Mathf.Abs(Position.y - targetNode.Position.y);
            
            // 综合距离和高度差计算启发式信息
            Heuristic = 1f / (distance * parameters.DistanceWeight + 
                              heightDifference * parameters.HeightWeight + 0.001f);
        }
    }
}
