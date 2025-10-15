using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SaliencyPathEvaluation
{
    /// <summary>
    /// 路径显著性评估的UI控制器
    /// </summary>
    public class SaliencyPathUIController : MonoBehaviour
    {
        [Header("评估管理器")]
        public PathSaliencyEvaluator evaluator;
        
        [Header("UI元素")]
        public Text totalScoreText;
        public Transform buildingListContainer;
        public GameObject buildingScorePrefab;
        public Button resetButton;
        public Slider distanceWeightSlider;
        public Slider angleWeightSlider;
        public Slider durationWeightSlider;
        public Text distanceWeightText;
        public Text angleWeightText;
        public Text durationWeightText;
        
        // 存储建筑UI项的映射
        private Dictionary<GameObject, GameObject> buildingUIItems = new Dictionary<GameObject, GameObject>();
        
        private void Start()
        {
            if (evaluator != null)
            {
                // 注册事件
                evaluator.OnBuildingScoreUpdated += OnBuildingScoreUpdated;
                evaluator.OnTotalScoreUpdated += OnTotalScoreUpdated;
                
                // 初始化权重滑块
                distanceWeightSlider.value = evaluator.distanceWeight;
                angleWeightSlider.value = evaluator.angleWeight;
                durationWeightSlider.value = evaluator.durationWeight;
                
                UpdateWeightTexts();
            }
            
            if (resetButton != null)
            {
                resetButton.onClick.AddListener(OnResetClicked);
            }
            
            // 注册权重滑块事件
            distanceWeightSlider.onValueChanged.AddListener(OnDistanceWeightChanged);
            angleWeightSlider.onValueChanged.AddListener(OnAngleWeightChanged);
            durationWeightSlider.onValueChanged.AddListener(OnDurationWeightChanged);
            
            // 初始化文本
            if (totalScoreText != null)
                totalScoreText.text = "总累计得分: 0.00";
        }
        
        /// <summary>
        /// 当建筑得分更新时
        /// </summary>
        private void OnBuildingScoreUpdated(GameObject building, float score)
        {
            // 如果没有UI项，则创建
            if (!buildingUIItems.ContainsKey(building) || buildingUIItems[building] == null)
            {
                CreateBuildingUIItem(building);
            }
            
            // 更新分数显示
            Text scoreText = buildingUIItems[building].GetComponentInChildren<Text>();
            if (scoreText != null)
            {
                scoreText.text = $"{building.name}: {score:F4}";
            }
            
            // 按分数排序
            SortBuildingUIItems();
        }
        
        /// <summary>
        /// 当总得分更新时
        /// </summary>
        private void OnTotalScoreUpdated(float totalScore)
        {
            if (totalScoreText != null)
            {
                totalScoreText.text = $"总累计得分: {totalScore:F4}";
            }
        }
        
        /// <summary>
        /// 创建建筑UI项
        /// </summary>
        private void CreateBuildingUIItem(GameObject building)
        {
            if (buildingScorePrefab == null || buildingListContainer == null)
                return;
                
            GameObject uiItem = Instantiate(buildingScorePrefab, buildingListContainer);
            buildingUIItems[building] = uiItem;
            
            // 初始化显示
            Text scoreText = uiItem.GetComponentInChildren<Text>();
            if (scoreText != null)
            {
                scoreText.text = $"{building.name}: 0.0000";
            }
        }
        
        /// <summary>
        /// 按分数排序建筑UI项
        /// </summary>
        private void SortBuildingUIItems()
        {
            // 获取排序后的建筑列表
            List<GameObject> sortedBuildings = new List<GameObject>(buildingUIItems.Keys);
            sortedBuildings.Sort((a, b) => 
                evaluator.GetBuildingAccumulatedScore(b).CompareTo(evaluator.GetBuildingAccumulatedScore(a)));
            
            // 重新排列UI项
            foreach (var building in sortedBuildings)
            {
                if (buildingUIItems.ContainsKey(building) && buildingUIItems[building] != null)
                {
                    buildingUIItems[building].transform.SetAsLastSibling();
                }
            }
        }
        
        /// <summary>
        /// 重置按钮点击事件
        /// </summary>
        private void OnResetClicked()
        {
            if (evaluator != null)
            {
                evaluator.ResetEvaluation();
                
                // 清除UI项
                foreach (var uiItem in buildingUIItems.Values)
                {
                    Destroy(uiItem);
                }
                buildingUIItems.Clear();
            }
        }
        
        /// <summary>
        /// 距离权重变化事件
        /// </summary>
        private void OnDistanceWeightChanged(float value)
        {
            if (evaluator != null)
            {
                evaluator.distanceWeight = value;
                UpdateWeightTexts();
            }
        }
        
        /// <summary>
        /// 角度权重变化事件
        /// </summary>
        private void OnAngleWeightChanged(float value)
        {
            if (evaluator != null)
            {
                evaluator.angleWeight = value;
                UpdateWeightTexts();
            }
        }
        
        /// <summary>
        /// 持续时间权重变化事件
        /// </summary>
        private void OnDurationWeightChanged(float value)
        {
            if (evaluator != null)
            {
                evaluator.durationWeight = value;
                UpdateWeightTexts();
            }
        }
        
        /// <summary>
        /// 更新权重文本显示
        /// </summary>
        private void UpdateWeightTexts()
        {
            if (evaluator == null) return;
            
            distanceWeightText.text = $"距离权重: {evaluator.distanceWeight:F2}";
            angleWeightText.text = $"角度权重: {evaluator.angleWeight:F2}";
            durationWeightText.text = $"持续时间权重: {evaluator.durationWeight:F2}";
        }
    }
}
