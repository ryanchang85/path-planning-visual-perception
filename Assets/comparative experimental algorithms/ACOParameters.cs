using UnityEngine;

namespace ACO
{
    [System.Serializable]
    public class ACOParameters
    {
        [Header("基本参数")]
        [Tooltip("蚂蚁数量")]
        public int AntCount = 50;
        
        [Tooltip("最大迭代次数")]
        public int MaxIterations = 100;
        
        [Tooltip("信息素重要程度因子")]
        [Range(0.1f, 5f)]
        public float Alpha = 1f;
        
        [Tooltip("启发式信息重要程度因子")]
        [Range(0.1f, 5f)]
        public float Beta = 2f;
        
        [Tooltip("信息素蒸发率")]
        [Range(0.01f, 0.99f)]
        public float Rho = 0.1f;
        
        [Tooltip("信息素沉积常数")]
        public float Q = 100f;
        
        [Tooltip("初始信息素浓度")]
        public float InitialPheromone = 0.1f;
        
        [Header("路径搜索参数")]
        [Tooltip("最大路径长度限制")]
        public int MaxPathLength = 1000;
        
        [Tooltip("是否允许路径回溯")]
        public bool AllowBacktracking = false;
        
        [Tooltip("启发式距离权重")]
        public float DistanceWeight = 1f;
        
        [Tooltip("启发式高度权重")]
        public float HeightWeight = 0.5f;
    }
}
