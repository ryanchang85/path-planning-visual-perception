using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BASPathfinding
{
    public class BASController : MonoBehaviour
    {
        public BASManager basManager;
        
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
        public Slider beetleCountSlider;
        public Slider stepSizeSlider;
        public Slider antennaLengthSlider;
        public Slider collisionPenaltySlider;
        public Text beetleCountValueText;
        public Text stepSizeValueText;
        public Text antennaLengthValueText;
        public Text collisionPenaltyValueText;
        
        private Coroutine basCoroutine;
        private bool isRunning = false;
        
        private void Start()
        {
            // 绑定按钮事件
            if (startButton != null)
                startButton.onClick.AddListener(StartBAS);
                
            if (stopButton != null)
                stopButton.onClick.AddListener(StopBAS);
                
            if (resetButton != null)
                resetButton.onClick.AddListener(ResetBAS);
                
            if (setStartButton != null)
                setStartButton.onClick.AddListener(SetStartPoint);
                
            if (setTargetButton != null)
                setTargetButton.onClick.AddListener(SetTargetPoint);
                
            // 绑定参数滑块事件
            if (beetleCountSlider != null && basManager != null)
            {
                beetleCountSlider.minValue = 1;
                beetleCountSlider.maxValue = 50;
                beetleCountSlider.wholeNumbers = true;
                beetleCountSlider.value = basManager.parameters.beetleCount;
                beetleCountSlider.onValueChanged.AddListener(OnBeetleCountChanged);
            }
            
            if (stepSizeSlider != null && basManager != null)
            {
                stepSizeSlider.minValue = 0.5f;
                stepSizeSlider.maxValue = 10f;
                stepSizeSlider.value = basManager.parameters.initialStepSize;
                stepSizeSlider.onValueChanged.AddListener(OnStepSizeChanged);
            }
            
            if (antennaLengthSlider != null && basManager != null)
            {
                antennaLengthSlider.minValue = 0.1f;
                antennaLengthSlider.maxValue = 5f;
                antennaLengthSlider.value = basManager.parameters.antennaLength;
                antennaLengthSlider.onValueChanged.AddListener(OnAntennaLengthChanged);
            }
            
            if (collisionPenaltySlider != null && basManager != null)
            {
                collisionPenaltySlider.minValue = 1f;
                collisionPenaltySlider.maxValue = 50f;
                collisionPenaltySlider.value = basManager.parameters.collisionPenalty;
                collisionPenaltySlider.onValueChanged.AddListener(OnCollisionPenaltyChanged);
            }
            
            // 更新参数显示
            UpdateParameterTexts();
            
            // 初始化输入字段
            if (basManager != null)
            {
                Vector3 center = basManager.transform.position;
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
            if (iterationSlider != null && basManager != null)
            {
                iterationSlider.maxValue = basManager.parameters.maxIterations;
                iterationSlider.value = 0;
            }
        }
        
        // 开始执行BAS算法
        public void StartBAS()
        {
            if (basManager == null || isRunning)
                return;
                
            isRunning = true;
            basCoroutine = StartCoroutine(basManager.RunBAS(OnBASComplete));
        }
        
        // 停止BAS算法
        public void StopBAS()
        {
            if (basCoroutine != null)
            {
                StopCoroutine(basCoroutine);
                basCoroutine = null;
            }
            
            isRunning = false;
            if (basManager != null)
                basManager.StopBAS();
        }
        
        // 重置BAS算法
        public void ResetBAS()
        {
            StopBAS();
            
            if (basManager != null)
            {
                basManager.ResetBAS();
                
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
            if (basManager == null || startXInput == null || startYInput == null || startZInput == null)
                return;
                
            if (float.TryParse(startXInput.text, out float x) &&
                float.TryParse(startYInput.text, out float y) &&
                float.TryParse(startZInput.text, out float z))
            {
                basManager.SetStartPoint(new Vector3(x, y, z));
            }
        }
        
        // 设置目标点
        public void SetTargetPoint()
        {
            if (basManager == null || targetXInput == null || targetYInput == null || targetZInput == null)
                return;
                
            if (float.TryParse(targetXInput.text, out float x) &&
                float.TryParse(targetYInput.text, out float y) &&
                float.TryParse(targetZInput.text, out float z))
            {
                basManager.SetTargetPoint(new Vector3(x, y, z));
            }
        }
        
        // 参数变化回调
        public void OnBeetleCountChanged(float value)
        {
            if (basManager != null)
            {
                basManager.parameters.beetleCount = Mathf.RoundToInt(value);
                UpdateParameterTexts();
            }
        }
        
        public void OnStepSizeChanged(float value)
        {
            if (basManager != null)
            {
                basManager.parameters.initialStepSize = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnAntennaLengthChanged(float value)
        {
            if (basManager != null)
            {
                basManager.parameters.antennaLength = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnCollisionPenaltyChanged(float value)
        {
            if (basManager != null)
            {
                basManager.parameters.collisionPenalty = value;
                UpdateParameterTexts();
            }
        }
        
        // 更新参数显示文本
        private void UpdateParameterTexts()
        {
            if (basManager == null) return;
            
            if (beetleCountValueText != null)
                beetleCountValueText.text = basManager.parameters.beetleCount.ToString();
                
            if (stepSizeValueText != null)
                stepSizeValueText.text = basManager.parameters.initialStepSize.ToString("F1");
                
            if (antennaLengthValueText != null)
                antennaLengthValueText.text = basManager.parameters.antennaLength.ToString("F1");
                
            if (collisionPenaltyValueText != null)
                collisionPenaltyValueText.text = basManager.parameters.collisionPenalty.ToString("F1");
        }
        
        // BAS算法完成时的回调
        private void OnBASComplete(List<Vector3> path)
        {
            isRunning = false;
            if (path != null && path.Count > 0)
            {
                float pathLength = 0;
                for (int i = 0; i < path.Count - 1; i++)
                {
                    pathLength += Vector3.Distance(path[i], path[i + 1]);
                }
                Debug.Log($"BAS算法完成，最佳路径长度: {pathLength:F2}");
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
