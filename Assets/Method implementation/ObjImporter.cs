using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class ObjImporter : MonoBehaviour
{
    public string objFilePath;
    private Mesh mesh;

    void Start()
    {
        if (!string.IsNullOrEmpty(objFilePath) && File.Exists(objFilePath))
        {
            mesh = new Mesh();
            ParseObjFile(objFilePath, mesh);
            GetComponent<MeshFilter>().mesh = mesh;
            GetComponent<MeshRenderer>().material = new Material(Shader.Find("Standard"));
        }
        else
        {
            Debug.LogError("Obj file path is empty or file does not exist.");
        }
    }

    void ParseObjFile(string filePath, Mesh mesh)
    {
        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> triangles = new List<int>();

        using (StreamReader sr = new StreamReader(filePath))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                line = line.Trim();
                if (line.StartsWith("v "))
                {
                    string[] parts = line.Split(' ');
                    vertices.Add(new Vector3(float.Parse(parts[1]), float.Parse(parts[2]), float.Parse(parts[3])));
                }
                else if (line.StartsWith("vt "))
                {
                    string[] parts = line.Split(' ');
                    uvs.Add(new Vector2(float.Parse(parts[1]), float.Parse(parts[2])));
                }
                else if (line.StartsWith("vn "))
                {
                    string[] parts = line.Split(' ');
                    normals.Add(new Vector3(float.Parse(parts[1]), float.Parse(parts[2]), float.Parse(parts[3])));
                }
                else if (line.StartsWith("f "))
                {
                    string[] parts = line.Split(' ');
                    for (int i = 1; i < parts.Length; i++)
                    {
                        string[] indices = parts[i].Split('/');
                        int vertexIndex = int.Parse(indices[0]) - 1;
                        int uvIndex = indices.Length > 1 && !string.IsNullOrEmpty(indices[1]) ? int.Parse(indices[1]) - 1 : -1;
                        int normalIndex = indices.Length > 2 && !string.IsNullOrEmpty(indices[2]) ? int.Parse(indices[2]) - 1 : -1;

                        triangles.Add(vertexIndex);

                        // Assuming UV and normal indices are always provided in the same order as vertices
                        // If not, you may need to add logic to reorder or handle missing indices
                        if (uvIndex != -1)
                        {
                            // Here we're just storing the UV index, but you'd typically use it to look up the actual UV coordinate
                            // For simplicity, we're ignoring this step in this example
                        }

                        if (normalIndex != -1)
                        {
                            // Similarly, we're ignoring the normal index in this example
                            // In a real implementation, you'd use it to look up the actual normal vector
                        }

                        // Note: In a more robust implementation, you would handle cases where indices are out of range
                        // or where the number of indices per face varies (e.g., quads or polygons with more than 4 vertices)
                    }
                }
            }
        }

        mesh.vertices = vertices.ToArray();
        // Note: In a real implementation, you would also need to set up UVs and normals correctly
        // For simplicity, we're skipping this step in this example
        // mesh.uv = uvs.ToArray();
        // mesh.normals = normals.ToArray();

        // Since we're only handling triangles in this example, we need to ensure our triangle indices are in the correct format
        // Unity expects triangles to be defined as triplets of indices
        int[] triangleArray = new int[triangles.Count / 3 * 3];
        for (int i = 0; i < triangles.Count / 3; i++)
        {
            triangleArray[i * 3] = triangles[i * 3];
            triangleArray[i * 3 + 1] = triangles[i * 3 + 1];
            triangleArray[i * 3 + 2] = triangles[i * 3 + 2];
        }
        mesh.triangles = triangleArray;

        // Optionally, you can calculate normals and tangents for the mesh
        // mesh.RecalculateNormals();
        // mesh.RecalculateTangents();
    }
}



































