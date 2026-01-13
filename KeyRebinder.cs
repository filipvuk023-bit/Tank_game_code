using UnityEngine;
using UnityEngine.UI;

public class KeyRebinder : MonoBehaviour
{
    public string actionName;
    public Text buttonText;

    bool waitingForKey = false;

    void Start()
    {
        UpdateText();
    }

    public void StartRebind()
    {
        waitingForKey = true;
        buttonText.text = "Press any key...";
    }

    void OnGUI()
    {
        if (!waitingForKey) return;

        Event e = Event.current;
        if (e.isKey)
        {
            ControlManager.Instance.SetKey(actionName, e.keyCode);
            waitingForKey = false;
            UpdateText();
        }
    }

    void UpdateText()
    {
        KeyCode key = ControlManager.Instance.keys[actionName];
        buttonText.text = actionName + ": " + key.ToString();
    }
}