using UnityEngine;

namespace ACSPathfinding
{
    public class ACSNode
    {
        // 节点的世界位置
        public Vector3 WorldPosition { get; private set; }
        
        // 节点在网格中的坐标
        public int X { get; private set; }
        public int Y { get; private set; }
        public int Z { get; private set; }
        
        // 是否为障碍物
        public bool IsObstacle { get; private set; }
        
        // 信息素浓度
        public float Pheromone { get; set; }
        
        // 启发式信息（到目标的启发值）
        public float Heuristic { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ACSNode(Vector3 worldPosition, int x, int y, int z, bool isObstacle)
        {
            WorldPosition = worldPosition;
            X = x;
            Y = y;
            Z = z;
            IsObstacle = isObstacle;
            
            Pheromone = 0;
            Heuristic = 0;
        }

        /// <summary>
        /// 重写ToString方法，方便调试
        /// </summary>
        public override string ToString()
        {
            return $"Node ({X}, {Y}, {Z}) - Pheromone: {Pheromone:F4}, Heuristic: {Heuristic:F4}";
        }
    }
}
