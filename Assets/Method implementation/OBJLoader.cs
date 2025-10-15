using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class OBJLoader
{
    public static Mesh LoadOBJMesh(string filePath)
    {
        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<int> triangles = new List<int>();

        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            string[] parts = line.Split(' ');
            if (parts.Length > 0)
            {
                switch (parts[0])
                {
                    case "v":
                        vertices.Add(new Vector3(float.Parse(parts[1]), float.Parse(parts[2]), float.Parse(parts[3])));
                        break;
                    case "vn":
                        normals.Add(new Vector3(float.Parse(parts[1]), float.Parse(parts[2]), float.Parse(parts[3])));
                        break;
                    case "f":
                        // The index in the OBJ file starts from 1, while the index in Unity starts from 0. Therefore, conversion is required
                        int index1 = int.Parse(parts[1].Split('/')[0]) - 1;
                        int index2 = int.Parse(parts[2].Split('/')[0]) - 1;
                        int index3 = int.Parse(parts[3].Split('/')[0]) - 1;

                        triangles.Add(index1);
                        triangles.Add(index2);
                        triangles.Add(index3);
                        break;
                }
            }
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.normals = normals.ToArray();
        mesh.triangles = triangles.ToArray();

        // Calculate and set the UV coordinates (if necessary)
        // ...

        // Set other attributes of the grid (such as material, etc.)
        // ...

        return mesh;
    }
}



