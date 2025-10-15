using UnityEngine;

public class VisibilityIntensity : MonoBehaviour
{
    // Camera reference
    public Camera cameraReference;

    // Size of the object (calculation method can be adjusted as needed)
    private Vector3 objectSize;

    // Visibility intensity of the object (range 0-1)
    private float visibilityIntensity;

    void Start()
    {
        // Use the main camera if no camera reference is specified
        if (cameraReference == null)
            cameraReference = Camera.main;

        // Get the size of the object (using the bounding box size as the object's size here)
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
            objectSize = renderer.bounds.size;
        else
            Debug.LogError("No Renderer component found on the object!");
    }

    void Update()
    {
        // Calculate the visibility intensity of the object
        visibilityIntensity = CalculateVisibilityIntensity();

        // You can add code here to use visibilityIntensity, such as for debugging output or applying effects
        Debug.Log("Visibility Intensity: " + visibilityIntensity);
    }

// Method to calculate the visibility intensity of the object
private float CalculateVisibilityIntensity()
{
    // Return 0 indicating invisibility if no camera reference is found
    if (cameraReference == null)
        return 0f;

    // Get the bounding box of the object
    Renderer renderer = GetComponent<Renderer>();
    if (renderer == null)
        return 0f;

    Bounds bounds = renderer.bounds;

    // Check if the object is within the camera's frustum
    if (!IsObjectInFrustum(bounds, cameraReference))
        return 0f;

    // Calculate the distance between the object and the camera
    float distance = Vector3.Distance(cameraReference.transform.position, bounds.center);

    // Calculate the relative size of the object to the camera (considering distance factor)
    Vector3 relativeSize = objectSize / distance;

    // Calculate the angle between the object and the camera (considering the object's orientation)
    Vector3 direction = (bounds.center - cameraReference.transform.position).normalized;
    float angle = Vector3.Angle(direction, cameraReference.transform.forward);

    // Calculate the degree of occlusion (using raycasting method)
    float occlusion = CalculateOcclusion(bounds, cameraReference);

    // Calculate the visibility intensity based on the above factors
    // Using a simplified formula here: Visibility Intensity = (Relative Size * (1 - Occlusion)) / (1 + Angle^2)
    // Note: This formula is a simplified example, and you can adjust the weights and calculation methods in the formula as needed
    float intensity = (relativeSize.magnitude * (1 - occlusion)) / (1 + angle * angle);

    // Ensure the visibility intensity is within the range of 0-1
    return Mathf.Clamp01(intensity);
}

// Method to check if the object is within the camera's frustum
private bool IsObjectInFrustum(Bounds bounds, Camera camera)
{
    Plane[] planes = GeometryUtility.CalculateFrustumPlanes(camera);
    return GeometryUtility.TestPlanesAABB(planes, bounds);
}

// Method to calculate the degree of occlusion (using raycasting method)
private float CalculateOcclusion(Bounds bounds, Camera camera)
{
    float occlusion = 0f;
    int numRays = 10; // Number of rays, can be adjusted as needed

    for (int i = 0; i < numRays; i++)
    {
        // Randomly select a point within the object's bounding box as the starting point of the ray
        Vector3 randomPoint = bounds.center + bounds.extents * (Vector3.one * (2f * Random.value - 1f));

        // Cast a ray to the camera position
        Ray ray = new Ray(randomPoint, (camera.transform.position - randomPoint).normalized);
        RaycastHit hit;

        // Perform raycasting
        if (Physics.Raycast(ray, out hit))
        {
            // If the ray hits another object (not the current object), increase the degree of occlusion
            if (hit.collider.gameObject != gameObject)
            {
                occlusion += 1f / numRays; // Average the degree of occlusion based on the number of rays
            }
        }
    }

    // Return the degree of occlusion (range 0-1)
    return occlusion;
}
