using System.Collections.Generic;
using UnityEngine;

public class Ant : MonoBehaviour
{
    public List<Vector3> path = new List<Vector3>();
    public Vector3 currentPosition;
    public float speed = 1.0f;
    public int id;
    public PheromoneGrid pheromoneGrid;

    public Ant(int id, PheromoneGrid pheromoneGrid, Vector3 startPosition)
    {
        this.id = id;
        this.pheromoneGrid = pheromoneGrid;
        this.currentPosition = startPosition;
    }

    public void MoveToNextPosition(Vector3 nextPosition)
    {
        transform.position = Vector3.MoveTowards(transform.position, nextPosition, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, nextPosition) < 0.1f)
        {
            currentPosition = nextPosition;
        }
    }

    public Vector3 ChooseNextPosition()
    {
        // Placeholder for the actual decision-making process
        return Vector3.zero; // Return a dummy position for now
    }
}
