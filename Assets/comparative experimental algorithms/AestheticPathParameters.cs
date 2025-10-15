using UnityEngine;

namespace AestheticPathfinding
{
    /// <summary>
    /// 基于美学的路径规划算法参数
    /// </summary>
    [System.Serializable]
    public class AestheticPathParameters
    {
        [Header("网格设置")]
        [Tooltip("节点之间的距离")]
        public float nodeDistance = 1.5f;
        
        [Tooltip("障碍物检测半径")]
        public float obstacleCheckRadius = 0.5f;
        
        [Header("可见性设置")]
        [Tooltip("观察者高度（用于可见性计算）")]
        public float viewerHeight = 1.6f; // 平均人眼高度
        
        [Tooltip("最大可见性计算距离")]
        public float maxVisibilityDistance = 100f;
        
        [Tooltip("可见性检查的分辨率（分段数）")]
        public int visibilityCheckResolution = 5;
        
        [Tooltip("可见性权重（0=只考虑地形美学，1=只考虑建筑可见性）")]
        [Range(0, 1)]
        public float visibilityWeight = 0.6f;
        
        [Header("地形美学设置")]
        [Tooltip("最佳曲率值（用于评估地形美学）")]
        [Range(0, 1)]
        public float optimalCurvature = 0.3f;
        
        [Tooltip("曲率偏差容忍度")]
        public float curvatureDeviation = 0.2f;
        
        [Tooltip("最佳曲率差异（与周围地形的差异）")]
        public float optimalCurvatureDifference = 0.2f;
        
        [Tooltip("曲率差异容忍度")]
        public float curvatureDifferenceTolerance = 0.3f;
        
        [Tooltip("地形上下文权重（0=只考虑局部曲率，1=只考虑与周围差异）")]
        [Range(0, 1)]
        public float terrainContextWeight = 0.3f;
        
        [Header("路径成本设置")]
        [Tooltip("美学因素对路径成本的影响程度")]
        [Range(0, 1)]
        public float aestheticInfluence = 0.5f;
        
        [Tooltip("最小成本因子（避免成本过低）")]
        public float minCostFactor = 0.5f;
        
        [Tooltip("最大成本因子（避免成本过高）")]
        public float maxCostFactor = 2f;
        
        [Tooltip("转弯成本因子（影响路径平滑度）")]
        public float turnCostFactor = 0.01f;
        
        [Header("路径搜索设置")]
        [Tooltip("启发式权重")]
        public float heuristicWeight = 1f;
        
        [Tooltip("启发式中的美学影响")]
        [Range(0, 1)]
        public float heuristicAestheticInfluence = 0.3f;
        
        [Header("路径平滑设置")]
        [Tooltip("路径平滑的角度阈值")]
        public float smoothAngleThreshold = 30f;
        
        [Tooltip("是否使用贝塞尔曲线进一步平滑路径")]
        public bool useBezierSmoothing = true;
        
        [Tooltip("贝塞尔曲线分段数量")]
        public int bezierSegmentCount = 5;
        
        [Header("调试设置")]
        [Tooltip("是否绘制可见性射线（调试用）")]
        public bool debugDrawVisibilityRays = false;
    }
}
