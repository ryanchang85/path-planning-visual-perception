using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GWOPathfinding
{
    public class GWOController : MonoBehaviour
    {
        public GWOManager gwoManager;
        
        [Header("UI元素")]
        public Button startButton;
        public Button stopButton;
        public Button resetButton;
        public Slider iterationSlider;
        public Text iterationText;
        public InputField startXInput;
        public InputField startYInput;
        public InputField startZInput;
        public InputField targetXInput;
        public InputField targetYInput;
        public InputField targetZInput;
        public Button setStartButton;
        public Button setTargetButton;
        
        [Header("算法参数调整")]
        public Slider populationSlider;
        public Slider mutationRateSlider;
        public Slider explorationSlider;
        public Slider collisionPenaltySlider;
        public Text populationValueText;
        public Text mutationRateValueText;
        public Text explorationValueText;
        public Text collisionPenaltyValueText;
        
        private Coroutine gwoCoroutine;
        private bool isRunning = false;
        
        private void Start()
        {
            // 绑定按钮事件
            if (startButton != null)
                startButton.onClick.AddListener(StartGWO);
                
            if (stopButton != null)
                stopButton.onClick.AddListener(StopGWO);
                
            if (resetButton != null)
                resetButton.onClick.AddListener(ResetGWO);
                
            if (setStartButton != null)
                setStartButton.onClick.AddListener(SetStartPoint);
                
            if (setTargetButton != null)
                setTargetButton.onClick.AddListener(SetTargetPoint);
                
            // 绑定参数滑块事件
            if (populationSlider != null && gwoManager != null)
            {
                populationSlider.minValue = 5;
                populationSlider.maxValue = 100;
                populationSlider.wholeNumbers = true;
                populationSlider.value = gwoManager.parameters.populationSize;
                populationSlider.onValueChanged.AddListener(OnPopulationChanged);
            }
            
            if (mutationRateSlider != null && gwoManager != null)
            {
                mutationRateSlider.minValue = 0f;
                mutationRateSlider.maxValue = 1f;
                mutationRateSlider.value = gwoManager.parameters.mutationRate;
                mutationRateSlider.onValueChanged.AddListener(OnMutationRateChanged);
            }
            
            if (explorationSlider != null && gwoManager != null)
            {
                explorationSlider.minValue = 0f;
                explorationSlider.maxValue = 1f;
                explorationSlider.value = gwoManager.parameters.explorationRate;
                explorationSlider.onValueChanged.AddListener(OnExplorationChanged);
            }
            
            if (collisionPenaltySlider != null && gwoManager != null)
            {
                collisionPenaltySlider.minValue = 1f;
                collisionPenaltySlider.maxValue = 50f;
                collisionPenaltySlider.value = gwoManager.parameters.collisionPenalty;
                collisionPenaltySlider.onValueChanged.AddListener(OnCollisionPenaltyChanged);
            }
            
            // 更新参数显示
            UpdateParameterTexts();
            
            // 初始化输入字段
            if (gwoManager != null)
            {
                Vector3 center = gwoManager.transform.position;
                if (startXInput != null) startXInput.text = center.x.ToString("F1");
                if (startYInput != null) startYInput.text = center.y.ToString("F1");
                if (startZInput != null) startZInput.text = (center.z - 10).ToString("F1");
                
                if (targetXInput != null) targetXInput.text = center.x.ToString("F1");
                if (targetYInput != null) targetYInput.text = center.y.ToString("F1");
                if (targetZInput != null) targetZInput.text = (center.z + 10).ToString("F1");
                
                // 设置起始点和目标点
                SetStartPoint();
                SetTargetPoint();
            }
            
            // 设置迭代滑块
            if (iterationSlider != null && gwoManager != null)
            {
                iterationSlider.maxValue = gwoManager.parameters.maxIterations;
                iterationSlider.value = 0;
            }
        }
        
        // 开始执行GWO算法
        public void StartGWO()
        {
            if (gwoManager == null || isRunning)
                return;
                
            isRunning = true;
            gwoCoroutine = StartCoroutine(gwoManager.RunGWO(OnGWOComplete));
        }
        
        // 停止GWO算法
        public void StopGWO()
        {
            if (gwoCoroutine != null)
            {
                StopCoroutine(gwoCoroutine);
                gwoCoroutine = null;
            }
            
            isRunning = false;
            if (gwoManager != null)
                gwoManager.StopGWO();
        }
        
        // 重置GWO算法
        public void ResetGWO()
        {
            StopGWO();
            
            if (gwoManager != null)
            {
                gwoManager.ResetGWO();
                
                // 重新设置起始点和目标点
                SetStartPoint();
                SetTargetPoint();
            }
            
            if (iterationSlider != null)
                iterationSlider.value = 0;
                
            if (iterationText != null)
                iterationText.text = "0";
        }
        
        // 设置起始点
        public void SetStartPoint()
        {
            if (gwoManager == null || startXInput == null || startYInput == null || startZInput == null)
                return;
                
            if (float.TryParse(startXInput.text, out float x) &&
                float.TryParse(startYInput.text, out float y) &&
                float.TryParse(startZInput.text, out float z))
            {
                gwoManager.SetStartPoint(new Vector3(x, y, z));
            }
        }
        
        // 设置目标点
        public void SetTargetPoint()
        {
            if (gwoManager == null || targetXInput == null || targetYInput == null || targetZInput == null)
                return;
                
            if (float.TryParse(targetXInput.text, out float x) &&
                float.TryParse(targetYInput.text, out float y) &&
                float.TryParse(targetZInput.text, out float z))
            {
                gwoManager.SetTargetPoint(new Vector3(x, y, z));
            }
        }
        
        // 参数变化回调
        public void OnPopulationChanged(float value)
        {
            if (gwoManager != null)
            {
                gwoManager.parameters.populationSize = Mathf.RoundToInt(value);
                UpdateParameterTexts();
            }
        }
        
        public void OnMutationRateChanged(float value)
        {
            if (gwoManager != null)
            {
                gwoManager.parameters.mutationRate = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnExplorationChanged(float value)
        {
            if (gwoManager != null)
            {
                gwoManager.parameters.explorationRate = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnCollisionPenaltyChanged(float value)
        {
            if (gwoManager != null)
            {
                gwoManager.parameters.collisionPenalty = value;
                UpdateParameterTexts();
            }
        }
        
        // 更新参数显示文本
        private void UpdateParameterTexts()
        {
            if (gwoManager == null) return;
            
            if (populationValueText != null)
                populationValueText.text = gwoManager.parameters.populationSize.ToString();
                
            if (mutationRateValueText != null)
                mutationRateValueText.text = gwoManager.parameters.mutationRate.ToString("F2");
                
            if (explorationValueText != null)
                explorationValueText.text = gwoManager.parameters.explorationRate.ToString("F2");
                
            if (collisionPenaltyValueText != null)
                collisionPenaltyValueText.text = gwoManager.parameters.collisionPenalty.ToString("F1");
        }
        
        // GWO算法完成时的回调
        private void OnGWOComplete(List<Vector3> path)
        {
            isRunning = false;
            if (path != null && path.Count > 0)
            {
                float pathLength = 0;
                for (int i = 0; i < path.Count - 1; i++)
                {
                    pathLength += Vector3.Distance(path[i], path[i + 1]);
                }
                Debug.Log($"GWO算法完成，最佳路径长度: {pathLength:F2}");
            }
        }
        
        // 更新迭代计数器显示
        public void UpdateIterationCount(int count)
        {
            if (iterationSlider != null)
                iterationSlider.value = count;
                
            if (iterationText != null)
                iterationText.text = count.ToString();
        }
    }
}
    