using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class VisualSalienceEnergy : MonoBehaviour
{
    // Main camera object
    public Camera mainCamera;

    // Dictionary to store all 3D objects and their visual salience values
    private Dictionary<GameObject, float> objectVisualSalience = new Dictionary<GameObject, float>();

    // Dictionary to store all 3D objects and their mesh salience values
    private Dictionary<GameObject, float> objectMeshSalience = new Dictionary<GameObject, float>();

    // Dictionary to store all 3D objects and their list of face centroids
    private Dictionary<GameObject, List<Vector3>> objectFaceCentroids = new Dictionary<GameObject, List<Vector3>>();

    // Visual salience energy value Ev
    public float Ev;

    // Initialization
    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main; // Assign the main camera if it is not already assigned

        // Calculate the visual salience and mesh salience for each 3D object in the scene
        CalculateObjectSaliences();

        // Calculate the visual salience energy value Ev
        CalculateVisualSalienceEnergy();
    }
// Calculate the visual salience and mesh salience for each 3D object in the scene
private void CalculateObjectSaliences()
{
    // Iterate through all 3D objects in the scene (assuming they have a MeshRenderer component)
    MeshRenderer[] renderers = FindObjectsOfType<MeshRenderer>();
    foreach (var renderer in renderers)
    {
        GameObject obj = renderer.gameObject;
        Mesh mesh = renderer.GetComponent<MeshFilter>().mesh;

        // Calculate visual salience (placeholder function, needs to be implemented based on actual requirements)
        float visualSalience = CalculateVisualSalience(obj, mesh);
        objectVisualSalience[obj] = visualSalience;

        // Calculate mesh salience (placeholder function, needs to be implemented based on actual requirements)
        float meshSalience = CalculateMeshSalience(mesh);
        objectMeshSalience[obj] = meshSalience;

        // Calculate face centroids (for subsequent calculations)
        List<Vector3> faceCentroids = CalculateFaceCentroids(mesh);
        objectFaceCentroids[obj] = faceCentroids;
    }
}

// Calculate the visual salience energy value Ev
private void CalculateVisualSalienceEnergy()
{
    // Find the object with the highest visual salience near the camera
    GameObject highestSalienceObject = null;
    float highestSalience = float.MinValue;
    foreach (var kvp in objectVisualSalience)
    {
        if (kvp.Value > highestSalience)
        {
            highestSalience = kvp.Value;
            highestSalienceObject = kvp.Key;
        }
    }

    if (highestSalienceObject == null) return; // Exit the function if no object is found

    // Calculate the combined visual salience and mesh salience for the object
    float combinedSalience = objectVisualSalience[highestSalienceObject] + objectMeshSalience[highestSalienceObject];

    // Calculate the average distance of all camera rays to the centroids of the object's faces
    float averageRayDistance = CalculateAverageRayDistance(highestSalienceObject);

    // Find the object with the highest visual salience among neighboring objects and calculate its distance to the camera
    float maxNeighborSalienceDistance = float.MinValue;
    foreach (var kvp in objectVisualSalience)
    {
        if (kvp.Key != highestSalienceObject) // Exclude the object itself
        {
            float distance = Vector3.Distance(kvp.Key.transform.position, mainCamera.transform.position);
            if (kvp.Value > objectVisualSalience[highestSalienceObject] && distance > maxNeighborSalienceDistance)
            {
                maxNeighborSalienceDistance = distance;
            }
        }
    }

    // If no other object with higher visual salience is found, use a large default value (to avoid division by zero)
    if (maxNeighborSalienceDistance <= 0)
        maxNeighborSalienceDistance = 1000.0f; // This value can be adjusted based on actual situations

    // Calculate the visual salience energy value Ev
    Ev = combinedSalience * averageRayDistance / maxNeighborSalienceDistance;
}

// Calculate visual salience (placeholder function, needs to be implemented based on actual requirements)
private float CalculateVisualSalience(GameObject obj, Mesh mesh)
{
    // Implement your visual salience calculation algorithm
    // Here returns a sample value
    return 0.5f; // Placeholder value, needs to be replaced with actual calculation result
}

// Calculate mesh salience (placeholder function, needs to be implemented based on actual requirements)
private float CalculateMeshSalience(Mesh mesh)
{
    // Implement your mesh salience calculation algorithm
    // Here returns a sample value
    return 0.5f; // Placeholder value, needs to be replaced with actual calculation result
}

// Calculate face centroids
private List<Vector3> CalculateFaceCentroids(Mesh mesh)
{
    List<Vector3> centroids = new List<Vector3>();
    Vector3[] vertices = mesh.vertices;
    int[] triangles = mesh.triangles;

    for (int i = 0; i < triangles.Length; i += 3)
    {
        Vector3 centroid = (vertices[triangles[i]] + vertices[triangles[i + 1]] + vertices[triangles[i + 2]]) / 3.0f;
        centroids.Add(centroid);
    }

    return centroids;
}

// Calculate the average distance of all camera ray directions to the centroids of the object's faces
private float CalculateAverageRayDistance(GameObject obj)
{
    List<Vector3> faceCentroids = objectFaceCentroids[obj];
    float totalDistance = 0.0f;

    foreach (var centroid in faceCentroids)
    {
        Vector3 rayDirection = (centroid - mainCamera.transform.position).normalized;
        Ray ray = new Ray(mainCamera.transform.position, rayDirection);
        float distance = Vector3.Distance(ray.origin, centroid); // Simplified as calculating the distance from the origin to the centroid, actual implementation may need to consider the intersection of the ray and the mesh
        totalDistance += distance;
    }

    return totalDistance / faceCentroids.Count;
}
