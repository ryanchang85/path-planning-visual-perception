using System;
using System.Collections.Generic;
using UnityEngine;

namespace SaliencyPathEvaluation
{
    /// <summary>
    /// 计算网格的显著性得分
    /// </summary>
    public class MeshSaliencyCalculator : MonoBehaviour
    {
        [Tooltip("多尺度分析的层级")]
        public int scaleLevels = 3;
        
        [Tooltip("基础高斯核大小")]
        public float baseSigma = 0.5f;
        
        [Tooltip("计算显著性时的采样密度")]
        [Range(0.1f, 1.0f)] public float sampleDensity = 0.3f;
        
        /// <summary>
        /// 计算指定建筑的网格显著性
        /// </summary>
        public void CalculateMeshSaliency(SaliencyData data)
        {
            if (data == null || data.building == null)
                throw new ArgumentNullException(nameof(data));
                
            MeshFilter meshFilter = data.building.GetComponent<MeshFilter>();
            if (meshFilter == null || meshFilter.sharedMesh == null)
                throw new InvalidOperationException("建筑没有有效的网格组件");
                
            Mesh mesh = meshFilter.sharedMesh;
            Vector3[] vertices = mesh.vertices;
            
            // 采样顶点
            List<int> sampleVertices = GetSampleVertices(vertices.Length);
            
            // 多尺度分析
            Dictionary<int, List<float>> scaleSaliency = new Dictionary<int, List<float>>();
            foreach (int vertexIndex in sampleVertices)
            {
                scaleSaliency[vertexIndex] = new List<float>();
            }
            
            for (int s = 0; s < scaleLevels; s++)
            {
                float sigma = baseSigma * (s + 1);
                Dictionary<int, float> singleScale = CalculateSingleScaleSaliency(mesh, sigma, sampleVertices);
                
                foreach (var kvp in singleScale)
                {
                    scaleSaliency[kvp.Key].Add(kvp.Value);
                }
            }
            
            // 计算最终显著性得分
            data.meshSaliencyScore = CalculateFinalSaliency(scaleSaliency);
        }
        
        /// <summary>
        /// 获取要采样的顶点索引
        /// </summary>
        private List<int> GetSampleVertices(int totalVertices)
        {
            int sampleCount = Mathf.Max(10, Mathf.RoundToInt(totalVertices * sampleDensity));
            HashSet<int> samples = new HashSet<int>();
            
            while (samples.Count < sampleCount)
            {
                samples.Add(UnityEngine.Random.Range(0, totalVertices));
            }
            
            return new List<int>(samples);
        }
        
        /// <summary>
        /// 计算单尺度下的显著性
        /// </summary>
        private Dictionary<int, float> CalculateSingleScaleSaliency(Mesh mesh, float sigma, List<int> sampleVertices)
        {
            Dictionary<int, float> saliency = new Dictionary<int, float>();
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;
            
            // 构建邻居映射
            Dictionary<int, List<int>> neighborMap = BuildNeighborMap(mesh, sigma * 2);
            
            foreach (int vertexIndex in sampleVertices)
            {
                if (!neighborMap.ContainsKey(vertexIndex) || neighborMap[vertexIndex].Count == 0)
                {
                    saliency[vertexIndex] = 0;
                    continue;
                }
                
                // 计算该顶点的显著性
                float sum = 0;
                float weightSum = 0;
                
                foreach (int neighborIndex in neighborMap[vertexIndex])
                {
                    float distance = Vector3.Distance(vertices[vertexIndex], vertices[neighborIndex]);
                    float weight = Mathf.Exp(-(distance * distance) / (2 * sigma * sigma));
                    
                    // 基于顶点度计算显著性贡献
                    float contribution = neighborMap[neighborIndex].Count;
                    sum += contribution * weight;
                    weightSum += weight;
                }
                
                saliency[vertexIndex] = weightSum > 0 ? sum / weightSum : 0;
            }
            
            // 归一化
            NormalizeSaliency(saliency);
            return saliency;
        }
        
        /// <summary>
        /// 归一化显著性值到0-1范围
        /// </summary>
        private void NormalizeSaliency(Dictionary<int, float> saliency)
        {
            if (saliency.Count == 0) return;
            
            float max = float.MinValue;
            float min = float.MaxValue;
            
            foreach (var kvp in saliency)
            {
                if (kvp.Value > max) max = kvp.Value;
                if (kvp.Value < min) min = kvp.Value;
            }
            
            if (max <= min) return;
            
            foreach (var kvp in saliency)
            {
                saliency[kvp.Key] = (kvp.Value - min) / (max - min);
            }
        }
        
        /// <summary>
        /// 计算最终的显著性得分
        /// </summary>
        private float CalculateFinalSaliency(Dictionary<int, List<float>> scaleSaliency)
        {
            float total = 0;
            int count = 0;
            
            foreach (var kvp in scaleSaliency)
            {
                List<float> scales = kvp.Value;
                if (scales.Count < 2) continue;
                
                // 多尺度差异计算
                float diffSum = 0;
                for (int i = 0; i < scales.Count - 1; i++)
                {
                    diffSum += Mathf.Abs(scales[i] - scales[i + 1]);
                }
                
                total += diffSum / (scales.Count - 1);
                count++;
            }
            
            return count > 0 ? total / count : 0;
        }
        
        /// <summary>
        /// 构建顶点邻居映射
        /// </summary>
        private Dictionary<int, List<int>> BuildNeighborMap(Mesh mesh, float distanceThreshold)
        {
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;
            
            Dictionary<int, List<int>> neighborMap = new Dictionary<int, List<int>>();
            
            // 初始化
            for (int i = 0; i < vertices.Length; i++)
            {
                neighborMap[i] = new List<int>();
            }
            
            // 通过三角形收集邻居
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int v0 = triangles[i];
                int v1 = triangles[i + 1];
                int v2 = triangles[i + 2];
                
                AddNeighborIfClose(neighborMap, vertices, v0, v1, distanceThreshold);
                AddNeighborIfClose(neighborMap, vertices, v0, v2, distanceThreshold);
                AddNeighborIfClose(neighborMap, vertices, v1, v2, distanceThreshold);
            }
            
            return neighborMap;
        }
        
        /// <summary>
        /// 如果顶点距离足够近，则添加为邻居
        /// </summary>
        private void AddNeighborIfClose(Dictionary<int, List<int>> neighborMap, Vector3[] vertices, 
                                      int vertexA, int vertexB, float distanceThreshold)
        {
            if (vertexA == vertexB) return;
            
            float distance = Vector3.Distance(vertices[vertexA], vertices[vertexB]);
            if (distance <= distanceThreshold)
            {
                if (!neighborMap[vertexA].Contains(vertexB))
                {
                    neighborMap[vertexA].Add(vertexB);
                }
                
                if (!neighborMap[vertexB].Contains(vertexA))
                {
                    neighborMap[vertexB].Add(vertexA);
                }
            }
        }
    }
}
