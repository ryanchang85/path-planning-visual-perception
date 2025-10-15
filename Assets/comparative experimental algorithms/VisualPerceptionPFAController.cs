using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace VPPFA
{
    public class VisualPerceptionPFAController : MonoBehaviour
    {
        [Header("算法核心管理器")]
        public VisualPerceptionPFAManager vppfaManager;
        
        [Header("控制按钮")]
        public Button startButton;
        public Button stopButton;
        public Button resetButton;
        public Button updateEnvironmentButton;
        
        [Header("迭代与状态显示")]
        public Slider iterationSlider;
        public Text iterationText;
        public Text statusText;
        public Text pathInfoText;
        
        [Header("路径点设置")]
        public InputField startXInput;
        public InputField startYInput;
        public InputField startZInput;
        public InputField targetXInput;
        public InputField targetYInput;
        public InputField targetZInput;
        public Button setStartButton;
        public Button setTargetButton;
        public Button randomStartTargetButton;
        
        [Header("核心参数调整")]
        public Slider antCountSlider;
        public Slider perceptionRangeSlider;
        public Slider viewAngleSlider;
        public Slider attractionWeightSlider;
        public Slider repulsionWeightSlider;
        public Text antCountText;
        public Text perceptionRangeText;
        public Text viewAngleText;
        public Text attractionWeightText;
        public Text repulsionWeightText;
        
        [Header("高级参数设置")]
        public GameObject advancedSettingsPanel;
        public Button toggleAdvancedButton;
        public Slider pheromoneWeightSlider;
        public Slider pheromoneEvaporationSlider;
        public Slider maxIterationsSlider;
        public Slider obstacleAvoidanceDistanceSlider;
        public Toggle useDynamicViewRangeToggle;
        public Toggle visualizePerceptionToggle;
        public Text pheromoneWeightText;
        public Text pheromoneEvaporationText;
        public Text maxIterationsText;
        public Text obstacleAvoidanceDistanceText;
        
        private Coroutine algorithmCoroutine;
        private bool isRunning = false;

        private void Start()
        {
            // 绑定按钮事件
            if (startButton != null)
                startButton.onClick.AddListener(StartAlgorithm);
                
            if (stopButton != null)
                stopButton.onClick.AddListener(StopAlgorithm);
                
            if (resetButton != null)
                resetButton.onClick.AddListener(ResetAlgorithm);
                
            if (updateEnvironmentButton != null)
                updateEnvironmentButton.onClick.AddListener(UpdateEnvironment);
                
            if (setStartButton != null)
                setStartButton.onClick.AddListener(SetStartPoint);
                
            if (setTargetButton != null)
                setTargetButton.onClick.AddListener(SetTargetPoint);
                
            if (randomStartTargetButton != null)
                randomStartTargetButton.onClick.AddListener(SetRandomStartTarget);
                
            if (toggleAdvancedButton != null)
                toggleAdvancedButton.onClick.AddListener(ToggleAdvancedSettings);
                
            // 初始化参数滑块
            InitializeParameterSliders();
            
            // 初始化坐标输入框
            InitializePositionInputs();
            
            // 初始化高级设置面板状态
            if (advancedSettingsPanel != null)
            {
                advancedSettingsPanel.SetActive(false);
            }
            
            // 注册事件
            if (vppfaManager != null)
            {
                vppfaManager.OnIterationUpdated += UpdateIterationDisplay;
                vppfaManager.OnPathFound += OnPathFound;
            }
            
            UpdateStatusText("系统就绪");
        }

        private void OnDestroy()
        {
            // 取消注册事件
            if (vppfaManager != null)
            {
                vppfaManager.OnIterationUpdated -= UpdateIterationDisplay;
                vppfaManager.OnPathFound -= OnPathFound;
            }
        }

        /// <summary>
        /// 初始化参数滑块
        /// </summary>
        private void InitializeParameterSliders()
        {
            if (vppfaManager == null) return;
            
            VisualPerceptionPFAParameters parameters = vppfaManager.parameters;
            
            // 蚂蚁数量
            if (antCountSlider != null)
            {
                antCountSlider.minValue = 5;
                antCountSlider.maxValue = 100;
                antCountSlider.wholeNumbers = true;
                antCountSlider.value = parameters.antCount;
                antCountSlider.onValueChanged.AddListener(OnAntCountChanged);
            }
            
            // 感知范围
            if (perceptionRangeSlider != null)
            {
                perceptionRangeSlider.minValue = 1f;
                perceptionRangeSlider.maxValue = 20f;
                perceptionRangeSlider.value = parameters.perceptionRange;
                perceptionRangeSlider.onValueChanged.AddListener(OnPerceptionRangeChanged);
            }
            
            // 视野角度
            if (viewAngleSlider != null)
            {
                viewAngleSlider.minValue = 30f;
                viewAngleSlider.maxValue = 180f;
                viewAngleSlider.value = parameters.viewAngle;
                viewAngleSlider.onValueChanged.AddListener(OnViewAngleChanged);
            }
            
            // 吸引力权重
            if (attractionWeightSlider != null)
            {
                attractionWeightSlider.minValue = 0.1f;
                attractionWeightSlider.maxValue = 5f;
                attractionWeightSlider.value = parameters.attractionWeight;
                attractionWeightSlider.onValueChanged.AddListener(OnAttractionWeightChanged);
            }
            
            // 排斥力权重
            if (repulsionWeightSlider != null)
            {
                repulsionWeightSlider.minValue = 0.1f;
                repulsionWeightSlider.maxValue = 10f;
                repulsionWeightSlider.value = parameters.repulsionWeight;
                repulsionWeightSlider.onValueChanged.AddListener(OnRepulsionWeightChanged);
            }
            
            // 信息素权重
            if (pheromoneWeightSlider != null)
            {
                pheromoneWeightSlider.minValue = 0.1f;
                pheromoneWeightSlider.maxValue = 5f;
                pheromoneWeightSlider.value = parameters.pheromoneWeight;
                pheromoneWeightSlider.onValueChanged.AddListener(OnPheromoneWeightChanged);
            }
            
            // 信息素蒸发率
            if (pheromoneEvaporationSlider != null)
            {
                pheromoneEvaporationSlider.minValue = 0.01f;
                pheromoneEvaporationSlider.maxValue = 0.3f;
                pheromoneEvaporationSlider.value = parameters.pheromoneEvaporationRate;
                pheromoneEvaporationSlider.onValueChanged.AddListener(OnPheromoneEvaporationChanged);
            }
            
            // 最大迭代次数
            if (maxIterationsSlider != null)
            {
                maxIterationsSlider.minValue = 50;
                maxIterationsSlider.maxValue = 1000;
                maxIterationsSlider.wholeNumbers = true;
                maxIterationsSlider.value = parameters.maxIterations;
                maxIterationsSlider.onValueChanged.AddListener(OnMaxIterationsChanged);
            }
            
            // 障碍物规避距离
            if (obstacleAvoidanceDistanceSlider != null)
            {
                obstacleAvoidanceDistanceSlider.minValue = 0.5f;
                obstacleAvoidanceDistanceSlider.maxValue = 5f;
                obstacleAvoidanceDistanceSlider.value = parameters.obstacleAvoidanceDistance;
                obstacleAvoidanceDistanceSlider.onValueChanged.AddListener(OnObstacleAvoidanceDistanceChanged);
            }
            
            // 动态视野范围
            if (useDynamicViewRangeToggle != null)
            {
                useDynamicViewRangeToggle.isOn = parameters.useDynamicViewRange;
                useDynamicViewRangeToggle.onValueChanged.AddListener(OnUseDynamicViewRangeChanged);
            }
            
            // 可视化感知范围
            if (visualizePerceptionToggle != null)
            {
                visualizePerceptionToggle.isOn = parameters.visualizePerception;
                visualizePerceptionToggle.onValueChanged.AddListener(OnVisualizePerceptionChanged);
            }
            
            // 更新参数显示文本
            UpdateParameterTexts();
        }

        /// <summary>
        /// 初始化位置输入框
        /// </summary>
        private void InitializePositionInputs()
        {
            if (vppfaManager == null) return;
            
            Vector3 center = vppfaManager.transform.position;
            
            // 起始点默认值
            if (startXInput != null) startXInput.text = center.x.ToString("F1");
            if (startYInput != null) startYInput.text = center.y.ToString("F1");
            if (startZInput != null) startZInput.text = (center.z - 15).ToString("F1");
            
            // 目标点默认值
            if (targetXInput != null) targetXInput.text = center.x.ToString("F1");
            if (targetYInput != null) targetYInput.text = center.y.ToString("F1");
            if (targetZInput != null) targetZInput.text = (center.z + 15).ToString("F1");
            
            // 迭代滑块
            if (iterationSlider != null)
            {
                iterationSlider.maxValue = vppfaManager.parameters.maxIterations;
                iterationSlider.value = 0;
            }
        }

        /// <summary>
        /// 启动算法
        /// </summary>
        public void StartAlgorithm()
        {
            if (vppfaManager == null || isRunning) return;
            
            isRunning = true;
            algorithmCoroutine = StartCoroutine(vppfaManager.RunVPPFA(OnAlgorithmComplete));
            UpdateStatusText("算法运行中...");
            
            // 禁用参数修改
            SetParametersInteractable(false);
        }

        /// <summary>
        /// 停止算法
        /// </summary>
        public void StopAlgorithm()
        {
            if (algorithmCoroutine != null)
            {
                StopCoroutine(algorithmCoroutine);
                algorithmCoroutine = null;
            }
            
            isRunning = false;
            vppfaManager?.StopVPPFA();
            UpdateStatusText("算法已停止");
            
            // 启用参数修改
            SetParametersInteractable(true);
        }

        /// <summary>
        /// 重置算法
        /// </summary>
        public void ResetAlgorithm()
        {
            StopAlgorithm();
            
            if (vppfaManager != null)
            {
                vppfaManager.ResetVPPFA();
            }
            
            UpdateIterationDisplay(0);
            if (pathInfoText != null)
                pathInfoText.text = "路径信息: 无";
                
            UpdateStatusText("算法已重置");
        }

        /// <summary>
        /// 更新环境信息
        /// </summary>
        public void UpdateEnvironment()
        {
            if (vppfaManager != null)
            {
                vppfaManager.UpdateEnvironmentData();
                UpdateStatusText("环境数据已更新");
            }
        }

        /// <summary>
        /// 设置起始点
        /// </summary>
        public void SetStartPoint()
        {
            if (vppfaManager == null || startXInput == null || startYInput == null || startZInput == null) return;
            
            if (float.TryParse(startXInput.text, out float x) &&
                float.TryParse(startYInput.text, out float y) &&
                float.TryParse(startZInput.text, out float z))
            {
                vppfaManager.SetStartPoint(new Vector3(x, y, z));
                UpdateStatusText("起始点已设置");
            }
            else
            {
                UpdateStatusText("无效的起始点坐标");
            }
        }

        /// <summary>
        /// 设置目标点
        /// </summary>
        public void SetTargetPoint()
        {
            if (vppfaManager == null || targetXInput == null || targetYInput == null || targetZInput == null) return;
            
            if (float.TryParse(targetXInput.text, out float x) &&
                float.TryParse(targetYInput.text, out float y) &&
                float.TryParse(targetZInput.text, out float z))
            {
                vppfaManager.SetTargetPoint(new Vector3(x, y, z));
                UpdateStatusText("目标点已设置");
            }
            else
            {
                UpdateStatusText("无效的目标点坐标");
            }
        }

        /// <summary>
        /// 设置随机起始点和目标点
        /// </summary>
        public void SetRandomStartTarget()
        {
            if (vppfaManager == null) return;
            
            Vector3 center = vppfaManager.transform.position;
            Vector3 halfExtents = vppfaManager.environmentSize / 2 * 0.7f; // 70%的环境范围
            
            // 随机起始点
            Vector3 randomStart = new Vector3(
                center.x + Random.Range(-halfExtents.x, halfExtents.x),
                center.y + Random.Range(-halfExtents.y / 2, halfExtents.y / 2),
                center.z + Random.Range(-halfExtents.z, 0)
            );
            
            // 随机目标点
            Vector3 randomTarget = new Vector3(
                center.x + Random.Range(-halfExtents.x, halfExtents.x),
                center.y + Random.Range(-halfExtents.y / 2, halfExtents.y / 2),
                center.z + Random.Range(0, halfExtents.z)
            );
            
            // 设置点并更新输入框
            vppfaManager.SetStartPoint(randomStart);
            vppfaManager.SetTargetPoint(randomTarget);
            
            startXInput.text = randomStart.x.ToString("F1");
            startYInput.text = randomStart.y.ToString("F1");
            startZInput.text = randomStart.z.ToString("F1");
            
            targetXInput.text = randomTarget.x.ToString("F1");
            targetYInput.text = randomTarget.y.ToString("F1");
            targetZInput.text = randomTarget.z.ToString("F1");
            
            UpdateStatusText("已设置随机起始点和目标点");
        }

        /// <summary>
        /// 切换高级设置面板显示
        /// </summary>
        public void ToggleAdvancedSettings()
        {
            if (advancedSettingsPanel != null)
            {
                advancedSettingsPanel.SetActive(!advancedSettingsPanel.activeSelf);
            }
        }

        /// <summary>
        /// 参数变化回调函数
        /// </summary>
        public void OnAntCountChanged(float value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.antCount = Mathf.RoundToInt(value);
                UpdateParameterTexts();
            }
        }
        
        public void OnPerceptionRangeChanged(float value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.perceptionRange = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnViewAngleChanged(float value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.viewAngle = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnAttractionWeightChanged(float value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.attractionWeight = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnRepulsionWeightChanged(float value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.repulsionWeight = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnPheromoneWeightChanged(float value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.pheromoneWeight = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnPheromoneEvaporationChanged(float value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.pheromoneEvaporationRate = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnMaxIterationsChanged(float value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.maxIterations = Mathf.RoundToInt(value);
                if (iterationSlider != null)
                {
                    iterationSlider.maxValue = vppfaManager.parameters.maxIterations;
                }
                UpdateParameterTexts();
            }
        }
        
        public void OnObstacleAvoidanceDistanceChanged(float value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.obstacleAvoidanceDistance = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnUseDynamicViewRangeChanged(bool value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.useDynamicViewRange = value;
            }
        }
        
        public void OnVisualizePerceptionChanged(bool value)
        {
            if (vppfaManager != null)
            {
                vppfaManager.parameters.visualizePerception = value;
                vppfaManager.UpdateVisualization();
            }
        }

        /// <summary>
        /// 更新参数显示文本
        /// </summary>
        private void UpdateParameterTexts()
        {
            if (vppfaManager == null) return;
            
            VisualPerceptionPFAParameters parameters = vppfaManager.parameters;
            
            if (antCountText != null) antCountText.text = parameters.antCount.ToString();
            if (perceptionRangeText != null) perceptionRangeText.text = parameters.perceptionRange.ToString("F1");
            if (viewAngleText != null) viewAngleText.text = parameters.viewAngle.ToString("F0") + "°";
            if (attractionWeightText != null) attractionWeightText.text = parameters.attractionWeight.ToString("F1");
            if (repulsionWeightText != null) repulsionWeightText.text = parameters.repulsionWeight.ToString("F1");
            if (pheromoneWeightText != null) pheromoneWeightText.text = parameters.pheromoneWeight.ToString("F1");
            if (pheromoneEvaporationText != null) pheromoneEvaporationText.text = parameters.pheromoneEvaporationRate.ToString("F2");
            if (maxIterationsText != null) maxIterationsText.text = parameters.maxIterations.ToString();
            if (obstacleAvoidanceDistanceText != null) obstacleAvoidanceDistanceText.text = parameters.obstacleAvoidanceDistance.ToString("F1");
        }

        /// <summary>
        /// 更新迭代显示
        /// </summary>
        public void UpdateIterationDisplay(int count)
        {
            if (iterationSlider != null) iterationSlider.value = count;
            if (iterationText != null) iterationText.text = $"{count}/{vppfaManager.parameters.maxIterations}";
        }

        /// <summary>
        /// 更新状态文本
        /// </summary>
        private void UpdateStatusText(string message)
        {
            if (statusText != null)
            {
                statusText.text = $"状态: {message}";
            }
        }

        /// <summary>
        /// 算法完成回调
        /// </summary>
        private void OnAlgorithmComplete(List<Vector3> path)
        {
            isRunning = false;
            SetParametersInteractable(true);
            
            if (path != null && path.Count > 1)
            {
                float pathLength = 0;
                for (int i = 0; i < path.Count - 1; i++)
                {
                    pathLength += Vector3.Distance(path[i], path[i + 1]);
                }
                UpdateStatusText($"算法完成 - 找到最优路径");
                if (pathInfoText != null)
                    pathInfoText.text = $"路径信息: 长度 {pathLength:F2} 单位, 路径点 {path.Count} 个";
            }
            else
            {
                UpdateStatusText("算法完成 - 未找到有效路径");
                if (pathInfoText != null)
                    pathInfoText.text = "路径信息: 无有效路径";
            }
        }

        /// <summary>
        /// 路径找到时的回调
        /// </summary>
        private void OnPathFound(List<Vector3> path)
        {
            if (path != null && path.Count > 1)
            {
                float pathLength = 0;
                for (int i = 0; i < path.Count - 1; i++)
                {
                    pathLength += Vector3.Distance(path[i], path[i + 1]);
                }
                UpdateStatusText($"找到路径 - 长度: {pathLength:F2}");
                if (pathInfoText != null)
                    pathInfoText.text = $"路径信息: 长度 {pathLength:F2} 单位, 路径点 {path.Count} 个";
            }
        }

        /// <summary>
        /// 设置参数控件是否可交互
        /// </summary>
        private void SetParametersInteractable(bool interactable)
        {
            // 核心参数
            antCountSlider.interactable = interactable;
            perceptionRangeSlider.interactable = interactable;
            viewAngleSlider.interactable = interactable;
            attractionWeightSlider.interactable = interactable;
            repulsionWeightSlider.interactable = interactable;
            
            // 高级参数
            pheromoneWeightSlider.interactable = interactable;
            pheromoneEvaporationSlider.interactable = interactable;
            maxIterationsSlider.interactable = interactable;
            obstacleAvoidanceDistanceSlider.interactable = interactable;
            useDynamicViewRangeToggle.interactable = interactable;
            
            // 路径点设置
            setStartButton.interactable = interactable;
            setTargetButton.interactable = interactable;
            randomStartTargetButton.interactable = interactable;
            updateEnvironmentButton.interactable = interactable;
        }
    }
}
