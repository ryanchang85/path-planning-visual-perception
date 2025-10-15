using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ObstacleLoader
{
    public static List<Vector3> LoadObstacles(string filePath)
    {
        List<Vector3> obstacles = new List<Vector3>();

        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            string[] parts = line.Split(',');
            if (parts.Length >= 3)
            {
                float x = float.Parse(parts[0]);
                float y = float.Parse(parts[1]);
                float z = float.Parse(parts[2]);
                obstacles.Add(new Vector3(x, y, z));
            }
        }

        return obstacles;
    }
}