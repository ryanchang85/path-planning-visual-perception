using UnityEngine;

namespace ACSPathfinding
{
    [System.Serializable]
    public class ACSParameters
    {
        [Header("核心算法参数")]
        [Tooltip("蚂蚁数量")]
        public int antCount = 30;
        
        [Tooltip("最大迭代次数")]
        public int maxIterations = 200;
        
        [Tooltip("信息素重要程度因子")]
        [Range(0.1f, 5f)] public float alpha = 1f;
        
        [Tooltip("启发式信息重要程度因子")]
        [Range(0.1f, 10f)] public float beta = 2f;
        
        [Tooltip("信息素蒸发率")]
        [Range(0.01f, 0.5f)] public float rho = 0.1f;
        
        [Tooltip("伪随机比例选择参数")]
        [Range(0f, 1f)] public float q0 = 0.9f;
        
        [Tooltip("信息素强度")]
        public float Q = 100f;
        
        [Tooltip("初始信息素浓度")]
        public float initialPheromone = 0.1f;
        
        [Tooltip("最大信息素浓度（防止无限积累）")]
        public float maxPheromone = 5f;
        
        [Header("路径优化参数")]
        [Tooltip("高度差对路径的影响权重")]
        [Range(0f, 2f)] public float heightWeight = 0.5f;
        
        [Tooltip("是否检查视线（防止穿墙）")]
        public bool checkLineOfSight = true;
        
        [Tooltip("路径平滑度权重")]
        [Range(0f, 1f)] public float smoothnessWeight = 0.2f;
        
        [Header("算法变体参数")]
        [Tooltip("是否使用局部信息素更新")]
        public bool useLocalPheromoneUpdate = true;
        
        [Tooltip("是否使用全局最优蚂蚁进行信息素更新")]
        public bool useGlobalBestUpdate = true;
        
        [Header("性能优化参数")]
        [Tooltip("每帧执行的迭代次数（提高速度但可能卡顿）")]
        [Range(1, 20)] public int iterationsPerFrame = 5;
        
        [Tooltip("可视化时跳过的节点间隔（提高性能）")]
        [Range(1, 5)] public int visualizationSkip = 2;
    }
}
