using UnityEngine;

namespace CurvaturePathfinding
{
    /// <summary>
    /// 基于高斯曲率的路径规划算法参数
    /// </summary>
    [System.Serializable]
    public class CurvaturePathParameters
    {
        [Header("网格设置")]
        [Tooltip("节点之间的距离")]
        public float nodeDistance = 1.5f;
        
        [Tooltip("障碍物检测半径")]
        public float obstacleCheckRadius = 0.5f;
        
        [Header("显著性设置")]
        [Tooltip("曲率显著性指数（值越大，极端曲率的显著性越高）")]
        public float curvatureSaliencyExponent = 2f;
        
        [Tooltip("上下文权重（0=仅使用局部曲率，1=仅使用上下文差异）")]
        [Range(0, 1)]
        public float contextWeight = 0.3f;
        
        [Tooltip("显著性对路径的影响（正值=偏好显著区域，负值=避开显著区域，0=无影响）")]
        [Range(-1, 1)]
        public float saliencyInfluence = 0.3f;
        
        [Tooltip("最小成本因子（避免成本过低）")]
        public float minCostFactor = 0.5f;
        
        [Tooltip("最大成本因子（避免成本过高）")]
        public float maxCostFactor = 2f;
        
        [Header("路径搜索设置")]
        [Tooltip("启发式权重")]
        public float heuristicWeight = 1f;
        
        [Header("路径平滑设置")]
        [Tooltip("路径平滑的角度阈值")]
        public float smoothAngleThreshold = 30f;
        
        [Tooltip("是否使用贝塞尔曲线进一步平滑路径")]
        public bool useBezierSmoothing = true;
        
        [Tooltip("贝塞尔曲线分段数量")]
        public int bezierSegmentCount = 5;
    }
}
