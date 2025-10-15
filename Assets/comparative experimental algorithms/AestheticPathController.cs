using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AestheticPathfinding
{
    public class AestheticPathController : MonoBehaviour
    {
        [Header("路径管理器")]
        public AestheticPathManager pathManager;
        
        [Header("控制按钮")]
        public Button findPathButton;
        public Button resetButton;
        public Button updateEnvironmentButton;
        public Button refreshLandmarksButton;
        
        [Header("进度与状态显示")]
        public Slider progressSlider;
        public Text progressText;
        public Text statusText;
        public Text pathInfoText;
        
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
        
        [Header("算法参数调整")]
        public Slider nodeDistanceSlider;
        public Slider aestheticInfluenceSlider;
        public Slider visibilityWeightSlider;
        public Slider terrainContextWeightSlider;
        public Slider optimalCurvatureSlider;
        public Text nodeDistanceText;
        public Text aestheticInfluenceText;
        public Text visibilityWeightText;
        public Text terrainContextWeightText;
        public Text optimalCurvatureText;
        
        [Header("可视化设置")]
        public GameObject visualizationPanel;
        public Button toggleVisualizationButton;
        public Toggle visualizeCurvatureToggle;
        public Toggle visualizeVisibilityToggle;
        public Toggle visualizePathToggle;
        public Toggle visualizeNodesToggle;
        public Toggle debugDrawVisibilityRaysToggle;
        public Slider nodeGizmoSizeSlider;
        public Text nodeGizmoSizeText;
        
        private Coroutine pathCoroutine;
        private bool isProcessing = false;

        private void Start()
        {
            // 绑定按钮事件
            if (findPathButton != null)
                findPathButton.onClick.AddListener(StartFindPath);
                
            if (resetButton != null)
                resetButton.onClick.AddListener(ResetPathfinding);
                
            if (updateEnvironmentButton != null)
                updateEnvironmentButton.onClick.AddListener(UpdateEnvironment);
                
            if (refreshLandmarksButton != null)
                refreshLandmarksButton.onClick.AddListener(RefreshLandmarks);
                
            if (setStartButton != null)
                setStartButton.onClick.AddListener(SetStartPoint);
                
            if (setEndButton != null)
                setEndButton.onClick.AddListener(SetEndPoint);
                
            if (randomPointsButton != null)
                randomPointsButton.onClick.AddListener(SetRandomPoints);
                
            if (toggleVisualizationButton != null)
                toggleVisualizationButton.onClick.AddListener(ToggleVisualizationPanel);
                
            // 绑定可视化选项事件
            if (visualizeCurvatureToggle != null)
                visualizeCurvatureToggle.onValueChanged.AddListener(OnVisualizeCurvatureChanged);
                
            if (visualizeVisibilityToggle != null)
                visualizeVisibilityToggle.onValueChanged.AddListener(OnVisualizeVisibilityChanged);
                
            if (visualizePathToggle != null)
                visualizePathToggle.onValueChanged.AddListener(OnVisualizePathChanged);
                
            if (visualizeNodesToggle != null)
                visualizeNodesToggle.onValueChanged.AddListener(OnVisualizeNodesChanged);
                
            if (debugDrawVisibilityRaysToggle != null)
                debugDrawVisibilityRaysToggle.onValueChanged.AddListener(OnDebugDrawVisibilityRaysChanged);
                
            if (nodeGizmoSizeSlider != null)
            {
                nodeGizmoSizeSlider.onValueChanged.AddListener(OnNodeGizmoSizeChanged);
            }
            
            // 绑定参数调整事件
            if (nodeDistanceSlider != null)
                nodeDistanceSlider.onValueChanged.AddListener(OnNodeDistanceChanged);
                
            if (aestheticInfluenceSlider != null)
                aestheticInfluenceSlider.onValueChanged.AddListener(OnAestheticInfluenceChanged);
                
            if (visibilityWeightSlider != null)
                visibilityWeightSlider.onValueChanged.AddListener(OnVisibilityWeightChanged);
                
            if (terrainContextWeightSlider != null)
                terrainContextWeightSlider.onValueChanged.AddListener(OnTerrainContextWeightChanged);
                
            if (optimalCurvatureSlider != null)
                optimalCurvatureSlider.onValueChanged.AddListener(OnOptimalCurvatureChanged);
            
            // 初始化参数滑块
            InitializeParameterSliders();
            
            // 初始化坐标输入框
            InitializePositionInputs();
            
            // 初始化可视化面板
            if (visualizationPanel != null)
            {
                visualizationPanel.SetActive(false);
            }
            
            // 注册事件
            if (pathManager != null)
            {
                pathManager.OnProgressUpdated += UpdateProgressDisplay;
                pathManager.OnPathFound += OnPathFound;
                pathManager.OnStatusChanged += UpdateStatusText;
            }
            
            UpdateStatusText("就绪");
        }

        private void OnDestroy()
        {
            // 取消注册事件
            if (pathManager != null)
            {
                pathManager.OnProgressUpdated -= UpdateProgressDisplay;
                pathManager.OnPathFound -= OnPathFound;
                pathManager.OnStatusChanged -= UpdateStatusText;
            }
        }

        /// <summary>
        /// 初始化参数滑块
        /// </summary>
        private void InitializeParameterSliders()
        {
            if (pathManager == null) return;
            
            AestheticPathParameters parameters = pathManager.parameters;
            
            // 节点距离
            if (nodeDistanceSlider != null)
            {
                nodeDistanceSlider.minValue = 0.5f;
                nodeDistanceSlider.maxValue = 5f;
                nodeDistanceSlider.value = parameters.nodeDistance;
            }
            
            // 美学影响
            if (aestheticInfluenceSlider != null)
            {
                aestheticInfluenceSlider.minValue = 0f;
                aestheticInfluenceSlider.maxValue = 1f;
                aestheticInfluenceSlider.value = parameters.aestheticInfluence;
            }
            
            // 可见性权重
            if (visibilityWeightSlider != null)
            {
                visibilityWeightSlider.minValue = 0f;
                visibilityWeightSlider.maxValue = 1f;
                visibilityWeightSlider.value = parameters.visibilityWeight;
            }
            
            // 地形上下文权重
            if (terrainContextWeightSlider != null)
            {
                terrainContextWeightSlider.minValue = 0f;
                terrainContextWeightSlider.maxValue = 1f;
                terrainContextWeightSlider.value = parameters.terrainContextWeight;
            }
            
            // 最佳曲率
            if (optimalCurvatureSlider != null)
            {
                optimalCurvatureSlider.minValue = 0f;
                optimalCurvatureSlider.maxValue = 1f;
                optimalCurvatureSlider.value = parameters.optimalCurvature;
            }
            
            // 节点 gizmo 大小
            if (nodeGizmoSizeSlider != null)
            {
                nodeGizmoSizeSlider.minValue = 0.1f;
                nodeGizmoSizeSlider.maxValue = 1f;
                nodeGizmoSizeSlider.value = pathManager.nodeGizmoSize;
            }
            
            // 可视化选项
            if (visualizeCurvatureToggle != null)
                visualizeCurvatureToggle.isOn = pathManager.visualizeCurvature;
                
            if (visualizeVisibilityToggle != null)
                visualizeVisibilityToggle.isOn = pathManager.visualizeVisibility;
                
            if (visualizePathToggle != null)
                visualizePathToggle.isOn = pathManager.visualizePath;
                
            if (visualizeNodesToggle != null)
                visualizeNodesToggle.isOn = pathManager.visualizeNodes;
                
            if (debugDrawVisibilityRaysToggle != null)
                debugDrawVisibilityRaysToggle.isOn = parameters.debugDrawVisibilityRays;
            
            // 更新参数显示文本
            UpdateParameterTexts();
        }

        /// <summary>
        /// 初始化位置输入框
        /// </summary>
        private void InitializePositionInputs()
        {
            if (pathManager == null) return;
            
            Vector3 center = pathManager.environmentCenter;
            
            // 起始点默认值
            if (startXInput != null) startXInput.text = center.x.ToString("F1");
            if (startYInput != null) startYInput.text = center.y.ToString("F1");
            if (startZInput != null) startZInput.text = (center.z - pathManager.environmentSize.z / 4).ToString("F1");
            
            // 终点默认值
            if (endXInput != null) endXInput.text = center.x.ToString("F1");
            if (endYInput != null) endYInput.text = center.y.ToString("F1");
            if (endZInput != null) endZInput.text = (center.z + pathManager.environmentSize.z / 4).ToString("F1");
            
            // 进度滑块
            if (progressSlider != null)
            {
                progressSlider.value = 0;
                progressSlider.maxValue = 100;
            }
        }

        /// <summary>
        /// 开始寻找路径
        /// </summary>
        public void StartFindPath()
        {
            if (pathManager == null || isProcessing) return;
            
            isProcessing = true;
            pathCoroutine = StartCoroutine(pathManager.FindAestheticPath());
            
            // 禁用参数修改
            SetParametersInteractable(false);
        }

        /// <summary>
        /// 重置路径规划
        /// </summary>
        public void ResetPathfinding()
        {
            if (pathCoroutine != null)
            {
                StopCoroutine(pathCoroutine);
                pathCoroutine = null;
            }
            
            isProcessing = false;
            pathManager?.ResetPathfinding();
            
            UpdateProgressDisplay(0);
            if (pathInfoText != null)
                pathInfoText.text = "路径信息: 无";
            
            // 启用参数修改
            SetParametersInteractable(true);
        }

        /// <summary>
        /// 更新环境数据
        /// </summary>
        public void UpdateEnvironment()
        {
            ResetPathfinding();
            UpdateStatusText("环境已更新");
        }
        
        /// <summary>
        /// 刷新地标
        /// </summary>
        public void RefreshLandmarks()
        {
            pathManager?.RefreshLandmarkMarkers();
        }

        /// <summary>
        /// 设置起始点
        /// </summary>
        public void SetStartPoint()
        {
            if (pathManager == null || startXInput == null || startYInput == null || startZInput == null) return;
            
            if (float.TryParse(startXInput.text, out float x) &&
                float.TryParse(startYInput.text, out float y) &&
                float.TryParse(startZInput.text, out float z))
            {
                pathManager.SetStartPoint(new Vector3(x, y, z));
            }
            else
            {
                UpdateStatusText("无效的起始点坐标");
            }
        }

        /// <summary>
        /// 设置终点
        /// </summary>
        public void SetEndPoint()
        {
            if (pathManager == null || endXInput == null || endYInput == null || endZInput == null) return;
            
            if (float.TryParse(endXInput.text, out float x) &&
                float.TryParse(endYInput.text, out float y) &&
                float.TryParse(endZInput.text, out float z))
            {
                pathManager.SetEndPoint(new Vector3(x, y, z));
            }
            else
            {
                UpdateStatusText("无效的终点坐标");
            }
        }

        /// <summary>
        /// 设置随机路径点
        /// </summary>
        public void SetRandomPoints()
        {
            if (pathManager == null) return;
            
            Vector3 center = pathManager.environmentCenter;
            Vector3 halfSize = pathManager.environmentSize / 2 * 0.7f; // 70%的环境范围
            
            // 随机起始点
            Vector3 randomStart = new Vector3(
                center.x + Random.Range(-halfSize.x, halfSize.x),
                center.y,
                center.z + Random.Range(-halfSize.z, 0)
            );
            
            // 随机终点
            Vector3 randomEnd = new Vector3(
                center.x + Random.Range(-halfSize.x, halfSize.x),
                center.y,
                center.z + Random.Range(0, halfSize.z)
            );
            
            // 设置点并更新输入框
            pathManager.SetStartPoint(randomStart);
            pathManager.SetEndPoint(randomEnd);
            
            startXInput.text = randomStart.x.ToString("F1");
            startYInput.text = randomStart.y.ToString("F1");
            startZInput.text = randomStart.z.ToString("F1");
            
            endXInput.text = randomEnd.x.ToString("F1");
            endYInput.text = randomEnd.y.ToString("F1");
            endZInput.text = randomEnd.z.ToString("F1");
        }

        /// <summary>
        /// 切换可视化面板
        /// </summary>
        public void ToggleVisualizationPanel()
        {
            if (visualizationPanel != null)
            {
                visualizationPanel.SetActive(!visualizationPanel.activeSelf);
            }
        }

        /// <summary>
        /// 参数变化回调函数
        /// </summary>
        public void OnNodeDistanceChanged(float value)
        {
            if (pathManager != null)
            {
                pathManager.parameters.nodeDistance = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnAestheticInfluenceChanged(float value)
        {
            if (pathManager != null)
            {
                pathManager.parameters.aestheticInfluence = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnVisibilityWeightChanged(float value)
        {
            if (pathManager != null)
            {
                pathManager.parameters.visibilityWeight = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnTerrainContextWeightChanged(float value)
        {
            if (pathManager != null)
            {
                pathManager.parameters.terrainContextWeight = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnOptimalCurvatureChanged(float value)
        {
            if (pathManager != null)
            {
                pathManager.parameters.optimalCurvature = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnNodeGizmoSizeChanged(float value)
        {
            if (pathManager != null)
            {
                pathManager.nodeGizmoSize = value;
                if (nodeGizmoSizeText != null)
                {
                    nodeGizmoSizeText.text = value.ToString("F2");
                }
            }
        }
        
        public void OnDebugDrawVisibilityRaysChanged(bool value)
        {
            if (pathManager != null)
            {
                pathManager.parameters.debugDrawVisibilityRays = value;
            }
        }
        
        /// <summary>
        /// 可视化选项变化
        /// </summary>
        public void OnVisualizeCurvatureChanged(bool value)
        {
            if (pathManager != null)
            {
                pathManager.visualizeCurvature = value;
                if (value && visualizeVisibilityToggle != null)
                {
                    visualizeVisibilityToggle.isOn = false;
                }
            }
        }
        
        public void OnVisualizeVisibilityChanged(bool value)
        {
            if (pathManager != null)
            {
                pathManager.visualizeVisibility = value;
                if (value && visualizeCurvatureToggle != null)
                {
                    visualizeCurvatureToggle.isOn = false;
                }
            }
        }
        
        public void OnVisualizePathChanged(bool value)
        {
            if (pathManager != null)
            {
                pathManager.visualizePath = value;
            }
        }
        
        public void OnVisualizeNodesChanged(bool value)
        {
            if (pathManager != null)
            {
                pathManager.visualizeNodes = value;
            }
        }

        /// <summary>
        /// 更新参数显示文本
        /// </summary>
        private void UpdateParameterTexts()
        {
            if (pathManager == null) return;
            
            AestheticPathParameters parameters = pathManager.parameters;
            
            if (nodeDistanceText != null) nodeDistanceText.text = parameters.nodeDistance.ToString("F1");
            if (aestheticInfluenceText != null) 
                aestheticInfluenceText.text = parameters.aestheticInfluence.ToString("F2");
            if (visibilityWeightText != null) 
                visibilityWeightText.text = parameters.visibilityWeight.ToString("F2");
            if (terrainContextWeightText != null) 
                terrainContextWeightText.text = parameters.terrainContextWeight.ToString("F2");
            if (optimalCurvatureText != null) 
                optimalCurvatureText.text = parameters.optimalCurvature.ToString("F2");
            if (nodeGizmoSizeText != null) 
                nodeGizmoSizeText.text = pathManager.nodeGizmoSize.ToString("F2");
        }

        /// <summary>
        /// 更新进度显示
        /// </summary>
        public void UpdateProgressDisplay(int progress)
        {
            if (progressSlider != null) progressSlider.value = progress;
            if (progressText != null) progressText.text = $"{progress}%";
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
        /// 路径找到时的回调
        /// </summary>
        private void OnPathFound(List<Vector3> path)
        {
            isProcessing = false;
            SetParametersInteractable(true);
            
            if (path != null && path.Count > 1)
            {
                float pathLength = 0;
                for (int i = 0; i < path.Count - 1; i++)
                {
                    pathLength += Vector3.Distance(path[i], path[i + 1]);
                }
                
                if (pathInfoText != null)
                    pathInfoText.text = $"路径信息: 长度 {pathLength:F2} 单位, 路径点 {path.Count} 个";
            }
            else
            {
                if (pathInfoText != null)
                    pathInfoText.text = "路径信息: 无有效路径";
            }
        }

        /// <summary>
        /// 设置参数控件是否可交互
        /// </summary>
        private void SetParametersInteractable(bool interactable)
        {
            nodeDistanceSlider.interactable = interactable;
            aestheticInfluenceSlider.interactable = interactable;
            visibilityWeightSlider.interactable = interactable;
            terrainContextWeightSlider.interactable = interactable;
            optimalCurvatureSlider.interactable = interactable;
            setStartButton.interactable = interactable;
            setEndButton.interactable = interactable;
            randomPointsButton.interactable = interactable;
            updateEnvironmentButton.interactable = interactable;
            refreshLandmarksButton.interactable = interactable;
        }
    }
}
