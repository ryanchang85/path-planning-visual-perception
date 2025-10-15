using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IGAPathfinding
{
    public class IGAPathUIController : MonoBehaviour
    {
        [Header("路径管理器")]
        public IGAPathManager pathManager;
        
        [Header("控制按钮")]
        public Button startEvolutionButton;
        public Button stopEvolutionButton;
        public Button resetEvolutionButton;
        public Button nextGenerationButton;
        
        [Header("路径点设置")]
        public InputField startXInput;
        public InputField startYInput;
        public InputField startZInput;
        public InputField endXInput;
        public InputField endYInput;
        public InputField endZInput;
        public Button setStartButton;
        public Button setEndButton;
        public Button randomPointsButton;
        
        [Header("遗传算法参数")]
        public InputField populationSizeInput;
        public InputField segmentCountInput;
        public InputField mutationRateInput;
        public InputField crossoverRateInput;
        public InputField maxGenerationsInput;
        public Button applyParametersButton;
        
        [Header("评价参数权重")]
        public Slider lengthWeightSlider;
        public Slider smoothnessWeightSlider;
        public Slider safetyWeightSlider;
        public Slider terrainWeightSlider;
        public Text lengthWeightText;
        public Text smoothnessWeightText;
        public Text safetyWeightText;
        public Text terrainWeightText;
        
        [Header("路径评价UI")]
        public GameObject evaluationPanel;
        public GameObject pathRatingPrefab;
        public Transform ratingContainer;
        public Button submitRatingsButton;
        
        [Header("状态与信息显示")]
        public Text generationText;
        public Text bestFitnessText;
        public Text averageFitnessText;
        public Text statusText;
        public Text bestPathInfoText;
        
        [Header("可视化设置")]
        public Toggle visualizePathsToggle;
        public Toggle visualizeBestPathToggle;
        public Toggle visualizeObstaclesToggle;
        
        // 存储用户评分的列表
        private List<Slider> ratingSliders = new List<Slider>();
        private List<PathChromosome> currentPopulation;
        
        private void Start()
        {
            // 绑定按钮事件
            if (startEvolutionButton != null)
                startEvolutionButton.onClick.AddListener(StartEvolution);
                
            if (stopEvolutionButton != null)
                stopEvolutionButton.onClick.AddListener(StopEvolution);
                
            if (resetEvolutionButton != null)
                resetEvolutionButton.onClick.AddListener(ResetEvolution);
                
            if (nextGenerationButton != null)
                nextGenerationButton.onClick.AddListener(NextGeneration);
                
            if (setStartButton != null)
                setStartButton.onClick.AddListener(SetStartPoint);
                
            if (setEndButton != null)
                setEndButton.onClick.AddListener(SetEndPoint);
                
            if (randomPointsButton != null)
                randomPointsButton.onClick.AddListener(SetRandomPoints);
                
            if (applyParametersButton != null)
                applyParametersButton.onClick.AddListener(ApplyParameters);
                
            if (submitRatingsButton != null)
                submitRatingsButton.onClick.AddListener(SubmitRatings);
                
            // 绑定可视化选项
            if (visualizePathsToggle != null)
            {
                visualizePathsToggle.onValueChanged.AddListener(OnVisualizePathsChanged);
                if (pathManager != null)
                    visualizePathsToggle.isOn = pathManager.visualizePaths;
            }
                
            if (visualizeBestPathToggle != null)
            {
                visualizeBestPathToggle.onValueChanged.AddListener(OnVisualizeBestPathChanged);
                if (pathManager != null)
                    visualizeBestPathToggle.isOn = pathManager.visualizeBestPath;
            }
                
            if (visualizeObstaclesToggle != null)
            {
                visualizeObstaclesToggle.onValueChanged.AddListener(OnVisualizeObstaclesChanged);
                if (pathManager != null)
                    visualizeObstaclesToggle.isOn = pathManager.visualizeObstacles;
            }
            
            // 绑定权重滑块
            if (lengthWeightSlider != null)
            {
                lengthWeightSlider.onValueChanged.AddListener(OnLengthWeightChanged);
                if (pathManager != null)
                    lengthWeightSlider.value = pathManager.lengthWeight;
            }
                
            if (smoothnessWeightSlider != null)
            {
                smoothnessWeightSlider.onValueChanged.AddListener(OnSmoothnessWeightChanged);
                if (pathManager != null)
                    smoothnessWeightSlider.value = pathManager.smoothnessWeight;
            }
                
            if (safetyWeightSlider != null)
            {
                safetyWeightSlider.onValueChanged.AddListener(OnSafetyWeightChanged);
                if (pathManager != null)
                    safetyWeightSlider.value = pathManager.safetyWeight;
            }
                
            if (terrainWeightSlider != null)
            {
                terrainWeightSlider.onValueChanged.AddListener(OnTerrainWeightChanged);
                if (pathManager != null)
                    terrainWeightSlider.value = pathManager.terrainFitnessWeight;
            }
            
            // 初始化参数输入框
            InitializeParameterInputs();
            
            // 初始化路径点输入框
            InitializePathPointInputs();
            
            // 初始化权重文本
            UpdateWeightTexts();
            
            // 注册事件
            if (pathManager != null)
            {
                pathManager.OnGenerationReady += OnGenerationReady;
                pathManager.OnBestPathFound += OnBestPathFound;
                pathManager.OnGenerationUpdated += OnGenerationUpdated;
                pathManager.OnStatusChanged += OnStatusChanged;
            }
            
            // 初始化评价面板
            if (evaluationPanel != null)
                evaluationPanel.SetActive(false);
                
            OnStatusChanged("就绪");
        }
        
        private void OnDestroy()
        {
            // 取消注册事件
            if (pathManager != null)
            {
                pathManager.OnGenerationReady -= OnGenerationReady;
                pathManager.OnBestPathFound -= OnBestPathFound;
                pathManager.OnGenerationUpdated -= OnGenerationUpdated;
                pathManager.OnStatusChanged -= OnStatusChanged;
            }
        }
        
        /// <summary>
        /// 初始化参数输入框
        /// </summary>
        private void InitializeParameterInputs()
        {
            if (pathManager == null) return;
            
            if (populationSizeInput != null)
                populationSizeInput.text = pathManager.populationSize.ToString();
                
            if (segmentCountInput != null)
                segmentCountInput.text = pathManager.pathSegmentCount.ToString();
                
            if (mutationRateInput != null)
                mutationRateInput.text = pathManager.mutationRate.ToString("F2");
                
            if (crossoverRateInput != null)
                crossoverRateInput.text = pathManager.crossoverRate.ToString("F2");
                
            if (maxGenerationsInput != null)
                maxGenerationsInput.text = pathManager.maxGenerations.ToString();
        }
        
        /// <summary>
        /// 初始化路径点输入框
        /// </summary>
        private void InitializePathPointInputs()
        {
            if (pathManager == null) return;
            
            if (startXInput != null)
                startXInput.text = pathManager.startPoint.x.ToString("F1");
                
            if (startYInput != null)
                startYInput.text = pathManager.startPoint.y.ToString("F1");
                
            if (startZInput != null)
                startZInput.text = pathManager.startPoint.z.ToString("F1");
                
            if (endXInput != null)
                endXInput.text = pathManager.endPoint.x.ToString("F1");
                
            if (endYInput != null)
                endYInput.text = pathManager.endPoint.y.ToString("F1");
                
            if (endZInput != null)
                endZInput.text = pathManager.endPoint.z.ToString("F1");
        }
        
        /// <summary>
        /// 开始进化
        /// </summary>
        public void StartEvolution()
        {
            if (pathManager == null) return;
            
            // 清除现有评分控件
            ClearRatingControls();
            
            pathManager.StartEvolution();
            
            // 更新按钮状态
            UpdateButtonStates(true);
        }
        
        /// <summary>
        /// 停止进化
        /// </summary>
        public void StopEvolution()
        {
            if (pathManager == null) return;
            
            pathManager.StopEvolution();
            
            // 隐藏评价面板
            if (evaluationPanel != null)
                evaluationPanel.SetActive(false);
                
            // 清除评分控件
            ClearRatingControls();
            
            // 更新按钮状态
            UpdateButtonStates(false);
        }
        
        /// <summary>
        /// 重置进化
        /// </summary>
        public void ResetEvolution()
        {
            if (pathManager == null) return;
            
            pathManager.ResetEvolution();
            
            // 隐藏评价面板
            if (evaluationPanel != null)
                evaluationPanel.SetActive(false);
                
            // 清除评分控件
            ClearRatingControls();
            
            // 重置显示
            if (generationText != null) generationText.text = "代数: 0";
            if (bestFitnessText != null) bestFitnessText.text = "最佳适应度: 0";
            if (averageFitnessText != null) averageFitnessText.text = "平均适应度: 0";
            if (bestPathInfoText != null) bestPathInfoText.text = "最佳路径信息: 无";
            
            // 更新按钮状态
            UpdateButtonStates(false);
        }
        
        /// <summary>
        /// 进入下一代（仅用于非交互式模式）
        /// </summary>
        public void NextGeneration()
        {
            if (pathManager == null || currentPopulation == null) return;
            
            // 使用算法自身评分生成下一代（无用户输入）
            List<float> autoScores = new List<float>();
            foreach (var chromosome in currentPopulation)
            {
                autoScores.Add(chromosome.fitness * 10); // 映射到0-10范围
            }
            
            pathManager.ProcessUserEvaluation(autoScores);
        }
        
        /// <summary>
        /// 设置起点
        /// </summary>
        public void SetStartPoint()
        {
            if (pathManager == null) return;
            
            if (float.TryParse(startXInput.text, out float x) &&
                float.TryParse(startYInput.text, out float y) &&
                float.TryParse(startZInput.text, out float z))
            {
                pathManager.SetStartPoint(new Vector3(x, y, z));
                
                // 更新输入框显示（可能已被约束）
                startXInput.text = pathManager.startPoint.x.ToString("F1");
                startYInput.text = pathManager.startPoint.y.ToString("F1");
                startZInput.text = pathManager.startPoint.z.ToString("F1");
            }
            else
            {
                OnStatusChanged("无效的起点坐标");
            }
        }
        
        /// <summary>
        /// 设置终点
        /// </summary>
        public void SetEndPoint()
        {
            if (pathManager == null) return;
            
            if (float.TryParse(endXInput.text, out float x) &&
                float.TryParse(endYInput.text, out float y) &&
                float.TryParse(endZInput.text, out float z))
            {
                pathManager.SetEndPoint(new Vector3(x, y, z));
                
                // 更新输入框显示（可能已被约束）
                endXInput.text = pathManager.endPoint.x.ToString("F1");
                endYInput.text = pathManager.endPoint.y.ToString("F1");
                endZInput.text = pathManager.endPoint.z.ToString("F1");
            }
            else
            {
                OnStatusChanged("无效的终点坐标");
            }
        }
        
        /// <summary>
        /// 设置随机路径点
        /// </summary>
        public void SetRandomPoints()
        {
            if (pathManager == null) return;
            
            Vector3 center = pathManager.environmentCenter;
            Vector3 halfSize = pathManager.environmentSize / 2 * 0.7f;
            
            // 随机起点
            Vector3 randomStart = new Vector3(
                center.x + UnityEngine.Random.Range(-halfSize.x, halfSize.x),
                center.y,
                center.z + UnityEngine.Random.Range(-halfSize.z, 0)
            );
            
            // 随机终点
            Vector3 randomEnd = new Vector3(
                center.x + UnityEngine.Random.Range(-halfSize.x, halfSize.x),
                center.y,
                center.z + UnityEngine.Random.Range(0, halfSize.z)
            );
            
            // 设置路径点
            pathManager.SetStartPoint(randomStart);
            pathManager.SetEndPoint(randomEnd);
            
            // 更新输入框
            startXInput.text = randomStart.x.ToString("F1");
            startYInput.text = randomStart.y.ToString("F1");
            startZInput.text = randomStart.z.ToString("F1");
            
            endXInput.text = randomEnd.x.ToString("F1");
            endYInput.text = randomEnd.y.ToString("F1");
            endZInput.text = randomEnd.z.ToString("F1");
        }
        
        /// <summary>
        /// 应用参数设置
        /// </summary>
        public void ApplyParameters()
        {
            if (pathManager == null) return;
            
            // 应用种群参数
            if (int.TryParse(populationSizeInput.text, out int populationSize) && populationSize > 0)
                pathManager.populationSize = populationSize;
                
            if (int.TryParse(segmentCountInput.text, out int segmentCount) && segmentCount >= 2)
                pathManager.pathSegmentCount = segmentCount;
                
            if (float.TryParse(mutationRateInput.text, out float mutationRate))
                pathManager.mutationRate = Mathf.Clamp01(mutationRate);
                
            if (float.TryParse(crossoverRateInput.text, out float crossoverRate))
                pathManager.crossoverRate = Mathf.Clamp01(crossoverRate);
                
            if (int.TryParse(maxGenerationsInput.text, out int maxGenerations) && maxGenerations > 0)
                pathManager.maxGenerations = maxGenerations;
            
            // 重新初始化可视化组件以适应新的种群大小
            if (pathManager != null)
            {
                // 这会销毁并重新创建路径渲染器
                // 在实际实现中，可能需要更优雅的处理方式
                StopEvolution();
            }
                
            OnStatusChanged("参数已应用");
        }
        
        /// <summary>
        /// 提交用户评分
        /// </summary>
        public void SubmitRatings()
        {
            if (pathManager == null || currentPopulation == null || ratingSliders.Count != currentPopulation.Count)
                return;
            
            // 收集用户评分
            List<float> userScores = new List<float>();
            foreach (var slider in ratingSliders)
            {
                userScores.Add(slider.value);
            }
            
            // 提交评分并生成下一代
            pathManager.ProcessUserEvaluation(userScores);
            
            // 清除现有评分控件
            ClearRatingControls();
        }
        
        /// <summary>
        /// 当新一代准备好时的回调
        /// </summary>
        private void OnGenerationReady(List<PathChromosome> population)
        {
            currentPopulation = population;
            
            // 创建评分控件
            CreateRatingControls(population.Count);
            
            // 显示评价面板
            if (evaluationPanel != null)
                evaluationPanel.SetActive(true);
        }
        
        /// <summary>
        /// 当最佳路径更新时的回调
        /// </summary>
        private void OnBestPathFound(PathChromosome bestPath)
        {
            if (bestPath == null || pathManager == null) return;
            
            // 计算最佳路径信息
            List<Vector3> fullPath = pathManager.GetFullPath(bestPath);
            
            // 计算路径长度
            float pathLength = 0;
            for (int i = 0; i < fullPath.Count - 1; i++)
            {
                pathLength += Vector3.Distance(fullPath[i], fullPath[i + 1]);
            }
            
            // 更新最佳路径信息显示
            if (bestPathInfoText != null)
            {
                bestPathInfoText.text = string.Format(
                    "最佳路径信息: 长度 {0:F2}, 平滑度 {1:F2}, 安全性 {2:F2}, 地形适配 {3:F2}",
                    pathLength,
                    bestPath.smoothnessFitness,
                    bestPath.safetyFitness,
                    bestPath.terrainFitness
                );
            }
        }
        
        /// <summary>
        /// 当新一代更新时的回调
        /// </summary>
        private void OnGenerationUpdated(int generation, float bestFitness, float averageFitness)
        {
            if (generationText != null)
                generationText.text = $"代数: {generation}";
                
            if (bestFitnessText != null)
                bestFitnessText.text = $"最佳适应度: {bestFitness:F4}";
                
            if (averageFitnessText != null)
                averageFitnessText.text = $"平均适应度: {averageFitness:F4}";
        }
        
        /// <summary>
        /// 当状态改变时的回调
        /// </summary>
        private void OnStatusChanged(string status)
        {
            if (statusText != null)
                statusText.text = $"状态: {status}";
        }
        
        /// <summary>
        /// 创建评分控件
        /// </summary>
        private void CreateRatingControls(int count)
        {
            // 清除现有控件
            ClearRatingControls();
            
            if (pathRatingPrefab == null || ratingContainer == null) return;
            
            // 创建新的评分控件
            for (int i = 0; i < count; i++)
            {
                GameObject ratingObj = Instantiate(pathRatingPrefab, ratingContainer);
                ratingObj.name = $"PathRating_{i}";
                
                // 设置路径编号
                Text pathNumberText = ratingObj.GetComponentInChildren<Text>();
                if (pathNumberText != null)
                {
                    pathNumberText.text = $"路径 {i + 1}";
                }
                
                // 获取滑块组件
                Slider slider = ratingObj.GetComponentInChildren<Slider>();
                if (slider != null)
                {
                    slider.minValue = 0;
                    slider.maxValue = 10;
                    slider.value = 5; // 默认值
                    ratingSliders.Add(slider);
                }
            }
        }
        
        /// <summary>
        /// 清除评分控件
        /// </summary>
        private void ClearRatingControls()
        {
            ratingSliders.Clear();
            
            if (ratingContainer != null)
            {
                foreach (Transform child in ratingContainer)
                {
                    Destroy(child.gameObject);
                }
            }
        }
        
        /// <summary>
        /// 更新按钮状态
        /// </summary>
        private void UpdateButtonStates(bool isRunning)
        {
            if (startEvolutionButton != null)
                startEvolutionButton.interactable = !isRunning;
                
            if (stopEvolutionButton != null)
                stopEvolutionButton.interactable = isRunning;
                
            if (resetEvolutionButton != null)
                resetEvolutionButton.interactable = true;
                
            if (nextGenerationButton != null)
                nextGenerationButton.interactable = isRunning;
                
            if (applyParametersButton != null)
                applyParametersButton.interactable = !isRunning;
                
            if (setStartButton != null)
                setStartButton.interactable = !isRunning;
                
            if (setEndButton != null)
                setEndButton.interactable = !isRunning;
                
            if (randomPointsButton != null)
                randomPointsButton.interactable = !isRunning;
        }
        
        /// <summary>
        /// 可视化选项变更处理
        /// </summary>
        private void OnVisualizePathsChanged(bool value)
        {
            if (pathManager != null)
                pathManager.visualizePaths = value;
        }
        
        private void OnVisualizeBestPathChanged(bool value)
        {
            if (pathManager != null)
                pathManager.visualizeBestPath = value;
        }
        
        private void OnVisualizeObstaclesChanged(bool value)
        {
            if (pathManager != null)
                pathManager.visualizeObstacles = value;
        }
        
        /// <summary>
        /// 权重变更处理
        /// </summary>
        private void OnLengthWeightChanged(float value)
        {
            if (pathManager != null)
            {
                pathManager.lengthWeight = value;
                UpdateWeightTexts();
                NormalizeWeights();
            }
        }
        
        private void OnSmoothnessWeightChanged(float value)
        {
            if (pathManager != null)
            {
                pathManager.smoothnessWeight = value;
                UpdateWeightTexts();
                NormalizeWeights();
            }
        }
        
        private void OnSafetyWeightChanged(float value)
        {
            if (pathManager != null)
            {
                pathManager.safetyWeight = value;
                UpdateWeightTexts();
                NormalizeWeights();
            }
        }
        
        private void OnTerrainWeightChanged(float value)
        {
            if (pathManager != null)
            {
                pathManager.terrainFitnessWeight = value;
                UpdateWeightTexts();
                NormalizeWeights();
            }
        }
        
        /// <summary>
        /// 更新权重显示文本
        /// </summary>
        private void UpdateWeightTexts()
        {
            if (pathManager == null) return;
            
            if (lengthWeightText != null)
                lengthWeightText.text = $"长度权重: {pathManager.lengthWeight:F2}";
                
            if (smoothnessWeightText != null)
                smoothnessWeightText.text = $"平滑度权重: {pathManager.smoothnessWeight:F2}";
                
            if (safetyWeightText != null)
                safetyWeightText.text = $"安全性权重: {pathManager.safetyWeight:F2}";
                
            if (terrainWeightText != null)
                terrainWeightText.text = $"地形权重: {pathManager.terrainFitnessWeight:F2}";
        }
        
        /// <summary>
        /// 归一化权重，确保总和为1
        /// </summary>
        private void NormalizeWeights()
        {
            if (pathManager == null) return;
            
            float total = pathManager.lengthWeight + pathManager.smoothnessWeight + 
                         pathManager.safetyWeight + pathManager.terrainFitnessWeight;
                         
            if (total > 0)
            {
                pathManager.lengthWeight /= total;
                pathManager.smoothnessWeight /= total;
                pathManager.safetyWeight /= total;
                pathManager.terrainFitnessWeight /= total;
                
                // 更新滑块位置以反映归一化后的值
                if (lengthWeightSlider != null)
                    lengthWeightSlider.value = pathManager.lengthWeight;
                    
                if (smoothnessWeightSlider != null)
                    smoothnessWeightSlider.value = pathManager.smoothnessWeight;
                    
                if (safetyWeightSlider != null)
                    safetyWeightSlider.value = pathManager.safetyWeight;
                    
                if (terrainWeightSlider != null)
                    terrainWeightSlider.value = pathManager.terrainFitnessWeight;
            }
        }
    }
}
