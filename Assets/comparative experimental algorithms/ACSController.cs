using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ACSPathfinding
{
    public class ACSController : MonoBehaviour
    {
        [Header("算法管理器")]
        public ACSManager acsManager;
        
        [Header("控制按钮")]
        public Button startButton;
        public Button stopButton;
        public Button resetButton;
        public Button updateGridButton;
        
        [Header("迭代显示")]
        public Slider iterationSlider;
        public Text iterationText;
        public Text statusText;
        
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
        public Slider alphaSlider;
        public Slider betaSlider;
        public Slider rhoSlider;
        public Slider q0Slider;
        public Text antCountText;
        public Text alphaText;
        public Text betaText;
        public Text rhoText;
        public Text q0Text;
        
        [Header("高级参数调整")]
        public GameObject advancedSettingsPanel;
        public Button toggleAdvancedButton;
        public Slider maxIterationsSlider;
        public Slider heightWeightSlider;
        public Slider smoothnessWeightSlider;
        public Toggle lineOfSightToggle;
        public Toggle globalBestUpdateToggle;
        public Text maxIterationsText;
        public Text heightWeightText;
        public Text smoothnessWeightText;
        
        private Coroutine acsCoroutine;
        private bool isRunning = false;

        private void Start()
        {
            // 绑定按钮事件
            if (startButton != null)
                startButton.onClick.AddListener(StartACS);
                
            if (stopButton != null)
                stopButton.onClick.AddListener(StopACS);
                
            if (resetButton != null)
                resetButton.onClick.AddListener(ResetACS);
                
            if (updateGridButton != null)
                updateGridButton.onClick.AddListener(UpdateGrid);
                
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
            
            // 注册迭代更新事件
            if (acsManager != null)
            {
                acsManager.OnIterationUpdated += UpdateIterationDisplay;
                acsManager.OnPathFound += OnPathFound;
            }
            
            UpdateStatusText("就绪");
        }

        private void OnDestroy()
        {
            // 取消注册事件
            if (acsManager != null)
            {
                acsManager.OnIterationUpdated -= UpdateIterationDisplay;
                acsManager.OnPathFound -= OnPathFound;
            }
        }

        /// <summary>
        /// 初始化参数滑块
        /// </summary>
        private void InitializeParameterSliders()
        {
            if (acsManager == null) return;
            
            // 蚂蚁数量
            if (antCountSlider != null)
            {
                antCountSlider.minValue = 5;
                antCountSlider.maxValue = 100;
                antCountSlider.wholeNumbers = true;
                antCountSlider.value = acsManager.parameters.antCount;
                antCountSlider.onValueChanged.AddListener(OnAntCountChanged);
            }
            
            // 信息素因子α
            if (alphaSlider != null)
            {
                alphaSlider.minValue = 0.1f;
                alphaSlider.maxValue = 5f;
                alphaSlider.value = acsManager.parameters.alpha;
                alphaSlider.onValueChanged.AddListener(OnAlphaChanged);
            }
            
            // 启发式因子β
            if (betaSlider != null)
            {
                betaSlider.minValue = 0.1f;
                betaSlider.maxValue = 10f;
                betaSlider.value = acsManager.parameters.beta;
                betaSlider.onValueChanged.AddListener(OnBetaChanged);
            }
            
            // 蒸发率ρ
            if (rhoSlider != null)
            {
                rhoSlider.minValue = 0.01f;
                rhoSlider.maxValue = 0.5f;
                rhoSlider.value = acsManager.parameters.rho;
                rhoSlider.onValueChanged.AddListener(OnRhoChanged);
            }
            
            // 伪随机参数q0
            if (q0Slider != null)
            {
                q0Slider.minValue = 0f;
                q0Slider.maxValue = 1f;
                q0Slider.value = acsManager.parameters.q0;
                q0Slider.onValueChanged.AddListener(OnQ0Changed);
            }
            
            // 最大迭代次数
            if (maxIterationsSlider != null)
            {
                maxIterationsSlider.minValue = 50;
                maxIterationsSlider.maxValue = 1000;
                maxIterationsSlider.wholeNumbers = true;
                maxIterationsSlider.value = acsManager.parameters.maxIterations;
                maxIterationsSlider.onValueChanged.AddListener(OnMaxIterationsChanged);
            }
            
            // 高度权重
            if (heightWeightSlider != null)
            {
                heightWeightSlider.minValue = 0f;
                heightWeightSlider.maxValue = 2f;
                heightWeightSlider.value = acsManager.parameters.heightWeight;
                heightWeightSlider.onValueChanged.AddListener(OnHeightWeightChanged);
            }
            
            // 平滑度权重
            if (smoothnessWeightSlider != null)
            {
                smoothnessWeightSlider.minValue = 0f;
                smoothnessWeightSlider.maxValue = 1f;
                smoothnessWeightSlider.value = acsManager.parameters.smoothnessWeight;
                smoothnessWeightSlider.onValueChanged.AddListener(OnSmoothnessWeightChanged);
            }
            
            // 视线检查
            if (lineOfSightToggle != null)
            {
                lineOfSightToggle.isOn = acsManager.parameters.checkLineOfSight;
                lineOfSightToggle.onValueChanged.AddListener(OnLineOfSightChanged);
            }
            
            // 全局最优更新
            if (globalBestUpdateToggle != null)
            {
                globalBestUpdateToggle.isOn = acsManager.parameters.useGlobalBestUpdate;
                globalBestUpdateToggle.onValueChanged.AddListener(OnGlobalBestUpdateChanged);
            }
            
            // 更新参数显示文本
            UpdateParameterTexts();
        }

        /// <summary>
        /// 初始化位置输入框
        /// </summary>
        private void InitializePositionInputs()
        {
            if (acsManager == null) return;
            
            Vector3 center = acsManager.transform.position;
            
            // 起始点默认值
            if (startXInput != null) startXInput.text = center.x.ToString("F1");
            if (startYInput != null) startYInput.text = center.y.ToString("F1");
            if (startZInput != null) startZInput.text = (center.z - 10).ToString("F1");
            
            // 目标点默认值
            if (targetXInput != null) targetXInput.text = center.x.ToString("F1");
            if (targetYInput != null) targetYInput.text = center.y.ToString("F1");
            if (targetZInput != null) targetZInput.text = (center.z + 10).ToString("F1");
            
            // 迭代滑块
            if (iterationSlider != null)
            {
                iterationSlider.maxValue = acsManager.parameters.maxIterations;
                iterationSlider.value = 0;
            }
        }

        /// <summary>
        /// 启动ACS算法
        /// </summary>
        public void StartACS()
        {
            if (acsManager == null || isRunning) return;
            
            isRunning = true;
            acsCoroutine = StartCoroutine(acsManager.RunACS(OnACSComplete));
            UpdateStatusText("运行中...");
            
            // 禁用参数修改
            SetParametersInteractable(false);
        }

        /// <summary>
        /// 停止ACS算法
        /// </summary>
        public void StopACS()
        {
            if (acsCoroutine != null)
            {
                StopCoroutine(acsCoroutine);
                acsCoroutine = null;
            }
            
            isRunning = false;
            acsManager?.StopACS();
            UpdateStatusText("已停止");
            
            // 启用参数修改
            SetParametersInteractable(true);
        }

        /// <summary>
        /// 重置ACS算法
        /// </summary>
        public void ResetACS()
        {
            StopACS();
            
            if (acsManager != null)
            {
                acsManager.ResetACS();
            }
            
            UpdateIterationDisplay(0);
            UpdateStatusText("已重置");
        }

        /// <summary>
        /// 更新网格
        /// </summary>
        public void UpdateGrid()
        {
            if (acsManager != null)
            {
                acsManager.InitializeGrid();
                UpdateStatusText("网格已更新");
            }
        }

        /// <summary>
        /// 设置起始点
        /// </summary>
        public void SetStartPoint()
        {
            if (acsManager == null || startXInput == null || startYInput == null || startZInput == null) return;
            
            if (float.TryParse(startXInput.text, out float x) &&
                float.TryParse(startYInput.text, out float y) &&
                float.TryParse(startZInput.text, out float z))
            {
                acsManager.SetStartPoint(new Vector3(x, y, z));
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
            if (acsManager == null || targetXInput == null || targetYInput == null || targetZInput == null) return;
            
            if (float.TryParse(targetXInput.text, out float x) &&
                float.TryParse(targetYInput.text, out float y) &&
                float.TryParse(targetZInput.text, out float z))
            {
                acsManager.SetTargetPoint(new Vector3(x, y, z));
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
            if (acsManager == null) return;
            
            Vector3 center = acsManager.transform.position;
            Vector3 halfGrid = acsManager.gridSize / 2 * 0.8f; // 80%的网格范围
            
            // 随机起始点
            Vector3 randomStart = new Vector3(
                center.x + Random.Range(-halfGrid.x, halfGrid.x),
                center.y + Random.Range(-halfGrid.y / 2, halfGrid.y / 2),
                center.z + Random.Range(-halfGrid.z, 0)
            );
            
            // 随机目标点
            Vector3 randomTarget = new Vector3(
                center.x + Random.Range(-halfGrid.x, halfGrid.x),
                center.y + Random.Range(-halfGrid.y / 2, halfGrid.y / 2),
                center.z + Random.Range(0, halfGrid.z)
            );
            
            // 设置点并更新输入框
            acsManager.SetStartPoint(randomStart);
            acsManager.SetTargetPoint(randomTarget);
            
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
            if (acsManager != null)
            {
                acsManager.parameters.antCount = Mathf.RoundToInt(value);
                UpdateParameterTexts();
            }
        }
        
        public void OnAlphaChanged(float value)
        {
            if (acsManager != null)
            {
                acsManager.parameters.alpha = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnBetaChanged(float value)
        {
            if (acsManager != null)
            {
                acsManager.parameters.beta = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnRhoChanged(float value)
        {
            if (acsManager != null)
            {
                acsManager.parameters.rho = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnQ0Changed(float value)
        {
            if (acsManager != null)
            {
                acsManager.parameters.q0 = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnMaxIterationsChanged(float value)
        {
            if (acsManager != null)
            {
                acsManager.parameters.maxIterations = Mathf.RoundToInt(value);
                if (iterationSlider != null)
                {
                    iterationSlider.maxValue = acsManager.parameters.maxIterations;
                }
                UpdateParameterTexts();
            }
        }
        
        public void OnHeightWeightChanged(float value)
        {
            if (acsManager != null)
            {
                acsManager.parameters.heightWeight = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnSmoothnessWeightChanged(float value)
        {
            if (acsManager != null)
            {
                acsManager.parameters.smoothnessWeight = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnLineOfSightChanged(bool value)
        {
            if (acsManager != null)
            {
                acsManager.parameters.checkLineOfSight = value;
            }
        }
        
        public void OnGlobalBestUpdateChanged(bool value)
        {
            if (acsManager != null)
            {
                acsManager.parameters.useGlobalBestUpdate = value;
            }
        }

        /// <summary>
        /// 更新参数显示文本
        /// </summary>
        private void UpdateParameterTexts()
        {
            if (acsManager == null) return;
            
            if (antCountText != null) antCountText.text = acsManager.parameters.antCount.ToString();
            if (alphaText != null) alphaText.text = acsManager.parameters.alpha.ToString("F1");
            if (betaText != null) betaText.text = acsManager.parameters.beta.ToString("F1");
            if (rhoText != null) rhoText.text = acsManager.parameters.rho.ToString("F2");
            if (q0Text != null) q0Text.text = acsManager.parameters.q0.ToString("F2");
            if (maxIterationsText != null) maxIterationsText.text = acsManager.parameters.maxIterations.ToString();
            if (heightWeightText != null) heightWeightText.text = acsManager.parameters.heightWeight.ToString("F2");
            if (smoothnessWeightText != null) smoothnessWeightText.text = acsManager.parameters.smoothnessWeight.ToString("F2");
        }

        /// <summary>
        /// 更新迭代显示
        /// </summary>
        public void UpdateIterationDisplay(int count)
        {
            if (iterationSlider != null) iterationSlider.value = count;
            if (iterationText != null) iterationText.text = $"{count}/{acsManager.parameters.maxIterations}";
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
        /// ACS算法完成回调
        /// </summary>
        private void OnACSComplete(List<Vector3> path)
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
                UpdateStatusText($"算法完成 - 最优路径长度: {pathLength:F2}");
            }
            else
            {
                UpdateStatusText("算法完成 - 未找到有效路径");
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
            }
        }

        /// <summary>
        /// 设置参数控件是否可交互
        /// </summary>
        private void SetParametersInteractable(bool interactable)
        {
            antCountSlider.interactable = interactable;
            alphaSlider.interactable = interactable;
            betaSlider.interactable = interactable;
            rhoSlider.interactable = interactable;
            q0Slider.interactable = interactable;
            maxIterationsSlider.interactable = interactable;
            heightWeightSlider.interactable = interactable;
            smoothnessWeightSlider.interactable = interactable;
            lineOfSightToggle.interactable = interactable;
            globalBestUpdateToggle.interactable = interactable;
            setStartButton.interactable = interactable;
            setTargetButton.interactable = interactable;
            randomStartTargetButton.interactable = interactable;
            updateGridButton.interactable = interactable;
        }
    }
}
