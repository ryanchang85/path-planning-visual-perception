using UnityEngine;
using UnityEngine.AI; // For NavMeshAgent to apply external force (optional)

public class CameraAttraction : MonoBehaviour
{
    // Camera object
    public Camera mainCamera;

    // Dictionary to store all 3D objects with their visibility and mesh saliency
    private Dictionary<GameObject, float> objectVisibilitySaliency = new Dictionary<GameObject, float>();

    // Target object (the object with the highest combined value)
    private GameObject targetObject;

    // Target direction (the direction from the camera to the target object)
    private Vector3 targetDirection;

    // Attraction force magnitude
    public float attractionForce = 10.0f;

    // Timer for periodically updating the target object
    private float updateInterval = 2.0f;
    private float lastUpdateTime;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        lastUpdateTime = Time.time;
    }

    void Update()
    {
        if (Time.time - lastUpdateTime >= updateInterval)
        {
            CalculateTargetObject();
            lastUpdateTime = Time.time;
        }
        if (targetObject != null)
        {
            ApplyAttractionForce();
        }
    }

private void CalculateTargetObject()
{
    objectVisibilitySaliency.Clear();

    // Iterate through all 3D objects in the scene (assuming here that 3D objects have MeshRenderer components)
    MeshRenderer[] renderers = FindObjectsOfType<MeshRenderer>();
    foreach (var renderer in renderers)
    {
        GameObject obj = renderer.gameObject;
        Mesh mesh = renderer.GetComponent<MeshFilter>().mesh;

        ComplexVisibilityCalculation visibilityCalc = obj.AddComponent<ComplexVisibilityCalculation>();
        visibilityCalc.mesh = mesh;
        visibilityCalc.camera = mainCamera;
        float visibility = visibilityCalc.ComputeComplexVisibilityMetric();
        Destroy(visibilityCalc); 
        float saliency = CalculateMeshSaliency(mesh); // This function needs to be implemented
        float combinedValue = visibility + saliency;
        objectVisibilitySaliency[obj] = combinedValue;
    }

    targetObject = null;
    float maxCombinedValue = float.MinValue;
    foreach (var kvp in objectVisibilitySaliency)
    {
        if (kvp.Value > maxCombinedValue)
        {
            maxCombinedValue = kvp.Value;
            targetObject = kvp.Key;
        }
    }
if (targetObject != null)
{
    targetDirection = (targetObject.transform.position - mainCamera.transform.position).normalized;
}
}

private void ApplyAttractionForce()
{
    // mainCamera.transform.position += targetDirection * attractionForce * Time.deltaTime;
    // Assuming the camera has a Rigidbody component
    Rigidbody cameraRigidbody = mainCamera.GetComponent<Rigidbody>();
    if (cameraRigidbody != null)
    {
        // Add a force in the target direction
        cameraRigidbody.AddForce(targetDirection * attractionForce, ForceMode.Impulse);
        // cameraRigidbody.AddForce(targetDirection * attractionForce / Time.deltaTime, ForceMode.Force);
    }
    else
    {
        Debug.LogWarning("Camera does not have a Rigidbody component! Force application may not work as expected.");
    }
}

private float CalculateMeshSaliency(Mesh mesh)
{
    // Implement mesh saliency calculation algorithm
    return 0.5f; // Placeholder value, needs to be replaced with actual calculation result
}
}












