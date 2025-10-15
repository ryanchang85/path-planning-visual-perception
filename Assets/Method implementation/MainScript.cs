using UnityEngine;
using System.Collections;

public class MainScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // Initialize the scene
        SceneLoader.LoadScene("path/to/your/scene");

        // Start the algorithm
        StartCoroutine(RunAlgorithm());
    }

    // Coroutine to run the algorithm
    IEnumerator RunAlgorithm()
    {
        // Wait for the scene to load
        yield return new WaitForSeconds(2.0f); // Adjust as needed

        // Create an instance of the path finder
        PathFinder pathFinder = new PathFinder();

        // Run the algorithm
        pathFinder.FindPath();
    }
}
