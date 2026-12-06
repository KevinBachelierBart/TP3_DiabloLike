using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public void ChangeTheScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
