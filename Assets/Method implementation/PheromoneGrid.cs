using UnityEngine;

public class PheromoneGrid : MonoBehaviour
{
    // Properties for the pheromone grid
    public float[,] pheromoneLevels;
    public float pheromoneDecayRate = 0.1f;
    public float pheromoneEvaporationRate = 0.01f;

    // Constructor
    public PheromoneGrid(int width, int height)
    {
        pheromoneLevels = new float[width, height];
        InitializePheromoneGrid();
    }

    // Method to initialize the pheromone grid
    public void InitializePheromoneGrid()
    {
        for (int x = 0; x < pheromoneLevels.GetLength(0); x++)
        {
            for (int y = 0; y < pheromoneLevels.GetLength(1); y++)
            {
                pheromoneLevels[x, y] = 0.0f;
            }
        }
    }

    // Method to update pheromone levels
    public void UpdatePheromoneLevels()
    {
        for (int x = 0; x < pheromoneLevels.GetLength(0); x++)
        {
            for (int y = 0; y < pheromoneLevels.GetLength(1); y++)
            {
                pheromoneLevels[x, y] -= pheromoneDecayRate * Time.deltaTime;
                if (pheromoneLevels[x, y] < 0.0f)
                {
                    pheromoneLevels[x, y] = 0.0f;
                }
            }
        }

        // Evaporate pheromones globally
        float globalPheromoneLevel = 0.0f;
        for (int x = 0; x < pheromoneLevels.GetLength(0); x++)
        {
            for (int y = 0; y < pheromoneLevels.GetLength(1); y++)
            {
                globalPheromoneLevel += pheromoneLevels[x, y];
            }
        }

        float evaporationFactor = pheromoneEvaporationRate * globalPheromoneLevel / (pheromoneLevels.GetLength(0) * pheromoneLevels.GetLength(1));
        for (int x = 0; x < pheromoneLevels.GetLength(0); x++)
        {
            for (int y = 0; y < pheromoneLevels.GetLength(1); y++)
            {
                pheromoneLevels[x, y] -= evaporationFactor;
                if (pheromoneLevels[x, y] < 0.0f)
                {
                    pheromoneLevels[x, y] = 0.0f;
                }
            }
        }
    }

    // Method to deposit pheromones at a specific position
    public void DepositPheromones(int x, int y, float amount)
    {
        if (x >= 0 && x < pheromoneLevels.GetLength(0) && y >= 0 && y < pheromoneLevels.GetLength(1))
        {
            pheromoneLevels[x, y] += amount;
        }
    }
}
