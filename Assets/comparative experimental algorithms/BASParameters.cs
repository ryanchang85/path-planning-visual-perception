using UnityEngine;

namespace BASPathfinding
{
    [System.Serializable]
    public class BASParameters
    {
        [Header("算法核心参数")]
        [Tooltip("天牛数量")]
        public int beetleCount = 10;
        
        [Tooltip("最大迭代次数")]
        public int maxIterations = 200;
        
        [Tooltip("初始步长")]
        public float initialStepSize = 2f;
        
        [Tooltip("步长衰减率")]
        public float stepDecayRate = 0.95f;
        
        [Tooltip("触角长度")]
        public float antennaLength = 1f;
        
        [Header("路径参数")]
        [Tooltip("最小路径点数量")]
        public int minWaypoints = 3;
        
        [Tooltip("最大路径点数量")]
        public int maxWaypoints = 8;
        
        [Tooltip("最小步长距离")]
        public float minStepDistance = 0.5f;
        
        [Tooltip("最大步长距离")]
        public float maxStepDistance = 3f;
        
        [Tooltip("路径点随机范围")]
        public float waypointRange = 2f;
        
        [Tooltip("高度方向影响因子")]
        public float heightInfluence = 0.5f;
        
        [Tooltip("目标点接近阈值")]
        public float targetThreshold = 1f;
        
        [Header("适应度参数")]
        [Tooltip("碰撞惩罚系数")]
        public float collisionPenalty = 10f;
        
        [Tooltip("平滑度权重")]
        public float smoothnessWeight = 1f;
        
        [Tooltip("目标接近度权重")]
        public float targetProximityWeight = 2f;
        
        [Header("碰撞检测")]
        [Tooltip("障碍物检测层")]
        public LayerMask obstacleLayer;
        
        [Tooltip("碰撞检测间隔")]
        public float collisionCheckInterval = 0.5f;
        
        [Tooltip("碰撞检测半径")]
        public float collisionCheckRadius = 0.3f;
        
        [Header("可视化参数")]
        [Tooltip("是否显示所有天牛路径")]
        public bool visualizeAllBeetles = false;
        
        [Tooltip("路径宽度")]
        public float pathWidth = 0.1f;
        
        [Tooltip("最佳路径颜色")]
        public Color bestPathColor = Color.green;
        
        [Tooltip("天牛路径颜色")]
        public Color beetlePathColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        
        [Tooltip("起始点颜色")]
        public Color startColor = Color.blue;
        
        [Tooltip("目标点颜色")]
        public Color targetColor = Color.red;
        
        [Tooltip("Gizmo颜色")]
        public Color gizmoColor = Color.yellow;
    }
}
