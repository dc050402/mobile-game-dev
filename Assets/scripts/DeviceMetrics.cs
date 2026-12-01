
using UnityEngine;
using TMPro;

public class DeviceMetrics : MonoBehaviour
{
    public TMP_Text metricsText;

    private float timer;
    private int frames;
    private float fps;

    void Start()
    {
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;

        if (timer >= 0.5f)
        {
            fps = frames / timer;
            float frameTime = 1000f / fps;

            if (metricsText != null)
            {
                metricsText.text =
                    "Device: " + SystemInfo.deviceModel + "\n" +
                    "OS: " + SystemInfo.operatingSystem + "\n" +
                    "Game Version: " + Application.version + "\n" +
                    "Build: " + Application.buildGUID + "\n" +
                    "Resolution: " + Screen.width + " x " + Screen.height + "\n" +
                    "Refresh Rate: " + Screen.currentResolution.refreshRateRatio.value.ToString("F0") + " Hz\n" +
                    "FPS: " + fps.ToString("F0") + "\n" +
                    "Frame Time: " + frameTime.ToString("F2") + " ms\n" +
                    "CPU: " + SystemInfo.processorType + "\n" +
                    "GPU: " + SystemInfo.graphicsDeviceName + "\n" +
                    "RAM: " + SystemInfo.systemMemorySize + " MB";
            }

            frames = 0;
            timer = 0f;
        }
    }
}
