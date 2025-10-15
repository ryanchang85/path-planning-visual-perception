using UnityEngine;
using UnityEngine.SceneManagement;

namespace SceneLoader
{
    // Class for loading scenes
    public class SceneLoader : MonoBehaviour
    {
        // Load a specific scene by name
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
