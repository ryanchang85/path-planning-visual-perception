using UnityEngine;

namespace CurvaturePathfinding
{
    /// <summary>
    /// 路径节点类，存储网格中的一个节点及其属性
    /// </summary>
    public class PathNode
    {
        /// <summary>
        /// 网格位置
        /// </summary>
        public Vector3Int gridPosition;
        
        /// <summary>
        /// 世界位置
        /// </summary>
        public Vector3 worldPosition;
        
        /// <summary>
        /// 是否为障碍物
        /// </summary>
        public bool isObstacle;
        
        /// <summary>
        /// 高斯曲率值
        /// </summary>
        public float gaussianCurvature;
        
        /// <summary>
        /// 归一化的曲率值 [0, 1]
        /// </summary>
        public float normalizedCurvature;
        
        /// <summary>
        /// 视觉显著性 [0, 1]
        /// </summary>
        public float saliency;
        
        /// <summary>
        /// 路径成本因子（受显著性影响）
        /// </summary>
        public float pathCostFactor;
        
        /// <summary>
        /// 从起点到该节点的成本
        /// </summary>
        public float gCost;
        
        /// <summary>
        /// 从该节点到终点的估计成本
        /// </summary>
        public float hCost;
        
        /// <summary>
        /// 父节点（用于路径回溯）
        /// </summary>
        public PathNode parent;
        
        /// <summary>
        /// 总成本 (gCost + hCost)
        /// </summary>
        public float FCost => gCost + hCost;
    }
}
