
using UnityEngine;
using TMPro;

public class DebugConsole : MonoBehaviour
{
    public TextMeshProUGUI UIOutput;

    private void Awake()
    {
        Application.logMessageReceived += OnLogMessageReceived;
    }
    void OnLogMessageReceived(string logString, string stackTrace, LogType type)
    {
        UIOutput.text+= "[" + type.ToString() + "]: " + logString +System.Environment.NewLine ;
    }
}
