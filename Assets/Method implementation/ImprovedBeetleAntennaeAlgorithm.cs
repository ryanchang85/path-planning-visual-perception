using UnityEngine;
using System.Collections.Generic;

public class ImprovedBeetleAntennaeAlgorithm : MonoBehaviour
{
    // 天牛个体类
    public class Beetle
    {
        public Vector3 position;  
        public Vector3 direction;  
        public float fitness;  

        public Beetle(Vector3 startPos, Vector3 startDir)
        {
            position = startPos;
            direction = startDir;
            fitness = float.MaxValue;  
        }
 
        public void UpdatePosition(float stepSize)
        {
            position += direction * stepSize;
        }
 
        public float CalculateFitness()
        {
            return position.y; // 仅为示例，实际应根据具体场景计算
        }
    }
 
    public int beetleCount = 10; 
    public float stepSize = 0.1f;  
    public int maxIterations = 1000;  
    public float antennaeLength = 1.0f; 
 
    private List<Beetle> beetles = new List<Beetle>();
 
    public Vector3 targetPosition;

    void Start()
    {
        for (int i = 0; i < beetleCount; i++)
        {
            Vector3 startPos = Random.insideUnitSphere * 100;  
            Vector3 startDir = Random.onUnitSphere;
            beetles.Add(new Beetle(startPos, startDir));
        }
 
        targetPosition = new Vector3(0, -100, 0);  
        RunAlgorithm();
    }

    void RunAlgorithm()
    {
        for (int iteration = 0; iteration < maxIterations; iteration++)
        {
            for (int i = 0; i < beetles.Count; i++)
            {
                Beetle beetle = beetles[i];
                Vector3 leftPos = beetle.position - beetle.direction * antennaeLength;
                Vector3 rightPos = beetle.position + beetle.direction * antennaeLength;
                float leftFitness = CalculateFitnessAt(leftPos);
                float rightFitness = CalculateFitnessAt(rightPos);

                if (leftFitness < rightFitness)
                {
                    beetle.direction = (leftPos - beetle.position).normalized;
                }
                else
                {
                    beetle.direction = (rightPos - beetle.position).normalized;
                }

                beetle.UpdatePosition(stepSize);
                beetle.fitness = beetle.CalculateFitness();
            }

            Beetle bestBeetle = beetles[0];
            for (int i = 1; i < beetles.Count; i++)
            {
                if (beetles[i].fitness < bestBeetle.fitness)
                {
                    bestBeetle = beetles[i];
                }
            }
            Debug.Log($"Iteration {iteration}: Best Fitness = {bestBeetle.fitness}, Position = {bestBeetle.position}");

            if (Vector3.Distance(bestBeetle.position, targetPosition) < 0.1f)
            {
                Debug.Log("Algorithm reached the target position!");
                break;
            }
        }
    }

    float CalculateFitnessAt(Vector3 position)
    {
        return position.y; // 仅为示例，实际应根据具体场景计算
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        foreach (Beetle beetle in beetles)
        {
            Gizmos.DrawSphere(beetle.position, 0.5f);  
        }

        Gizmos.color = Color.green;
        Gizmos.DrawSphere(targetPosition, 1.0f); 
    }
}
