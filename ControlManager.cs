using UnityEngine;
using System.Collections.Generic;

public class ControlManager : MonoBehaviour
{
    public static ControlManager Instance;

    public Dictionary<string, KeyCode> keys = new Dictionary<string, KeyCode>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadKeys();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void LoadKeys()
    {
        keys["Front"] = LoadKey("Front", KeyCode.W);
        keys["Back"] = LoadKey("Back", KeyCode.S);
        keys["Rotate_right"] = LoadKey("Rotate_right", KeyCode.D);
        keys["Rotate_left"] = LoadKey("Rotate_left", KeyCode.A);
        keys["Shoot"] = LoadKey("Shoot", KeyCode.Mouse1);
    }

    KeyCode LoadKey(string keyName, KeyCode defaultKey)
    {
        string savedKey = PlayerPrefs.GetString(keyName, defaultKey.ToString());
        return (KeyCode)System.Enum.Parse(typeof(KeyCode), savedKey);
    }

    public void SetKey(string action, KeyCode newKey)
    {
        keys[action] = newKey;
        PlayerPrefs.SetString(action, newKey.ToString());
        PlayerPrefs.Save();
    }
}
