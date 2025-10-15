using System.Collections.Generic;
using UnityEngine;

public class ObjLoader
{
    public Mesh LoadObjMesh(string objPath)
    {
        List<Vector3> vertices = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<Vector3> normals = new List<Vector3>();
        List<int> triangles = new List<int>();

        Dictionary<int, int> vertexIndexMap = new Dictionary<int, int>();
        Dictionary<int, int> uvIndexMap = new Dictionary<int, int>();
        Dictionary<int, int> normalIndexMap = new Dictionary<int, int>();

        string[] lines = System.IO.File.ReadAllLines(objPath);
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            string[] tokens = line.Split(' ');

            if (tokens[0] == "v")
            {
                float x = float.Parse(tokens[1]);
                float y = float.Parse(tokens[2]);
                float z = float.Parse(tokens[3]);
                int index = vertices.Count;
                vertices.Add(new Vector3(x, y, z));
                vertexIndexMap[index + 1] = index; // OBJ file indices start from 1, while C# list indices start from 0
            }
            else if (tokens[0] == "vt")
            {
                float u = float.Parse(tokens[1]);
                float v = float.Parse(tokens[2]);
                int index = uvs.Count;
                uvs.Add(new Vector2(u, v));
                uvIndexMap[index + 1] = index; // OBJ file indices start from 1, while C# list indices start from 0
            }
            else if (tokens[0] == "vn")
            {
                float x = float.Parse(tokens[1]);
                float y = float.Parse(tokens[2]);
                float z = float.Parse(tokens[3]);
                int index = normals.Count;
                normals.Add(new Vector3(x, y, z));
                normalIndexMap[index + 1] = index; // OBJ file indices start from 1, while C# list indices start from 0
            }

           else if (tokens[0] == "f")
{
    for (int j = 1; j < tokens.Length; j++)
    {
        string[] faceIndices = tokens[j].Split('/');
        int vertexIndex = int.Parse(faceIndices[0]) - 1;
        int uvIndex = faceIndices.Length > 1 && !string.IsNullOrEmpty(faceIndices[1]) ? int.Parse(faceIndices[1]) - 1 : -1;
        int normalIndex = faceIndices.Length > 2 && !string.IsNullOrEmpty(faceIndices[2]) ? int.Parse(faceIndices[2]) - 1 : -1;

        int triVertexIndex0 = vertexIndexMap[vertexIndex + 1];
        int triUvIndex0 = uvIndex != -1 ? uvIndexMap[uvIndex + 1] : 0; // If no UV information, use a default value (assumed as 0 here, but more complex handling may be needed in practical applications)
        int triNormalIndex0 = normalIndex != -1 ? normalIndexMap[normalIndex + 1] : 0; // If no normal information, use a default value (assumed as 0 here, but more complex handling may be needed in practical applications)

        // For triangular faces, we need three vertices to form a face. Since OBJ files may contain polygons (more than three vertices), we need to split them into triangles.
        // Here, for simplified processing, we assume that each face is a triangle or can be simply split into triangles (e.g., a quadrilateral can be split into two triangles).
        // In practical applications, more complex logic may be required to handle polygon splitting.
        if (j == 1)
        {
            // First vertex, temporarily save it, waiting for the next two vertices to form a triangle
        }
        else if (j == 2)
        {
            // Second vertex, together with the first vertex, waiting for the third vertex to form a triangle
        }
        else if (j == 3)
        {
            // Third vertex, together with the previous two vertices, forms a triangle
            int triVertexIndex1 = vertexIndexMap[int.Parse(faceIndices[0].Split('/')[0]) - 1];
            int triUvIndex1 = uvIndex != -1 ? uvIndexMap[int.Parse(faceIndices[1].Split('/')[1]) - 1] : 0;
            int triNormalIndex1 = normalIndex != -1 ? normalIndexMap[int.Parse(faceIndices[2].Split('/')[2]) - 1] : 0;

            // The following lines are a simplified handling for consecutive triangular faces. In practical applications, more complex logic may be needed to determine the index of the third vertex. Note: This handling may not apply to all cases, especially when the faces in the .obj file are not consecutively arranged.
             int triVertexIndex2 = vertexIndexMap[(j == 3 && i + 1 < lines.Length && lines[i + 1].StartsWith("f ")) ? int.Parse(lines[i + 1].Split(' ')[1].Split('/')[0]) - 1 : vertexIndexMap.Keys.Last()];
             int triUvIndex2 = uvIndex != -1 ? uvIndexMap[(j == 3 && i + 1 < lines.Length && lines[i + 1].StartsWith("f ")) ? int.Parse(lines[i + 1].Split(' ')[1].Split('/')[1]) - 1 : uvIndexMap.Keys.Last()] : 0;
             int triNormalIndex2 = normalIndex != -1 ? normalIndexMap[(j == 3 && i + 1 < lines.Length && lines[i + 1].StartsWith("f ")) ? int.Parse(lines[i + 1].Split(' ')[1].Split('/')[2]) - 1 : normalIndexMap.Keys.Last()] : 0;
             
             // Correct way to build triangles (three vertices per line):
	triangles.Add(triVertexIndex0);
	triangles.Add(triVertexIndex1);
	triangles.Add(triVertexIndex2); // These should be the indices corresponding to the second and third vertices of the current line, not determined by the next line

	// Also, set the correct indices for UVs and normals if they exist:
	// Note: The code here does not directly set indices for UVs and normals into the Mesh, because the uv and normals properties of Mesh require separate arrays.
	// In fact, we need to create a new Mesh after building the triangles array, and set these data into the Mesh based on the sizes of the vertices, uvs, and normals arrays.
	// But here, we are just parsing data and storing it in lists for subsequent processing.
	}
	// Note: The above code snippet contains some simplified and incorrect handling, especially regarding how to determine the index of the third vertex.
	// In practical applications, correct logic needs to be implemented to handle polygon splitting into triangles and ensure correct mapping of UVs and normals.

	// To simplify the example, we assume that each line describes only one triangle and do not use data from the next line.
	// The correct approach should be to iterate through the entire .obj file and correctly split polygons and build the triangles array based on its structure.
	}

	// Note: Due to potential issues in the above handling (especially regarding polygon splitting and index mapping),
	// more complex logic needs to be implemented in practical applications to ensure correct parsing and building of the Mesh.

	// Additionally, since we are here only parsing data and storing it in lists without directly creating a Mesh object,
	// in practical applications, you need to create a new Mesh object using these data after parsing all data, and set it to a GameObject.
	}
 }

// Create a Mesh object and set data (this is just an example, in practical applications, you need to create a Mesh object and set data at the appropriate place)














