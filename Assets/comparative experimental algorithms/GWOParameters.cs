using UnityEngine;

namespace GWOPathfinding
{
    [System.Serializable]
    public class GWOParameters
    {
        [Header("种群参数")]
        [Tooltip("灰狼种群大小")]
        public int populationSize = 30;
        
        [Tooltip("最大迭代次数")]
        public int maxIterations = 100;
        
        [Header("路径参数")]
        [Tooltip("路径点最小数量")]
        public int minWaypoints = 3;
        
        [Tooltip("路径点最大数量")]
        public int maxWaypoints = 10;
        
        [Tooltip("路径点之间的最大距离")]
        public float maxStepDistance = 5f;
        
        [Tooltip("路径点随机生成范围")]
        public float waypointRange = 10f;
        
        [Header("适应度参数")]
        [Tooltip("碰撞惩罚权重")]
        public float collisionPenalty = 10f;
        
        [Tooltip("路径平滑度权重")]
        public float smoothnessWeight = 0.1f;
        
        [Header("优化参数")]
        [Tooltip("变异概率")]
        [Range(0, 1)] public float mutationRate = 0.2f;
        
        [Tooltip("变异范围")]
        public float mutationRange = 2f;
        
        [Tooltip("探索概率")]
        [Range(0, 1)] public float explorationRate = 0.3f;
        
        [Tooltip("探索范围")]
        public float explorationRange = 1f;
    }
}
    