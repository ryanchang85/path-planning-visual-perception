using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SaliencyEvaluation
{
    public class GaussianCurvatureSaliencyManager : MonoBehaviour
    {
        [Header("场景设置")]
        public List<MeshFilter> buildingMeshes = new List<MeshFilter>(); // 待评估的建筑网格
        public int scaleLevels = 3; // 多尺度分析的层级数
        public float baseSigma = 0.5f; // 基础高斯尺度参数

        [Header("可视化设置")]
        public bool visualizeSaliency = true;
        public Gradient saliencyGradient = new Gradient();
        public float visualizationScale = 0.1f;

        [Header("调试设置")]
        public bool logSaliencyScores = true;

        // 存储各建筑的显著性评分
        private Dictionary<MeshFilter, float> buildingSaliencyScores = new Dictionary<MeshFilter, float>();
        // 存储各顶点在多尺度下的显著性值
        private Dictionary<MeshFilter, Dictionary<int, List<float>>> vertexSaliencyMap = new Dictionary<MeshFilter, Dictionary<int, List<float>>>();

        private void Start()
        {
            StartCoroutine(EvaluateBuildingSaliency());
        }

        /// <summary>
        /// 评估所有建筑的视觉显著性
        /// </summary>
        IEnumerator EvaluateBuildingSaliency()
        {
            foreach (var meshFilter in buildingMeshes)
            {
                if (meshFilter == null || meshFilter.sharedMesh == null) continue;

                Dictionary<int, List<float>> vertexSaliency = new Dictionary<int, List<float>>();
                Mesh mesh = meshFilter.sharedMesh;
                int vertexCount = mesh.vertexCount;

                // 初始化顶点显著性存储
                for (int i = 0; i < vertexCount; i++)
                {
                    vertexSaliency[i] = new List<float>();
                }

                // 多尺度分析
                for (int s = 0; s < scaleLevels; s++)
                {
                    float sigma = baseSigma * (s + 1);
                    Dictionary<int, float> scaleSaliency = CalculateScaleSaliency(mesh, sigma);

                    foreach (var pair in scaleSaliency)
                    {
                        vertexSaliency[pair.Key].Add(pair.Value);
                    }

                    // 每完成一个尺度，让出一帧避免卡顿
                    yield return null;
                }

                // 计算最终显著性评分
                float buildingScore = CalculateFinalSaliency(vertexSaliency, mesh);
                buildingSaliencyScores[meshFilter] = buildingScore;
                vertexSaliencyMap[meshFilter] = vertexSaliency;

                if (logSaliencyScores)
                {
                    Debug.Log($"建筑 {meshFilter.name} 显著性评分: {buildingScore:F4}");
                }
            }

            Debug.Log("所有建筑显著性评估完成！");
        }

        /// <summary>
        /// 计算单个尺度下的顶点显著性
        /// </summary>
        Dictionary<int, float> CalculateScaleSaliency(Mesh mesh, float sigma)
        {
            Dictionary<int, float> scaleSaliency = new Dictionary<int, float>();
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;

            // 预计算每个顶点的高斯曲率
            Dictionary<int, float> vertexCurvature = CalculateVertexGaussianCurvature(mesh, triangles);

            // 对每个顶点，计算多尺度高斯加权显著性
            for (int i = 0; i < vertices.Length; i++)
            {
                List<int> neighbors = FindVertexNeighbors(mesh, i, triangles, 2 * sigma);
                if (neighbors.Count == 0)
                {
                    scaleSaliency[i] = 0;
                    continue;
                }

                float numerator = 0;
                float denominator = 0;

                foreach (int neighborIdx in neighbors)
                {
                    float distance = Vector3.Distance(vertices[i], vertices[neighborIdx]);
                    float gaussianWeight = Mathf.Exp(-distance * distance / (2 * sigma * sigma));

                    numerator += vertexCurvature[neighborIdx] * gaussianWeight;
                    denominator += gaussianWeight;
                }

                scaleSaliency[i] = denominator > 0 ? numerator / denominator : 0;
            }

            return scaleSaliency;
        }

        /// <summary>
        /// 计算顶点的高斯曲率
        /// </summary>
        Dictionary<int, float> CalculateVertexGaussianCurvature(Mesh mesh, int[] triangles)
        {
            Dictionary<int, float> vertexCurvature = new Dictionary<int, float>();
            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;
            int vertexCount = vertices.Length;

            // 初始化曲率为0
            for (int i = 0; i < vertexCount; i++)
            {
                vertexCurvature[i] = 0;
            }

            // 遍历所有三角形，计算每个顶点的曲率贡献
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int v0 = triangles[i];
                int v1 = triangles[i + 1];
                int v2 = triangles[i + 2];

                Vector3 n0 = normals[v0];
                Vector3 n1 = normals[v1];
                Vector3 n2 = normals[v2];

                // 简化的曲率计算（基于法向量变化）
                float curvature = Vector3.Angle(n1, n2) + Vector3.Angle(n0, n2) + Vector3.Angle(n0, n1);
                curvature /= 3 * 180; // 归一化到[0,1]

                vertexCurvature[v0] += curvature;
                vertexCurvature[v1] += curvature;
                vertexCurvature[v2] += curvature;
            }

            // 平均每个顶点的曲率
            Dictionary<int, int> vertexTriangleCount = new Dictionary<int, int>();
            for (int i = 0; i < vertexCount; i++)
            {
                vertexTriangleCount[i] = 0;
            }

            for (int i = 0; i < triangles.Length; i += 3)
            {
                vertexTriangleCount[triangles[i]]++;
                vertexTriangleCount[triangles[i + 1]]++;
                vertexTriangleCount[triangles[i + 2]]++;
            }

            for (int i = 0; i < vertexCount; i++)
            {
                if (vertexTriangleCount[i] > 0)
                {
                    vertexCurvature[i] /= vertexTriangleCount[i];
                }
            }

            return vertexCurvature;
        }

        /// <summary>
        /// 查找顶点的邻居（基于距离）
        /// </summary>
        List<int> FindVertexNeighbors(Mesh mesh, int vertexIdx, int[] triangles, float radius)
        {
            HashSet<int> neighbors = new HashSet<int>();
            Vector3[] vertices = mesh.vertices;
            Vector3 targetVertex = vertices[vertexIdx];

            // 遍历所有包含该顶点的三角形，收集邻居
            for (int i = 0; i < triangles.Length; i += 3)
            {
                if (triangles[i] == vertexIdx)
                {
                    neighbors.Add(triangles[i + 1]);
                    neighbors.Add(triangles[i + 2]);
                }
                else if (triangles[i + 1] == vertexIdx)
                {
                    neighbors.Add(triangles[i]);
                    neighbors.Add(triangles[i + 2]);
                }
                else if (triangles[i + 2] == vertexIdx)
                {
                    neighbors.Add(triangles[i]);
                    neighbors.Add(triangles[i + 1]);
                }
            }

            // 再根据距离筛选邻居
            List<int> filteredNeighbors = new List<int>();
            foreach (int idx in neighbors)
            {
                if (Vector3.Distance(targetVertex, vertices[idx]) <= radius)
                {
                    filteredNeighbors.Add(idx);
                }
            }

            return filteredNeighbors;
        }

        /// <summary>
        /// 计算最终的建筑显著性评分
        /// </summary>
        float CalculateFinalSaliency(Dictionary<int, List<float>> vertexSaliency, Mesh mesh)
        {
            float totalSaliency = 0;

            foreach (var pair in vertexSaliency)
            {
                List<float> saliencyScales = pair.Value;
                float scaleDifferenceSum = 0;

                // 计算多尺度差异（参考公式2）
                for (int s = 0; s < saliencyScales.Count - 1; s++)
                {
                    scaleDifferenceSum += Mathf.Abs(saliencyScales[s] - saliencyScales[s + 1]);
                }

                // 非线性归一化（参考公式3和Lee的方法）
                float normalized = scaleDifferenceSum / (saliencyScales.Count - 1);
                normalized = Mathf.Pow(normalized, 2); // 示例非线性变换

                totalSaliency += normalized;
            }

            // 归一化到建筑级别
            return totalSaliency / mesh.vertexCount;
        }

        private void OnDrawGizmos()
        {
            if (!visualizeSaliency || vertexSaliencyMap == null) return;

            foreach (var meshPair in vertexSaliencyMap)
            {
                MeshFilter meshFilter = meshPair.Key;
                Dictionary<int, List<float>> vertexSaliency = meshPair.Value;
                Mesh mesh = meshFilter.sharedMesh;
                Vector3[] vertices = mesh.vertices;

                foreach (var vertexPair in vertexSaliency)
                {
                    int vertexIdx = vertexPair.Key;
                    List<float> saliencyValues = vertexPair.Value;

                    // 取多尺度的平均显著性作为可视化值
                    float avgSaliency = 0;
                    foreach (float val in saliencyValues)
                    {
                        avgSaliency += val;
                    }
                    avgSaliency /= saliencyValues.Count;

                    // 映射到梯度颜色
                    Color color = saliencyGradient.Evaluate(avgSaliency);
                    Gizmos.color = color;

                    // 转换到世界空间并绘制
                    Vector3 worldPos = meshFilter.transform.TransformPoint(vertices[vertexIdx]);
                    Gizmos.DrawSphere(worldPos, visualizationScale);
                }
            }
        }
    }
}