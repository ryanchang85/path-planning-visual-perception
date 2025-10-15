using System;
using System.Collections.Generic;
using UnityEngine;

namespace SaliencyPathEvaluation
{
    /// <summary>
    /// 计算网格的高斯曲率
    /// </summary>
    public class GaussianCurvatureCalculator : MonoBehaviour
    {
        [Tooltip("计算时使用的样本顶点比例")]
        [Range(0.1f, 1.0f)] public float sampleRatio = 0.5f;
        
        [Tooltip("计算邻居时的距离阈值")]
        public float neighborDistanceThreshold = 0.5f;
        
        /// <summary>
        /// 计算指定网格的高斯曲率数据
        /// </summary>
        public SaliencyData CalculateCurvatureData(GameObject building)
        {
            if (building == null)
                throw new ArgumentNullException(nameof(building));
                
            MeshFilter meshFilter = building.GetComponent<MeshFilter>();
            if (meshFilter == null || meshFilter.sharedMesh == null)
                throw new InvalidOperationException("建筑没有有效的网格组件");
                
            Mesh mesh = meshFilter.sharedMesh;
            SaliencyData data = new SaliencyData
            {
                building = building
            };
            
            // 计算高斯曲率
            Dictionary<int, float> vertexCurvatures = CalculateVertexCurvatures(mesh, meshFilter.transform);
            
            // 分析曲率数据
            AnalyzeCurvatureData(vertexCurvatures, data);
            
            return data;
        }
        
        /// <summary>
        /// 计算网格中每个顶点的高斯曲率
        /// </summary>
        private Dictionary<int, float> CalculateVertexCurvatures(Mesh mesh, Transform meshTransform)
        {
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;
            Vector3[] normals = mesh.normals;
            
            Dictionary<int, float> vertexCurvatures = new Dictionary<int, float>();
            Dictionary<int, List<int>> vertexNeighbors = BuildVertexNeighborMap(mesh);
            
            // 只采样部分顶点以提高性能
            int sampleCount = Mathf.Max(10, Mathf.RoundToInt(vertices.Length * sampleRatio));
            HashSet<int> sampledVertices = new HashSet<int>();
            
            for (int i = 0; i < sampleCount; i++)
            {
                int randomIndex = UnityEngine.Random.Range(0, vertices.Length);
                sampledVertices.Add(randomIndex);
            }
            
            // 计算每个采样顶点的曲率
            foreach (int vertexIndex in sampledVertices)
            {
                if (!vertexNeighbors.ContainsKey(vertexIndex) || vertexNeighbors[vertexIndex].Count < 3)
                {
                    vertexCurvatures[vertexIndex] = 0;
                    continue;
                }
                
                // 基于法向量变化计算曲率
                float curvature = CalculateVertexCurvature(vertexIndex, vertexNeighbors[vertexIndex], normals);
                vertexCurvatures[vertexIndex] = Mathf.Abs(curvature);
            }
            
            return vertexCurvatures;
        }
        
        /// <summary>
        /// 计算单个顶点的曲率
        /// </summary>
        private float CalculateVertexCurvature(int vertexIndex, List<int> neighbors, Vector3[] normals)
        {
            float totalAngle = 0;
            int count = 0;
            
            // 计算与所有邻居的法向量夹角
            for (int i = 0; i < neighbors.Count; i++)
            {
                for (int j = i + 1; j < neighbors.Count; j++)
                {
                    float angle = Vector3.Angle(normals[neighbors[i]], normals[neighbors[j]]);
                    totalAngle += angle;
                    count++;
                }
            }
            
            return count > 0 ? totalAngle / count : 0;
        }
        
        /// <summary>
        /// 分析曲率数据，计算平均值、最大值和方差
        /// </summary>
        private void AnalyzeCurvatureData(Dictionary<int, float> vertexCurvatures, SaliencyData data)
        {
            if (vertexCurvatures.Count == 0)
                return;
                
            float sum = 0;
            float sumSquares = 0;
            data.maxGaussianCurvature = 0;
            
            foreach (var kvp in vertexCurvatures)
            {
                float curvature = kvp.Value;
                sum += curvature;
                sumSquares += curvature * curvature;
                
                if (curvature > data.maxGaussianCurvature)
                    data.maxGaussianCurvature = curvature;
            }
            
            // 计算平均值
            data.averageGaussianCurvature = sum / vertexCurvatures.Count;
            
            // 计算方差
            float averageSquare = sumSquares / vertexCurvatures.Count;
            data.curvatureVariance = averageSquare - (data.averageGaussianCurvature * data.averageGaussianCurvature);
        }
        
        /// <summary>
        /// 构建顶点邻居映射表
        /// </summary>
        private Dictionary<int, List<int>> BuildVertexNeighborMap(Mesh mesh)
        {
            int[] triangles = mesh.triangles;
            Vector3[] vertices = mesh.vertices;
            
            Dictionary<int, List<int>> neighborMap = new Dictionary<int, List<int>>();
            
            // 初始化邻居列表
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
                
                AddNeighbor(neighborMap, v0, v1);
                AddNeighbor(neighborMap, v0, v2);
                AddNeighbor(neighborMap, v1, v2);
            }
            
            // 根据距离筛选邻居
            for (int i = 0; i < vertices.Length; i++)
            {
                List<int> filteredNeighbors = new List<int>();
                foreach (int neighbor in neighborMap[i])
                {
                    if (Vector3.Distance(vertices[i], vertices[neighbor]) <= neighborDistanceThreshold)
                    {
                        filteredNeighbors.Add(neighbor);
                    }
                }
                neighborMap[i] = filteredNeighbors;
            }
            
            return neighborMap;
        }
        
        /// <summary>
        /// 添加邻居关系（双向）
        /// </summary>
        private void AddNeighbor(Dictionary<int, List<int>> neighborMap, int vertexA, int vertexB)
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
