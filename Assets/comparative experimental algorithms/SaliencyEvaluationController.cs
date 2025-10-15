using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SaliencyEvaluation
{
    public class SaliencyEvaluationController : MonoBehaviour
    {
        [Header("核心管理器")]
        public GaussianCurvatureSaliencyManager saliencyManager;

        [Header("UI元素")]
        public Button startEvaluationButton;
        public Text statusText;
        public GameObject resultPanel;
        public Transform resultContainer;
        public GameObject buildingResultPrefab;

        void Start()
        {
            if (startEvaluationButton != null)
                startEvaluationButton.onClick.AddListener(StartEvaluation);

            if (resultPanel != null)
                resultPanel.SetActive(false);
        }

        /// <summary>
        /// 开始显著性评估
        /// </summary>
        void StartEvaluation()
        {
            if (saliencyManager == null)
            {
                statusText.text = "错误：未指定核心管理器！";
                return;
            }

            statusText.text = "正在评估建筑显著性...";
            StartCoroutine(WaitForEvaluationComplete());
        }

        /// <summary>
        /// 等待评估完成并显示结果
        /// </summary>
        IEnumerator WaitForEvaluationComplete()
        {
            // 等待几帧确保评估开始
            yield return new WaitForSeconds(1);

            // 轮询直到所有建筑评估完成
            while (saliencyManager.buildingSaliencyScores.Count < saliencyManager.buildingMeshes.Count)
            {
                yield return new WaitForSeconds(0.5f);
            }

            statusText.text = "评估完成！";
            ShowEvaluationResults();
        }

        /// <summary>
        /// 显示评估结果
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

            // 生成新结果
            foreach (var pair in saliencyManager.buildingSaliencyScores)
            {
                GameObject resultObj = Instantiate(buildingResultPrefab, resultContainer);
                resultObj.GetComponentInChildren<Text>().text = $"{pair.Key.name} - 显著性评分: {pair.Value:F4}";
            }

            resultPanel.SetActive(true);
        }
    }
}