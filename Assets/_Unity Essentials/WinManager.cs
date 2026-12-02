
using UnityEngine;
using TMPro;

public class WinManager : MonoBehaviour
{
    public TMP_Text counterText;
    public GameObject winPanel;

    void Start()
    {
        winPanel.SetActive(false);
    }

    void Update()
    {
        if (counterText.text.Trim().EndsWith(": 0"))
        {
            winPanel.SetActive(true);
        }
    }
}