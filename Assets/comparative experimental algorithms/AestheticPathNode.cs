using UnityEngine;

namespace AestheticPathfinding
{
    /// <summary>
    /// 美学路径节点类，存储网格中的一个节点及其属性
    /// </summary>
    public class AestheticPathNode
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
        /// 建筑可见性分数 [0, 1]
        /// </summary>
        public float visibilityScore;
        
        /// <summary>
        /// 综合美学分数 [0, 1]
        /// </summary>
        public float aestheticScore;
        
        /// <summary>
        /// 路径成本因子（受美学分数影响）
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
        public AestheticPathNode parent;
        
        /// <summary>
        /// 总成本 (gCost + hCost)
        /// </summary>
        public float FCost => gCost + hCost;
    }
}
