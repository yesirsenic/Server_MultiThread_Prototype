// UIManager.cs
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Concurrent;

public class UIManager : MonoBehaviour
{
    public Text serverLog;
    public Text clientLog;
    public static ConcurrentQueue<string> logQueue = new ConcurrentQueue<string>();

    void Update()
    {
        while (logQueue.TryDequeue(out string msg))
        {
            serverLog.text += msg + "\n";
        }
    }

    public static void Log(string message)
    {
        logQueue.Enqueue(message);
    }
}