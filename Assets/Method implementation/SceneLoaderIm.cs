using UnityEngine;
using System.Collections;

public class SceneLoaderIm : MonoBehaviour
{
    // Path to the large-scale 3D scene file
    public string scenePath;

    // Load the scene asynchronously
    public void LoadScene()
    {
        StartCoroutine(LoadSceneAsync(scenePath));
    }

    // Coroutine to load the scene
    private IEnumerator LoadSceneAsync(string path)
    {
        // Start loading the scene asynchronously
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(path, LoadSceneMode.Additive);

        // Wait until the scene is fully loaded
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}
