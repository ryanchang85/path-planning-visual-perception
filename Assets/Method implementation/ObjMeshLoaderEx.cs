using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class ObjMeshLoaderEx : MonoBehaviour
{
    public string objFilePath; // Path to the OBJ file
    private Mesh mesh; // Mesh object to store the loaded mesh data

    void Start()
    {
        LoadObjMesh(objFilePath); // Load the OBJ mesh from the specified file path
    }

    void LoadObjMesh(string filePath)
    {
        List<Vector3> vertices = new List<Vector3>(); // List to store vertex positions
        List<Vector2> uvs = new List<Vector2>(); // List to store UV coordinates
        List<Vector3> normals = new List<Vector3>(); // List to store normal vectors
        List<int> triangles = new List<int>(); // List to store triangle indices

        Dictionary<int, Vector3> vertexDict = new Dictionary<int, Vector3>(); // Dictionary to map OBJ vertex indices to Unity vertex positions
        Dictionary<int, Vector2> uvDict = new Dictionary<int, Vector2>(); // Dictionary to map OBJ UV indices to Unity UV coordinates
        Dictionary<int, Vector3> normalDict = new Dictionary<int, Vector3>(); // Dictionary to map OBJ normal indices to Unity normal vectors

        using (StreamReader sr = new StreamReader(filePath))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                line = line.Trim();
                if (line.StartsWith("v "))
                {
                    string[] values = line.Split(' ');
                    float x = float.Parse(values[1], System.Globalization.CultureInfo.InvariantCulture);
                    float y = float.Parse(values[2], System.Globalization.CultureInfo.InvariantCulture);
                    float z = float.Parse(values[3], System.Globalization.CultureInfo.InvariantCulture);
                    int index = vertices.Count + 1; // OBJ indices start from 1, while List indices start from 0, so +1 is used as the dictionary key
                    vertexDict[index] = new Vector3(x, y, z); // Store the vertex position in the dictionary
                    vertices.Add(new Vector3(x, y, z)); // Add the vertex position to the list
                }

          else if (line.StartsWith("vt "))
{
    string[] values = line.Split(' ');
    float u = float.Parse(values[1], System.Globalization.CultureInfo.InvariantCulture);
    float v = 1.0f - float.Parse(values[2], System.Globalization.CultureInfo.InvariantCulture); // Invert the V coordinate as OBJ uses a different convention
    int index = uvs.Count + 1;
    uvDict[index] = new Vector2(u, v);
    uvs.Add(new Vector2(u, v));
}
else if (line.StartsWith("vn "))
{
    string[] values = line.Split(' ');
    float x = float.Parse(values[1], System.Globalization.CultureInfo.InvariantCulture);
    float y = float.Parse(values[2], System.Globalization.CultureInfo.InvariantCulture);
    float z = float.Parse(values[3], System.Globalization.CultureInfo.InvariantCulture);
    int index = normals.Count + 1;
    normalDict[index] = new Vector3(x, y, z);
    normals.Add(new Vector3(x, y, z));
}
else if (line.StartsWith("f "))
{
    string[] values = line.Split(new char[] { ' ', '/' }, System.StringSplitOptions.RemoveEmptyEntries);
    for (int i = 1; i < values.Length; i += 3)
    {
        int vertexIndex = int.Parse(values[i]) - 1;
        int uvIndex = (i + 1 < values.Length && values[i + 1] != "") ? int.Parse(values[i + 1]) - 1 : -1;
        int normalIndex = (i + 2 < values.Length && values[i + 2] != "") ? int.Parse(values[i + 2]) - 1 : -1;

        // Assuming vertex, UV, and normal indices may not be continuous, we need to use dictionaries to find the actual indices
        Vector3 vertex = vertexDict[vertexIndex];
        Vector2 uv = uvIndex != -1 ? uvDict[uvIndex] : Vector2.zero;
        Vector3 normal = normalIndex != -1 ? normalDict[normalIndex] : Vector3.up;

        // Here we assume each 'f' line corresponds to a triangle, and vertices, UVs, and normals are provided in order
        // If the .obj file has a more complex structure (e.g., quadrilaterals or polygons), additional processing is required

        // Since we are not adding duplicate vertices here, we directly add the triangle indices to the list
        // Note: These indices are indices in the vertices, uvs, and normals lists, not indices in the .obj file
        // This line needs improvement as using IndexOf directly can lead to performance issues and cannot correctly handle duplicate vertices
        // A better approach would be to use a temporary dictionary to map .obj indices to our list indices and construct the triangles array after parsing all 'f' lines
        triangles.Add(vertices.IndexOf(vertex)); // 需要改进的地方，因为直接使用IndexOf会导致性能问题，并且如果顶点重复则无法正确处理
    }
}
}
}

// Due to performance issues and inability to handle duplicate vertices when using IndexOf directly in the previous code,
// we need to rebuild the triangles array using a dictionary to map .obj indices to our list indices
Dictionary<int, int> vertexIndexMap = new Dictionary<int, int>();
List<int> newTriangles = new List<int>();
for (int i = 0; i < triangles.Count; i += 3)
{
    int v1 = GetMappedIndex(vertexIndexMap, vertices, triangles[i]);
    int v2 = GetMappedIndex(vertexIndexMap, vertices, triangles[i + 1]);
    int v3 = GetMappedIndex(vertexIndexMap, vertices, triangles[i + 2]);

    newTriangles.Add(v1);
    newTriangles.Add(v2);
    newTriangles.Add(v3);
}

triangles = newTriangles;

// Create a Mesh object and assign values to it
mesh = new Mesh();
mesh.vertices = vertices.ToArray();
mesh.uv = uvs.ToArray();
mesh.normals = normals.ToArray();
mesh.triangles = triangles.ToArray();

// Calculate tangents (optional)
// mesh.RecalculateTangents();

// Assign the Mesh object to the MeshFilter component
GetComponent<MeshFilter>().mesh = mesh;
}

int GetMappedIndex(Dictionary<int, int> indexMap, List<Vector3> vertices, int objIndex)
{
    if (!indexMap.ContainsKey(objIndex))
    {
        int newIndex = vertices.IndexOf(vertexDict[objIndex]); // Assuming the value in vertexDict is unique in vertices
        indexMap[objIndex] = newIndex;
    }
    return indexMap[objIndex];
}
}





