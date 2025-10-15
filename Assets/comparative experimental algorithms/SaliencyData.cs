using UnityEngine;

namespace SaliencyPathEvaluation
{
    /// <summary>
    /// 存储建筑的显著性数据
    /// </summary>
    [System.Serializable]
    public class SaliencyData
    {
        // 建筑引用
        public GameObject building;
        
        // 高斯曲率相关数据
        public float averageGaussianCurvature;
        public float maxGaussianCurvature;
        public float curvatureVariance;
        
        // 网格显著性数据
        public float meshSaliencyScore;
        
        // 综合显著性得分
        public float combinedSaliencyScore;
        
        // 权重配置
        [Range(0, 1)] public float curvatureWeight = 0.6f;
        [Range(0, 1)] public float meshSaliencyWeight = 0.4f;
        
        /// <summary>
        /// 计算综合显著性得分
        /// </summary>
        public void CalculateCombinedScore()
        {
            // 归一化权重
            float totalWeight = curvatureWeight + meshSaliencyWeight;
            float normalizedCurvatureWeight = curvatureWeight / totalWeight;
            float normalizedMeshWeight = meshSaliencyWeight / totalWeight;
            
            // 综合得分 = 高斯曲率得分 * 权重 + 网格显著性得分 * 权重
            combinedSaliencyScore = (averageGaussianCurvature * normalizedCurvatureWeight) + 
                                   (meshSaliencyScore * normalizedMeshWeight);
        }
    }
}
