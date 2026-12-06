
using UnityEngine;
using TMPro;

public class DeviceMetrics : MonoBehaviour
{
    public TMP_Text metricsText;

    void Start()
    {
        if (metricsText == null)
            return;

        metricsText.text =
            "Game: Driftwake \n" +
            "Version: " + Application.version + "\n" +
            "Device: " + SystemInfo.deviceModel + "\n" +
            "Platform: " + SystemInfo.operatingSystem + "\n" +
            "Resolution: " + Screen.width + " x " + Screen.height + "\n" +
            "RAM: " + SystemInfo.systemMemorySize + " MB\n" +
            "Unity: " + Application.unityVersion;
    }
}
