using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SaliencyVisibility
{
    public class SaliencyVisibilityUIController : MonoBehaviour
    {
        [Header("核心管理器")]
        public GaussianSaliencyWithVisibility saliencyManager;

        [Header("UI元素")]
        public Button startEvaluationButton;
        public Text statusText;
        public GameObject resultPanel;
        public Transform resultContainer;
        public GameObject buildingResultPrefab;
        public Slider scaleLevelsSlider;
        public Slider baseSigmaSlider;
        public Text scaleLevelsText;
        public Text baseSigmaText;

        void Start()
        {
            if (startEvaluationButton != null)
                startEvaluationButton.onClick.AddListener(StartEvaluation);

            if (scaleLevelsSlider != null)
            {
                scaleLevelsSlider.onValueChanged.AddListener(OnScaleLevelsChanged);
                scaleLevelsSlider.value = saliencyManager.scaleLevels;
                scaleLevelsText.text = $"多尺度层级: {saliencyManager.scaleLevels}";
            }

            if (baseSigmaSlider != null)
            {
                baseSigmaSlider.onValueChanged.AddListener(OnBaseSigmaChanged);
                baseSigmaSlider.value = saliencyManager.baseSigma;
                baseSigmaText.text = $"基础高斯尺度: {saliencyManager.baseSigma:F2}";
            }

            if (resultPanel != null)
                resultPanel.SetActive(false);
        }

        /// <summary>
        /// 开始评估流程
        /// </summary>
        void StartEvaluation()
        {
            if (saliencyManager == null)
            {
                statusText.text = "错误：未指定核心管理器！";
                return;
            }

            statusText.text = "正在评估建筑显著性与可见性...";
            StartCoroutine(WaitForEvaluationComplete());
        }

        /// <summary>
        /// 等待评估完成并显示结果
        /// </summary>
        IEnumerator WaitForEvaluationComplete()
        {
            yield return new WaitForSeconds(1); // 等待初始化

            // 轮询直到所有建筑评估完成
            while (saliencyManager.buildingCompositeScores.Count < saliencyManager.buildingMeshes.Count)
            {
                yield return new WaitForSeconds(0.5f);
            }

            statusText.text = "评估完成！";
            ShowEvaluationResults();
        }

        /// <summary>
        /// 显示评估结果面板
        /// </summary>
        void ShowEvaluationResults()
        {
            if (resultPanel == null || buildingResultPrefab == null || resultContainer == null)
                return;

            // 清空原有结果
            foreach (Transform child in resultContainer)
            {
                Destroy(child.gameObject);
            }

            // 生成新结果（按评分降序排列）
            var sortedBuildings = new List<KeyValuePair<MeshFilter, float>>(saliencyManager.buildingCompositeScores);
            sortedBuildings.Sort((a, b) => b.Value.CompareTo(a.Value));

            foreach (var pair in sortedBuildings)
            {
                GameObject resultObj = Instantiate(buildingResultPrefab, resultContainer);
                resultObj.GetComponentInChildren<Text>().text = 
                    $"{pair.Key.name} - 综合评分: {pair.Value:F4}";
            }

            resultPanel.SetActive(true);
        }

        /// <summary>
        /// 多尺度层级调整回调
        /// </summary>
        void OnScaleLevelsChanged(float value)
        {
            saliencyManager.scaleLevels = Mathf.RoundToInt(value);
            scaleLevelsText.text = $"多尺度层级: {saliencyManager.scaleLevels}";
        }

        /// <summary>
        /// 基础高斯尺度调整回调
        /// </summary>
        void OnBaseSigmaChanged(float value)
        {
            saliencyManager.baseSigma = value;
            baseSigmaText.text = $"基础高斯尺度: {saliencyManager.baseSigma:F2}";
        }
    }
}