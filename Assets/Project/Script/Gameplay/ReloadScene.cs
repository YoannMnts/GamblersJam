using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Gameplay
{
    public class ReloadScene : MonoBehaviour
    {
        public void LoadSceneByName(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public void LoadSceneByIndex(int buildIndex)
        {
            SceneManager.LoadScene(buildIndex);
        }
    }
}
