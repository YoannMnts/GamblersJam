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
    }
}
