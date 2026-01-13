using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager instance;

    [Tooltip("Enemies to defeat to finish the level")]
    public List<GameObject> enemies = new List<GameObject>();

    bool levelEnding = false;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    }

    public void EnemyKilled(GameObject enemy)
    {
        if (levelEnding) return;

        if (enemies.Contains(enemy))
        {
            enemies.Remove(enemy);
        }

        Debug.Log("Enemies remaining: " + enemies.Count);

        if (enemies.Count == 0)
        {
            levelEnding = true;
            LoadNextScene();
        }
    }

    void LoadNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 3;

        if (nextIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("Last level reached.");
            return;
        }

        SceneManager.LoadScene(nextIndex);
    }
}