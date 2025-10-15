using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace ACO
{
    public class ACOController : MonoBehaviour
    {
        public ACOManager acoManager;
        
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
        
        private Coroutine acoCoroutine;
        private bool isRunning = false;
        
        private void Start()
        {
            // 绑定按钮事件
            if (startButton != null)
                startButton.onClick.AddListener(StartACO);
                
            if (stopButton != null)
                stopButton.onClick.AddListener(StopACO);
                
            if (resetButton != null)
                resetButton.onClick.AddListener(ResetACO);
                
            if (setStartButton != null)
                setStartButton.onClick.AddListener(SetStartPoint);
                
            if (setTargetButton != null)
                setTargetButton.onClick.AddListener(SetTargetPoint);
                
            // 初始化输入字段
            if (acoManager != null)
            {
                Vector3 center = acoManager.transform.position;
                if (startXInput != null) startXInput.text = center.x.ToString();
                if (startYInput != null) startYInput.text = center.y.ToString();
                if (startZInput != null) startZInput.text = (center.z - 10).ToString();
                
                if (targetXInput != null) targetXInput.text = center.x.ToString();
                if (targetYInput != null) targetYInput.text = center.y.ToString();
                if (targetZInput != null) targetZInput.text = (center.z + 10).ToString();
                
                // 设置起始点和目标点
                SetStartPoint();
                SetTargetPoint();
            }
            
            // 设置迭代滑块
            if (iterationSlider != null && acoManager != null)
            {
                iterationSlider.maxValue = acoManager.parameters.MaxIterations;
                iterationSlider.value = 0;
            }
        }
        
        // 开始执行ACO算法
        public void StartACO()
        {
            if (acoManager == null || isRunning)
                return;
                
            isRunning = true;
            acoCoroutine = StartCoroutine(acoManager.RunACO(OnACOComplete));
        }
        
        // 停止ACO算法
        public void StopACO()
        {
            if (acoCoroutine != null)
            {
                StopCoroutine(acoCoroutine);
                acoCoroutine = null;
            }
            
            isRunning = false;
        }
        
        // 重置ACO算法
        public void ResetACO()
        {
            StopACO();
            
            if (acoManager != null)
            {
                acoManager.ResetPheromones();
                acoManager.InitializeGrid();
                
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
            if (acoManager == null || startXInput == null || startYInput == null || startZInput == null)
                return;
                
            if (float.TryParse(startXInput.text, out float x) &&
                float.TryParse(startYInput.text, out float y) &&
                float.TryParse(startZInput.text, out float z))
            {
                acoManager.SetStartPoint(new Vector3(x, y, z));
            }
        }
        
        // 设置目标点
        public void SetTargetPoint()
        {
            if (acoManager == null || targetXInput == null || targetYInput == null || targetZInput == null)
                return;
                
            if (float.TryParse(targetXInput.text, out float x) &&
                float.TryParse(targetYInput.text, out float y) &&
                float.TryParse(targetZInput.text, out float z))
            {
                acoManager.SetTargetPoint(new Vector3(x, y, z));
            }
        }
        
        // ACO算法完成时的回调
        private void OnACOComplete(List<Vector3> path)
        {
            isRunning = false;
            Debug.Log($"ACO算法完成，最佳路径长度: {Vector3.Distance(path[0], path[path.Count - 1])}");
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
