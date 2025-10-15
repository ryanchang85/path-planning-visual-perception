using UnityEngine;

public class MeshSaliencyCalculator : MonoBehaviour
{
    // Mesh object
    public Mesh mesh;

    // Saliency calculation result (saliency value for each vertex)
    private float[] saliencyValues;

    // Constructor or Awake method for initialization
    private void Awake()
    {
        // Ensure that the mesh object is assigned
        if (mesh == null)
        {
            Debug.LogError("Mesh is not assigned!");
            return;
        }

        // Initialize the saliency calculation result array
        saliencyValues = new float[mesh.vertexCount];

        // Calculate saliency
        CalculateSaliency();
    }

    // Method to calculate saliency
    private void CalculateSaliency()
    {
        // Get the vertices and triangle indices of the mesh
        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;

        // Iterate over each vertex and calculate its saliency
        for (int i = 0; i < vertices.Length; i++)
        {
            // Initialize the saliency value to 0
            float saliency = 0.0f;

            // Geometric saliency calculation
            saliency += CalculateGeometricSaliency(i, vertices, triangles);

            // Texture saliency calculation (assuming UV coordinates are available)
            saliency += CalculateTextureSaliency(i, mesh.uv);

            // Color saliency calculation (assuming the mesh has color information)
            saliency += CalculateColorSaliency(i, mesh.colors);

            // Store the saliency value
            saliencyValues[i] = saliency;
        }

        // Visualize the saliency results (optional)
        VisualizeSaliency();
    }

// Method to calculate geometric saliency
private float CalculateGeometricSaliency(int vertexIndex, Vector3[] vertices, int[] triangles)
{
    // Get the position of the current vertex
    Vector3 vertexPosition = vertices[vertexIndex];

    // Initialize the saliency value to 0
    float saliency = 0.0f;

    // Iterate over each triangle and calculate the contribution of the current vertex to the triangle
    for (int i = 0; i < triangles.Length; i += 3)
    {
        // Get the three vertices of the triangle
        Vector3 v0 = vertices[triangles[i]];
        Vector3 v1 = vertices[triangles[i + 1]];
        Vector3 v2 = vertices[triangles[i + 2]];

        // Calculate the area of the triangle
        float area = Mathf.Sqrt(Mathf.Pow(v1.x - v0.x, 2) + Mathf.Pow(v1.y - v0.y, 2) + Mathf.Pow(v1.z - v0.z, 2)) *
                      Mathf.Cross(v1 - v0, v2 - v0).magnitude / 2.0f;

        // Calculate the distances between the current vertex and the other vertices of the triangle
        float distance0 = Vector3.Distance(vertexPosition, v0);
        float distance1 = Vector3.Distance(vertexPosition, v1);
        float distance2 = Vector3.Distance(vertexPosition, v2);

        // Calculate saliency based on distances and area (using a simple inverse relationship as an example)
        saliency += (1.0f / (distance0 + distance1 + distance2)) * area;
    }

    // Normalize the saliency value (optional)
    saliency /= triangles.Length / 3.0f;

    return saliency;
}

// Method to calculate texture saliency (assuming UV coordinates are available)
private float CalculateTextureSaliency(int vertexIndex, Vector2[] uvs)
{
    // Ensure that UV coordinates are available
    if (uvs == null || uvs.Length != mesh.vertexCount)
    {
        Debug.LogError("UV coordinates are not assigned or have incorrect length!");
        return 0.0f;
    }

    // Get the UV coordinates of the current vertex
    Vector2 uv = uvs[vertexIndex];

    // Initialize the saliency value to 0 (more complex calculations can be done based on the specific content of the texture)
    float saliency = 0.0f;

    // Example: Assume lower saliency in the center region of the texture and higher saliency in the edge regions
    float uDistance = Mathf.Abs(uv.x - 0.5f);
    float vDistance = Mathf.Abs(uv.y - 0.5f);
    saliency = uDistance + vDistance; // Simple example of saliency calculation

    // Normalize the saliency value (optional)
    saliency /= 1.0f; // In this simple example, it is already a normalized value

    return saliency;
}

// Method to calculate color saliency (assuming the mesh has color information)
private float CalculateColorSaliency(int vertexIndex, Color[] colors)
{
    // Ensure that color information is available
    if (colors == null || colors.Length != mesh.vertexCount)
    {
        Debug.LogError("Colors are not assigned or have incorrect length!");
        return 0.0f;
    }

    // Get the color of the current vertex
    Color color = colors[vertexIndex];

    // Initialize the saliency value to 0 (more complex calculations can be done based on the specific content of the colors)
    float saliency = 0.0f;

    // Example: Assume brighter colors have higher saliency and darker colors have lower saliency
    float brightness = color.r * 0.299f + color.g * 0.587f + color.b * 0.114f; // Calculate brightness
    saliency = brightness; // Simple example of saliency calculation

    // Normalize the saliency value (optional)
    saliency /= 1.0f; // In this simple example, it is already a normalized value (between 0 and 1)

    return saliency;
}

// Method to visualize saliency results (optional)
private void VisualizeSaliency()
{
    // Create a new Mesh object for visualization
    Mesh visualizationMesh = new Mesh();

    // Copy the vertices and triangle indices from the original mesh
    visualizationMesh.vertices = mesh.vertices;
    visualizationMesh.triangles = mesh.triangles;

    // Create a color array for visualization
    Color[] visualizationColors = new Color[mesh.vertexCount];

    // Set colors based on saliency values (using a simple color mapping as an example)
    for (int i = 0; i < saliencyValues.Length; i++)
    {
        float saliency = saliencyValues[i];
        visualizationColors[i] = Color.HSVToRGB(saliency, 1.0f, 1.0f); // Map using HSV color space
    }

    // Set the colors of the visualization Mesh
    visualizationMesh.colors = visualizationColors;

    // Create a new GameObject to display the visualization result
    GameObject visualizationObject = new GameObject("Mesh Saliency Visualization");
    visualizationObject.AddComponent<MeshRenderer>();
    visualizationObject.GetComponent<MeshRenderer>().material = new Material(Shader.Find("Standard"));
    visualizationObject.GetComponent<MeshRenderer>().material.SetColor("_Color", Color.white); // Set base color to white (actual color determined by vertex colors)
    visualizationObject.GetComponent<MeshFilter>().mesh = visualizationMesh;
}
}






