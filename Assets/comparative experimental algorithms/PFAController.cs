using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PotentialFieldACO
{
    public class PFAController : MonoBehaviour
    {
        public PFAManager pfaManager;
        
        [Header("UI Elements")]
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
        
        // Potential field parameter adjustment UI
        [Header("Potential Field Parameters")]
        public Slider repulsionSlider;
        public Slider attractionSlider;
        public Slider influenceRadiusSlider;
        public Slider potentialWeightSlider;
        public Text repulsionValueText;
        public Text attractionValueText;
        public Text radiusValueText;
        public Text weightValueText;
        
        private Coroutine pfaCoroutine;
        private bool isRunning = false;
        
        private void Start()
        {
            // Bind button events
            if (startButton != null)
                startButton.onClick.AddListener(StartPFA);
                
            if (stopButton != null)
                stopButton.onClick.AddListener(StopPFA);
                
            if (resetButton != null)
                resetButton.onClick.AddListener(ResetPFA);
                
            if (setStartButton != null)
                setStartButton.onClick.AddListener(SetStartPoint);
                
            if (setTargetButton != null)
                setTargetButton.onClick.AddListener(SetTargetPoint);
                
            // Bind potential field parameter slider events
            if (repulsionSlider != null && pfaManager != null)
            {
                repulsionSlider.minValue = 0.1f;
                repulsionSlider.maxValue = 20f;
                repulsionSlider.value = pfaManager.parameters.RepulsionCoefficient;
                repulsionSlider.onValueChanged.AddListener(OnRepulsionChanged);
            }
            
            if (attractionSlider != null && pfaManager != null)
            {
                attractionSlider.minValue = 0.1f;
                attractionSlider.maxValue = 20f;
                attractionSlider.value = pfaManager.parameters.AttractionCoefficient;
                attractionSlider.onValueChanged.AddListener(OnAttractionChanged);
            }
            
            if (influenceRadiusSlider != null && pfaManager != null)
            {
                influenceRadiusSlider.minValue = 0.5f;
                influenceRadiusSlider.maxValue = 10f;
                influenceRadiusSlider.value = pfaManager.parameters.ObstacleInfluenceRadius;
                influenceRadiusSlider.onValueChanged.AddListener(OnInfluenceRadiusChanged);
            }
            
            if (potentialWeightSlider != null && pfaManager != null)
            {
                potentialWeightSlider.minValue = 0f;
                potentialWeightSlider.maxValue = 1f;
                potentialWeightSlider.value = pfaManager.parameters.PotentialFieldWeight;
                potentialWeightSlider.onValueChanged.AddListener(OnPotentialWeightChanged);
            }
            
            // Update parameter displays
            UpdateParameterTexts();
            
            // Initialize input fields
            if (pfaManager != null)
            {
                Vector3 center = pfaManager.transform.position;
                if (startXInput != null) startXInput.text = center.x.ToString("F1");
                if (startYInput != null) startYInput.text = center.y.ToString("F1");
                if (startZInput != null) startZInput.text = (center.z - 10).ToString("F1");
                
                if (targetXInput != null) targetXInput.text = center.x.ToString("F1");
                if (targetYInput != null) targetYInput.text = center.y.ToString("F1");
                if (targetZInput != null) targetZInput.text = (center.z + 10).ToString("F1");
                
                // Set start and target points
                SetStartPoint();
                SetTargetPoint();
            }
            
            // Set up iteration slider
            if (iterationSlider != null && pfaManager != null)
            {
                iterationSlider.maxValue = pfaManager.parameters.MaxIterations;
                iterationSlider.value = 0;
            }
        }
        
        // Start the Potential Field Ant Colony algorithm
        public void StartPFA()
        {
            if (pfaManager == null || isRunning)
                return;
                
            isRunning = true;
            pfaCoroutine = StartCoroutine(pfaManager.RunPFA(OnPFAComplete));
        }
        
        // Stop the algorithm
        public void StopPFA()
        {
            if (pfaCoroutine != null)
            {
                StopCoroutine(pfaCoroutine);
                pfaCoroutine = null;
            }
            
            isRunning = false;
        }
        
        // Reset the algorithm
        public void ResetPFA()
        {
            StopPFA();
            
            if (pfaManager != null)
            {
                pfaManager.ResetPheromones();
                pfaManager.InitializeGrid();
                
                // Reset start and target points
                SetStartPoint();
                SetTargetPoint();
            }
            
            if (iterationSlider != null)
                iterationSlider.value = 0;
                
            if (iterationText != null)
                iterationText.text = "0";
        }
        
        // Set start point
        public void SetStartPoint()
        {
            if (pfaManager == null || startXInput == null || startYInput == null || startZInput == null)
                return;
                
            if (float.TryParse(startXInput.text, out float x) &&
                float.TryParse(startYInput.text, out float y) &&
                float.TryParse(startZInput.text, out float z))
            {
                pfaManager.SetStartPoint(new Vector3(x, y, z));
            }
        }
        
        // Set target point
        public void SetTargetPoint()
        {
            if (pfaManager == null || targetXInput == null || targetYInput == null || targetZInput == null)
                return;
                
            if (float.TryParse(targetXInput.text, out float x) &&
                float.TryParse(targetYInput.text, out float y) &&
                float.TryParse(targetZInput.text, out float z))
            {
                pfaManager.SetTargetPoint(new Vector3(x, y, z));
            }
        }
        
        // Potential field parameter change callbacks
        public void OnRepulsionChanged(float value)
        {
            if (pfaManager != null)
            {
                pfaManager.parameters.RepulsionCoefficient = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnAttractionChanged(float value)
        {
            if (pfaManager != null)
            {
                pfaManager.parameters.AttractionCoefficient = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnInfluenceRadiusChanged(float value)
        {
            if (pfaManager != null)
            {
                pfaManager.parameters.ObstacleInfluenceRadius = value;
                UpdateParameterTexts();
            }
        }
        
        public void OnPotentialWeightChanged(float value)
        {
            if (pfaManager != null)
            {
                pfaManager.parameters.PotentialFieldWeight = value;
                UpdateParameterTexts();
            }
        }
        
        // Update parameter display texts
        private void UpdateParameterTexts()
        {
            if (pfaManager == null) return;
            
            if (repulsionValueText != null)
                repulsionValueText.text = pfaManager.parameters.RepulsionCoefficient.ToString("F1");
                
            if (attractionValueText != null)
                attractionValueText.text = pfaManager.parameters.AttractionCoefficient.ToString("F1");
                
            if (radiusValueText != null)
                radiusValueText.text = pfaManager.parameters.ObstacleInfluenceRadius.ToString("F1");
                
            if (weightValueText != null)
                weightValueText.text = pfaManager.parameters.PotentialFieldWeight.ToString("F1");
        }
        
        // Callback when PFA algorithm completes
        private void OnPFAComplete(List<Vector3> path)
        {
            isRunning = false;
            if (path != null && path.Count > 0)
            {
                Debug.Log($"PFA algorithm completed. Optimal path length: {Vector3.Distance(path[0], path[path.Count - 1]):F2}");
            }
        }
        
        // Update iteration count display
        public void UpdateIterationCount(int count)
        {
            if (iterationSlider != null)
                iterationSlider.value = count;
                
            if (iterationText != null)
                iterationText.text = count.ToString();
        }
    }
}
