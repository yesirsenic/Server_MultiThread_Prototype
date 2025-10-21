// StartupConfig.cs
using UnityEngine;

public class StartupConfig : MonoBehaviour
{
    void Awake()
    {
        Screen.fullScreenMode = FullScreenMode.Windowed;
        Screen.SetResolution(800, 800, false);
    }
}
