using UnityEngine;

public class ShowButtonsAfterTime : MonoBehaviour
{
    [SerializeField] private GameObject buttonGroup;
    void Update()
    {
        if (Input.anyKeyDown)
        {
            buttonGroup.SetActive(true);
        }
    }
}
