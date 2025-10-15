using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GeneticPathfinding
{
    public class GAPathController : MonoBehaviour
    {
        public GAPathManager gaManager;
        
        [Header("UI元素")]
        public Button startButton;
        public Button stopButton;
        public Button resetButton;
        public Slider generationSlider;
        public Text generationText;
        public InputField startXInput;
        public InputField startYInput;
        public InputField startZInput;
        public InputField targetXInput;
        public InputField targetYInput;
        public InputField targetZInput;
        public Button setStartButton;
        public Button setTargetButton;
        
        // 遗传算法参数调整UI
        [Header("遗传算法参数调整")]
        public Slider populationSlider;
        public Slider mutationSlider;
        public Slider crossoverSlider;
        public Slider elitismSlider;
        public Text populationValueText;
        public Text mutationValueText;
        public Text crossoverValueText;
        public Text elitismValueText;
        
        private Coroutine gaCoroutine;
        private bool isRunning = false;
        
        private void Start()
        {
            // 绑定按钮事件
            if (startButton != null)
                startButton.onClick.AddListener(StartGA);
                
            if (stopButton != null)
                stopButton.onClick.AddListener(StopGA);
                
            if (resetButton != null)
                resetButton.onClick.AddListener(ResetGA);
                
            if (setStartButton != null)
                setStartButton.onClick.AddListener(SetStartPoint);
                
            if (setTargetButton != null)
                setTargetButton.onClick.AddListener(SetTargetPoint);
                
            // 绑定遗传算法参数滑块事件
            if (populationSlider != null && gaManager != null)
            {
                populationSlider.minValue = 10;
                populationSlider.maxValue = 200;
                populationSlider.wholeNumbers = true;
                populationSlider.value = gaManager.parameters.PopulationSize;
                populationSlider.onValueChanged.AddListener(OnPopulationChanged);
            }
            
            if (mutationSlider != null && gaManager != null)
            {
                mutationSlider.minValue = 0.001f;
                mutationSlider.maxValue = 0.2f;
                mutationSlider.value = gaManager.parameters.MutationRate;
                mutationSlider.onValueChanged.AddListener(OnMutationChanged);
            }
            
            if (crossoverSlider != null && gaManager != null)
            {
                crossoverSlider.minValue = 0.5f;
                crossoverSlider.maxValue = 0.95f;
                crossoverSlider.value = gaManager.parameters.CrossoverRate;
                crossoverSlider.onValueChanged.AddListener(OnCrossoverChanged);
            }
            
            if (elitismSlider != null && gaManager != null)
            {
                elitismSlider.minValue = 0;
                elitismSlider.maxValue = 0.3f;
                elitismSlider.value = gaManager.parameters.ElitismRate;
                elitismSlider.onValueChanged.AddListener(OnElitismChanged);
            }
            
            // 更新参数显示
            UpdateParameterTexts();
            
            // 初始化输入字段
            if (gaManager != null)
            {
                Vector3 center = gaManager.transform.position;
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
            if (generationSlider != null && gaManager != null)
            {
                generationSlider.maxValue = gaManager.parameters.MaxGenerations;
                generationSlider.value = 0;
            }
        }
        
        // 开始执行遗传算法
        public void StartGA()
        {
            if (gaManager == null || isRunning)
                return;
                
            isRunning = true;
            gaCoroutine = StartCoroutine(gaManager.RunGA(OnGAComplete));
        }
        
        // 停止遗传算法
        public void StopGA()
        {
            if (gaCoroutine != null)
            {
                StopCoroutine(gaCoroutine);
                gaCoroutine = null;
            }
            
            isRunning = false;
        }
        
        // 重置遗传算法
        public void ResetGA()
        {
            StopGA();
            
            if (gaManager != null)
            {
                gaManager.ResetAlgorithm();
                
                // 重新设置起始点和目标点
                SetStartPoint();
                SetTargetPoint();
            }
            
            if (generationSlider != null)
                generationSlider.value = 0;
                
            if (generationText != null)
                generationText.text = "0";
        }
        
        // 设置起始点
        public void SetStartPoint()
        {
            if (gaManager == null || startXInput == null || startYInput == null || startZInput == null)
                return;
                
            if (float.TryParse(startXInput.text, out float x) &&
                float.TryParse(startYInput.text, out float y) &&
                float.TryParse(startZInput.text, out float z))
            {
                gaManager.SetStartPoint(new Vector3(x, y, z));
            }
        }
        
        // 设置目标点
        public void SetTargetPoint()
        {
            if (gaManager == null || targetXInput == null || targetYInput == null || targetZInput == null)
                return;
                
            if (float.TryParse(targetXInput.text, out float x) &&
                float.TryParse(targetYInput.text, out float y) &&
                float.TryParse(targetZInput.text, out float z))
            {
                gaManager.SetTargetPoint(new Vector3(x, y, z));
            }
        }
        
        // 遗传算法参数变化回调
        public void OnPopulationChanged(float value)
        {
            if (gaManager != null)
            {
                gaManager.parameters.PopulationSize = Mathf.RoundToInt(value);
                UpdateParameterTexts();
            }
        }
        
        public void OnMutationChanged(float value)
        {
            if (gaManager != null)
            {
                gaManager.parameters.MutationRate = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnCrossoverChanged(float value)
        {
            if (gaManager != null)
            {
                gaManager.parameters.CrossoverRate = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnElitismChanged(float value)
        {
            if (gaManager != null)
            {
                gaManager.parameters.ElitismRate = value;
                UpdateParameterTexts();
            }
        }
        
        // 更新参数显示文本
        private void UpdateParameterTexts()
        {
            if (gaManager == null) return;
            
            if (populationValueText != null)
                populationValueText.text = gaManager.parameters.PopulationSize.ToString();
                
            if (mutationValueText != null)
                mutationValueText.text = gaManager.parameters.MutationRate.ToString("F3");
                
            if (crossoverValueText != null)
                crossoverValueText.text = gaManager.parameters.CrossoverRate.ToString("F2");
                
            if (elitismValueText != null)
                elitismValueText.text = gaManager.parameters.ElitismRate.ToString("F2");
        }
        
        // 遗传算法完成时的回调
        private void OnGAComplete(List<Vector3> path)
        {
            isRunning = false;
            if (path != null && path.Count > 0)
            {
                float pathLength = 0;
                for (int i = 0; i < path.Count - 1; i++)
                {
                    pathLength += Vector3.Distance(path[i], path[i + 1]);
                }
                Debug.Log($"遗传算法完成，最佳路径长度: {pathLength:F2}");
            }
        }
        
        // 更新迭代计数器显示
        public void UpdateGenerationCount(int count)
        {
            if (generationSlider != null)
                generationSlider.value = count;
                
            if (generationText != null)
                generationText.text = count.ToString();
        }
    }
}
