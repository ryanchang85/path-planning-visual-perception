using UnityEngine;

namespace GeneticPathfinding
{
    [System.Serializable]
    public class GAParameters
    {
        [Header("算法基本参数")]
        [Tooltip("种群大小")]
        public int PopulationSize = 50;
        
        [Tooltip("最大进化代数")]
        public int MaxGenerations = 100;
        
        [Tooltip("突变率")]
        public float MutationRate = 0.05f;
        
        [Tooltip("交叉率")]
        public float CrossoverRate = 0.8f;
        
        [Tooltip("精英保留率")]
        public float ElitismRate = 0.1f;
        
        [Tooltip("适应度阈值，达到此值可提前结束")]
        public float FitnessThreshold = 0.9f;
        
        [Header("路径参数")]
        [Tooltip("路径点最小数量")]
        public int MinWaypoints = 2;
        
        [Tooltip("路径点最大数量")]
        public int MaxWaypoints = 10;
        
        [Tooltip("两个路径点之间的最大距离")]
        public float MaxWaypointDistance = 5f;
        
        [Tooltip("路径点随机生成的范围")]
        public float WaypointRange = 15f;
        
        [Tooltip("起始点和目标点的最小距离阈值")]
        public float MinDistanceThreshold = 1f;
        
        [Header("变异参数")]
        [Tooltip("变异强度")]
        public float MutationStrength = 1f;
        
        [Tooltip("添加新路径点的变异率")]
        public float AddWaypointMutationRate = 0.1f;
        
        [Tooltip("移除路径点的变异率")]
        public float RemoveWaypointMutationRate = 0.1f;
        
        [Tooltip("新路径点的随机变化量")]
        public float NewWaypointVariance = 0.5f;
        
        [Header("障碍物参数")]
        [Tooltip("障碍物检查半径")]
        public float ObstacleCheckRadius = 0.3f;
        
        [Tooltip("障碍物检查间隔")]
        public float ObstacleCheckInterval = 0.5f;
        
        [Tooltip("障碍物影响半径")]
        public float ObstacleInfluenceRadius = 2f;
        
        [Tooltip("障碍物碰撞惩罚系数")]
        public float ObstacleCollisionPenalty = 10f;
        
        [Tooltip("平滑度权重")]
        public float SmoothnessWeight = 0.1f;
        
        [Tooltip("障碍物所在的图层")]
        public LayerMask ObstacleLayer;
        
        [Header("可视化参数")]
        [Tooltip("最佳路径颜色")]
        public Color BestPathColor = Color.green;
        
        [Tooltip("当前路径颜色")]
        public Color CurrentPathColor = Color.yellow;
        
        [Tooltip("起始点颜色")]
        public Color StartColor = Color.blue;
        
        [Tooltip("目标点颜色")]
        public Color TargetColor = Color.red;
        
        [Tooltip("路径宽度")]
        public float PathWidth = 0.1f;
    }
}
