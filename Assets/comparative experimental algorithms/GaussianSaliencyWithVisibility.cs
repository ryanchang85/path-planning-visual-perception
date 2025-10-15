using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SaliencyVisibility
{
    public class GaussianSaliencyWithVisibility : MonoBehaviour
    {
        [Header("场景与建筑设置")]
        public List<MeshFilter> buildingMeshes = new List<MeshFilter>(); // 待评估建筑
        public Camera evalCamera; // 评估视角的相机
        public int scaleLevels = 3; // 多尺度分析层级
        public float baseSigma = 0.5f; // 基础高斯尺度参数

        [Header("可见性参数")]
        public float maxViewAngle = 60f; // 最大可见角度（度）
        public float minVisibilityDistance = 5f; // 最小可见距离

        [Header("可视化设置")]
        public bool visualizeSaliency = true;
        public bool visualizeVisibility = true;
        public Gradient saliencyGradient;
        public Gradient visibilityGradient;
        public float visualizationScale = 0.1f;

        // 存储建筑的综合评分（显著性+可见性）
        private Dictionary<MeshFilter, float> buildingCompositeScores = new Dictionary<MeshFilter, float>();
        // 存储顶点级数据：<建筑, <顶点索引, <多尺度显著性, 可见性>>>
        private Dictionary<MeshFilter, Dictionary<int, Tuple<List<float>, float>>> vertexDataMap = new Dictionary<MeshFilter, Dictionary<int, Tuple<List<float>, float>>>();

        private void Start()
        {
            StartCoroutine(EvaluateBuildingSaliencyAndVisibility());
        }

        /// <summary>
        /// 协程：先计算高斯显著性，再计算可见性，最后生成综合评分
        /// </summary>
        IEnumerator EvaluateBuildingSaliencyAndVisibility()
        {
            foreach (var meshFilter in buildingMeshes)
            {
                if (meshFilter == null || meshFilter.sharedMesh == null) continue;

                Mesh mesh = meshFilter.sharedMesh;
                int vertexCount = mesh.vertexCount;
                Dictionary<int, Tuple<List<float>, float>> vertexData = new Dictionary<int, Tuple<List<float>, float>>();

                // 1. 多尺度高斯曲率显著性计算
                Dictionary<int, List<float>> scaleSaliency = new Dictionary<int, List<float>>();
                for (int i = 0; i < vertexCount; i++) scaleSaliency[i] = new List<float>();

                for (int s = 0; s < scaleLevels; s++)
                {
                    float sigma = baseSigma * (s + 1);
                    Dictionary<int, float> singleScaleSaliency = CalculateScaleSaliency(mesh, sigma);
                    foreach (var pair in singleScaleSaliency)
                    {
                        scaleSaliency[pair.Key].Add(pair.Value);
                    }
                    yield return null; // 每轮尺度分析后让出一帧
                }

                // 2. 相机视角可见性计算
                Dictionary<int, float> vertexVisibility = CalculateVertexVisibility(meshFilter, evalCamera);

                // 3. 存储顶点数据
                for (int i = 0; i < vertexCount; i++)
                {
                    vertexData[i] = new Tuple<List<float>, float>(scaleSaliency[i], vertexVisibility.ContainsKey(i) ? vertexVisibility[i] : 0);
                }
                vertexDataMap[meshFilter] = vertexData;

                // 4. 计算建筑综合评分
                float compositeScore = CalculateCompositeScore(vertexData, mesh);
                buildingCompositeScores[meshFilter] = compositeScore;
                Debug.Log($"建筑 {meshFilter.name} 综合显著性评分: {compositeScore:F4}");
            }

            Debug.Log("所有建筑评估完成！");
        }

        /// <summary>
        /// 单尺度高斯曲率显著性计算
        /// </summary>
        Dictionary<int, float> CalculateScaleSaliency(Mesh mesh, float sigma)
        {
            Dictionary<int, float> scaleSaliency = new Dictionary<int, float>();
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;

            // 预计算每个顶点的高斯曲率
            Dictionary<int, float> vertexCurvature = CalculateVertexGaussianCurvature(mesh, triangles);

            // 对每个顶点计算多尺度高斯加权显著性（公式1的思想）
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
        /// 计算顶点的高斯曲率（基于法向量变化的简化版）
        /// </summary>
        Dictionary<int, float> CalculateVertexGaussianCurvature(Mesh mesh, int[] triangles)
        {
            Dictionary<int, float> vertexCurvature = new Dictionary<int, float>();
            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;
            int vertexCount = vertices.Length;

            // 初始化曲率为0
            for (int i = 0; i < vertexCount; i++) vertexCurvature[i] = 0;

            // 遍历所有三角形，累加每个顶点的曲率贡献
            for (int i = 0; i < triangles.Length; i += 3)
            {
                int v0 = triangles[i];
                int v1 = triangles[i + 1];
                int v2 = triangles[i + 2];

                Vector3 n0 = normals[v0];
                Vector3 n1 = normals[v1];
                Vector3 n2 = normals[v2];

                // 曲率近似为相邻面法向量的夹角和
                float curvature = Vector3.Angle(n1, n2) + Vector3.Angle(n0, n2) + Vector3.Angle(n0, n1);
                curvature /= 3 * 180; // 归一化到[0,1]

                vertexCurvature[v0] += curvature;
                vertexCurvature[v1] += curvature;
                vertexCurvature[v2] += curvature;
            }

            // 平均每个顶点的曲率（按所属三角形数量）
            Dictionary<int, int> vertexTriangleCount = new Dictionary<int, int>();
            for (int i = 0; i < vertexCount; i++) vertexTriangleCount[i] = 0;
            for (int i = 0; i < triangles.Length; i += 3)
            {
                vertexTriangleCount[triangles[i]]++;
                vertexTriangleCount[triangles[i + 1]]++;
                vertexTriangleCount[triangles[i + 2]]++;
            }
            for (int i = 0; i < vertexCount; i++)
            {
                if (vertexTriangleCount[i] > 0)
                    vertexCurvature[i] /= vertexTriangleCount[i];
            }

            return vertexCurvature;
        }

        /// <summary>
        /// 查找顶点的邻居（基于距离的邻域筛选）
        /// </summary>
        List<int> FindVertexNeighbors(Mesh mesh, int vertexIdx, int[] triangles, float radius)
        {
            HashSet<int> neighbors = new HashSet<int>();
            Vector3[] vertices = mesh.vertices;
            Vector3 targetVertex = vertices[vertexIdx];

            // 先收集所有共享三角形的顶点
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

            // 再按距离筛选邻居
            List<int> filteredNeighbors = new List<int>();
            foreach (int idx in neighbors)
            {
                if (Vector3.Distance(targetVertex, vertices[idx]) <= radius)
                    filteredNeighbors.Add(idx);
            }

            return filteredNeighbors;
        }

        /// <summary>
        /// 计算顶点的可见性（基于相机视角，公式4的思想）
        /// </summary>
        Dictionary<int, float> CalculateVertexVisibility(MeshFilter meshFilter, Camera camera)
        {
            Dictionary<int, float> vertexVisibility = new Dictionary<int, float>();
            Mesh mesh = meshFilter.sharedMesh;
            Vector3[] vertices = mesh.vertices;
            Transform meshTransform = meshFilter.transform;

            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 worldPos = meshTransform.TransformPoint(vertices[i]);
                Vector3 dirToCamera = (worldPos - camera.transform.position).normalized;
                float dotProduct = Vector3.Dot(camera.transform.forward, dirToCamera);

                // 可见性条件1：视角角度不超过maxViewAngle
                float viewAngle = Mathf.Acos(dotProduct) * Mathf.Rad2Deg;
                bool isInViewAngle = viewAngle <= maxViewAngle;

                // 可见性条件2：距离在有效范围内且无遮挡
                float distance = Vector3.Distance(camera.transform.position, worldPos);
                bool isInDistance = distance >= minVisibilityDistance;
                bool isVisible = isInViewAngle && isInDistance;

                // 射线检测是否被遮挡
                if (isVisible)
                {
                    RaycastHit hit;
                    if (Physics.Raycast(camera.transform.position, dirToCamera, out hit, distance))
                    {
                        // 若射线击中的是当前建筑，则可见
                        if (hit.collider.gameObject == meshFilter.gameObject)
                            vertexVisibility[i] = 1 - viewAngle / maxViewAngle; // 角度越小，可见性越高
                        else
                            vertexVisibility[i] = 0;
                    }
                    else
                        vertexVisibility[i] = 1 - viewAngle / maxViewAngle;
                }
                else
                    vertexVisibility[i] = 0;
            }

            return vertexVisibility;
        }

        /// <summary>
        /// 计算建筑的综合评分（显著性+可见性+边界盒特征，公式5-6的思想）
        /// </summary>
        float CalculateCompositeScore(Dictionary<int, Tuple<List<float>, float>> vertexData, Mesh mesh)
        {
            float totalSaliency = 0;
            float totalVisibility = 0;
            int validVertexCount = 0;

            // 计算顶点级的综合贡献
            foreach (var pair in vertexData)
            {
                List<float> saliencyScales = pair.Value.Item1;
                float visibility = pair.Value.Item2;

                // 多尺度显著性差异（公式2的思想）
                float scaleDifferenceSum = 0;
                for (int s = 0; s < saliencyScales.Count - 1; s++)
                {
                    scaleDifferenceSum += Mathf.Abs(saliencyScales[s] - saliencyScales[s + 1]);
                }
                float normalizedSaliency = scaleDifferenceSum / (saliencyScales.Count - 1);
                normalizedSaliency = Mathf.Pow(normalizedSaliency, 2); // 非线性归一化

                // 结合可见性
                float vertexContribution = normalizedSaliency * visibility;
                totalSaliency += vertexContribution;
                totalVisibility += visibility;
                validVertexCount++;
            }

            // 建筑边界盒特征（公式6的思想）
            Bounds bounds = mesh.bounds;
            float boxFeature = bounds.size.x + bounds.size.y + bounds.size.z;
            boxFeature = Mathf.InverseLerp(0, 100, boxFeature); // 归一化到[0,1]

            // 综合评分：显著性+可见性+边界盒特征
            float saliencyFactor = validVertexCount > 0 ? totalSaliency / validVertexCount : 0;
            float visibilityFactor = validVertexCount > 0 ? totalVisibility / validVertexCount : 0;
            return saliencyFactor * 0.6f + visibilityFactor * 0.3f + boxFeature * 0.1f;
        }

        private void OnDrawGizmos()
        {
            if (vertexDataMap == null) return;

            foreach (var meshPair in vertexDataMap)
            {
                MeshFilter meshFilter = meshPair.Key;
                Dictionary<int, Tuple<List<float>, float>> vertexData = meshPair.Value;
                Mesh mesh = meshFilter.sharedMesh;
                Vector3[] vertices = mesh.vertices;

                foreach (var vertexPair in vertexData)
                {
                    int vertexIdx = vertexPair.Key;
                    List<float> saliencyScales = vertexPair.Value.Item1;
                    float visibility = vertexPair.Value.Item2;

                    // 多尺度显著性的平均值
                    float avgSaliency = 0;
                    foreach (float val in saliencyScales) avgSaliency += val;
                    avgSaliency /= saliencyScales.Count;

                    // 可视化：显著性用saliencyGradient，可见性用visibilityGradient
                    if (visualizeSaliency)
                    {
                        Gizmos.color = saliencyGradient.Evaluate(avgSaliency);
                        Vector3 worldPos = meshFilter.transform.TransformPoint(vertices[vertexIdx]);
                        Gizmos.DrawSphere(worldPos, visualizationScale * 0.7f);
                    }

                    if (visualizeVisibility)
                    {
                        Gizmos.color = visibilityGradient.Evaluate(visibility);
                        Vector3 worldPos = meshFilter.transform.TransformPoint(vertices[vertexIdx]);
                        Gizmos.DrawSphere(worldPos, visualizationScale * 0.3f);
                    }
                }
            }
        }
    }
}