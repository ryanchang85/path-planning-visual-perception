using UnityEngine;

namespace IGAPathfinding
{
    /// <summary>
    /// 路径染色体类，表示遗传算法中的一个个体（一条路径）
    /// </summary>
    public class PathChromosome
    {
        /// <summary>
        /// 基因数组，每个基因是路径上的一个点
        /// </summary>
        public Vector3[] genes;
        
        /// <summary>
        /// 综合适应度分数
        /// </summary>
        public float fitness;
        
        /// <summary>
        /// 长度适应度（越短越好）
        /// </summary>
        public float lengthFitness;
        
        /// <summary>
        /// 平滑度适应度（越平滑越好）
        /// </summary>
        public float smoothnessFitness;
        
        /// <summary>
        /// 安全性适应度（离障碍物越远越好）
        /// </summary>
        public float safetyFitness;
        
        /// <summary>
        /// 地形适应度（基于地形特征）
        /// </summary>
        public float terrainFitness;
        
        /// <summary>
        /// 用户评分（0-10）
        /// </summary>
        public float userScore;
    }
}
