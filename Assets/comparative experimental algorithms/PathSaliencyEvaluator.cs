using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SaliencyPathEvaluation
{
    /// <summary>
    /// 路径显著性评估管理器，负责在漫游过程中记录和计算显著性得分
    /// </summary>
    public class PathSaliencyEvaluator : MonoBehaviour
    {
        [Header("评估组件")]
        public GaussianCurvatureCalculator curvatureCalculator;
        public MeshSaliencyCalculator meshSaliencyCalculator;
        
        [Header("漫游设置")]
        public Transform viewer; // 漫游者/相机
        public LayerMask buildingLayer; // 建筑所在的层
        
        [Header("检测设置")]
        public float detectionRadius = 20f; // 检测半径
        public float fieldOfViewAngle = 60f; // 视野角度
        public float updateInterval = 0.5f; // 更新间隔（秒）
        
        [Header("权重设置")]
        [Range(0, 1)] public float distanceWeight = 0.3f; // 距离权重
        [Range(0, 1)] public float angleWeight = 0.4f; // 角度权重
        [Range(0, 1)] public float durationWeight = 0.3f; // 持续时间权重
        
        [Header("调试")]
        public bool drawGizmos = true;
        public bool logScores = false;
        
        // 存储所有建筑的显著性数据
        private Dictionary<GameObject, SaliencyData> buildingSaliencyData = new Dictionary<GameObject, SaliencyData>();
        
        // 存储当前可见的建筑及其累计时间
        private Dictionary<GameObject, float> visibleBuildings = new Dictionary<GameObject, float>();
        
        // 存储路径中所有建筑的累计得分
        private Dictionary<GameObject, float> accumulatedScores = new Dictionary<GameObject, float>();
        
        // 总累计得分
        public float TotalAccumulatedScore { get; private set; } = 0;
        
        // 事件
        public event Action<GameObject, float> OnBuildingScoreUpdated;
        public event Action<float> OnTotalScoreUpdated;
        
        private void Start()
        {
            if (curvatureCalculator == null)
                curvatureCalculator = GetComponent<GaussianCurvatureCalculator>();
                
            if (meshSaliencyCalculator == null)
                meshSaliencyCalculator = GetComponent<MeshSaliencyCalculator>();
                
            if (viewer == null)
                viewer = Camera.main.transform;
                
            // 启动定期更新
            StartCoroutine(UpdateVisibleBuildings());
        }
        
        /// <summary>
        /// 初始化场景中所有建筑的显著性数据
        /// </summary>
        public void InitializeBuildingData(List<GameObject> buildings)
        {
            buildingSaliencyData.Clear();
            
            foreach (var building in buildings)
            {
                if (building == null) continue;
                
                StartCoroutine(CalculateBuildingSaliency(building));
            }
        }
        
        /// <summary>
        /// 计算单个建筑的显著性数据（协程，避免卡顿）
        /// </summary>
        private IEnumerator CalculateBuildingSaliency(GameObject building)
        {
            // 计算高斯曲率
            SaliencyData data = curvatureCalculator.CalculateCurvatureData(building);
            
            // 让出一帧
            yield return null;
            
            // 计算网格显著性
            meshSaliencyCalculator.CalculateMeshSaliency(data);
            
            // 计算综合得分
            data.CalculateCombinedScore();
            
            buildingSaliencyData[building] = data;
            
            if (logScores)
            {
                Debug.Log($"建筑 {building.name} 初始化完成 - 综合显著性得分: {data.combinedSaliencyScore:F4}");
            }
        }
        
        /// <summary>
        /// 定期更新可见建筑
        /// </summary>
        private IEnumerator UpdateVisibleBuildings()
        {
            while (true)
            {
                // 检测视野内的建筑
                DetectVisibleBuildings();
                
                // 更新可见建筑的累计时间
                UpdateVisibleDurations();
                
                // 计算并更新得分
                UpdateBuildingScores();
                
                yield return new WaitForSeconds(updateInterval);
            }
        }
        
        /// <summary>
        /// 检测视野内的建筑
        /// </summary>
        private void DetectVisibleBuildings()
        {
            if (viewer == null) return;
            
            // 找到检测范围内的所有建筑
            Collider[] colliders = Physics.OverlapSphere(viewer.position, detectionRadius, buildingLayer);
            HashSet<GameObject> currentlyVisible = new HashSet<GameObject>();
            
            foreach (var collider in colliders)
            {
                GameObject building = collider.gameObject;
                
                // 检查是否已初始化显著性数据
                if (!buildingSaliencyData.ContainsKey(building))
                    continue;
                    
                // 计算建筑中心与观察者的方向
                Vector3 buildingCenter = collider.bounds.center;
                Vector3 directionToBuilding = (buildingCenter - viewer.position).normalized;
                
                // 检查是否在视野范围内
                float angle = Vector3.Angle(viewer.forward, directionToBuilding);
                if (angle > fieldOfViewAngle)
                    continue;
                    
                // 检查是否有遮挡
                if (IsBuildingVisible(buildingCenter))
                {
                    currentlyVisible.Add(building);
                }
            }
            
            // 更新可见建筑集合
            visibleBuildings.Clear();
            foreach (var building in currentlyVisible)
            {
                visibleBuildings[building] = visibleBuildings.ContainsKey(building) ? visibleBuildings[building] : 0;
            }
        }
        
        /// <summary>
        /// 检查建筑是否可见（无遮挡）
        /// </summary>
        private bool IsBuildingVisible(Vector3 buildingPosition)
        {
            if (viewer == null) return false;
            
            Vector3 direction = buildingPosition - viewer.position;
            float distance = direction.magnitude;
            
            // 射线检测
            if (Physics.Raycast(viewer.position, direction.normalized, out RaycastHit hit, distance))
            {
                // 检查是否击中了建筑本身
                return buildingSaliencyData.ContainsKey(hit.collider.gameObject);
            }
            
            return true;
        }
        
        /// <summary>
        /// 更新可见建筑的累计时间
        /// </summary>
        private void UpdateVisibleDurations()
        {
            foreach (var kvp in visibleBuildings)
            {
                visibleBuildings[kvp.Key] = kvp.Value + updateInterval;
            }
        }
        
        /// <summary>
        /// 更新建筑的累计得分
        /// </summary>
        private void UpdateBuildingScores()
        {
            TotalAccumulatedScore = 0;
            
            foreach (var kvp in visibleBuildings)
            {
                GameObject building = kvp.Key;
                float duration = kvp.Value;
                
                if (!buildingSaliencyData.ContainsKey(building))
                    continue;
                    
                SaliencyData data = buildingSaliencyData[building];
                
                // 计算距离因子（越近权重越高）
                float distance = Vector3.Distance(viewer.position, building.transform.position);
                float distanceFactor = Mathf.Clamp01(1 - (distance / detectionRadius));
                
                // 计算角度因子（越在视野中心权重越高）
                Vector3 direction = (building.transform.position - viewer.position).normalized;
                float angle = Vector3.Angle(viewer.forward, direction);
                float angleFactor = Mathf.Clamp01(1 - (angle / fieldOfViewAngle));
                
                // 计算持续时间因子（可见时间越长权重越高）
                float durationFactor = Mathf.Clamp01(duration / 10f); // 10秒后达到最大值
                
                // 计算加权因子
                float totalWeight = distanceWeight + angleWeight + durationWeight;
                float weightedFactor = 
                    (distanceFactor * distanceWeight + 
                     angleFactor * angleWeight + 
                     durationFactor * durationWeight) / totalWeight;
                
                // 计算当前帧的得分
                float frameScore = data.combinedSaliencyScore * weightedFactor * updateInterval;
                
                // 更新累计得分
                if (!accumulatedScores.ContainsKey(building))
                    accumulatedScores[building] = 0;
                    
                accumulatedScores[building] += frameScore;
                TotalAccumulatedScore += frameScore;
                
                // 触发事件
                OnBuildingScoreUpdated?.Invoke(building, accumulatedScores[building]);
                
                if (logScores)
                {
                    Debug.Log($"建筑 {building.name} 累计得分: {accumulatedScores[building]:F4}");
                }
            }
            
            // 触发总得分更新事件
            OnTotalScoreUpdated?.Invoke(TotalAccumulatedScore);
        }
        
        /// <summary>
        /// 重置路径评估
        /// </summary>
        public void ResetEvaluation()
        {
            visibleBuildings.Clear();
            accumulatedScores.Clear();
            TotalAccumulatedScore = 0;
            
            OnTotalScoreUpdated?.Invoke(TotalAccumulatedScore);
        }
        
        /// <summary>
        /// 获取指定建筑的累计得分
        /// </summary>
        public float GetBuildingAccumulatedScore(GameObject building)
        {
            if (accumulatedScores.TryGetValue(building, out float score))
                return score;
                
            return 0;
        }
        
        /// <summary>
        /// 获取所有建筑的累计得分
        /// </summary>
        public Dictionary<GameObject, float> GetAllAccumulatedScores()
        {
            return new Dictionary<GameObject, float>(accumulatedScores);
        }
        
        private void OnDrawGizmos()
        {
            if (!drawGizmos || viewer == null) return;
            
            // 绘制检测范围
            Gizmos.color = new Color(0, 1, 0, 0.2f);
            Gizmos.DrawSphere(viewer.position, detectionRadius);
            
            // 绘制视野范围
            Gizmos.color = new Color(1, 0, 0, 0.2f);
            Vector3 fovLine1 = Quaternion.Euler(0, fieldOfViewAngle, 0) * viewer.forward * detectionRadius;
            Vector3 fovLine2 = Quaternion.Euler(0, -fieldOfViewAngle, 0) * viewer.forward * detectionRadius;
            Gizmos.DrawLine(viewer.position, viewer.position + fovLine1);
            Gizmos.DrawLine(viewer.position, viewer.position + fovLine2);
            
            // 绘制可见建筑
            Gizmos.color = new Color(0, 0, 1, 0.5f);
            foreach (var building in visibleBuildings.Keys)
            {
                if (building != null)
                {
                    Gizmos.DrawWireCube(building.GetComponent<Collider>().bounds.center, 
                                      building.GetComponent<Collider>().bounds.size);
                }
            }
        }
    }
}
