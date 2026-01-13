using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void US()
    {
        SceneManager.LoadSceneAsync(2);
    }

    // Update is called once per frame
    public void Germany()
    {
        SceneManager.LoadSceneAsync(3);
    }

    public void Soviet()
    {
        SceneManager.LoadSceneAsync(4);
    }
}
