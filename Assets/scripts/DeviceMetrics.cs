
using UnityEngine;
using TMPro;

public class DeviceMetrics : MonoBehaviour
{
    public TMP_Text metricsText;

    private float timer;
    private int frames;
    private float fps;
    private float batteryTemperature = -1f;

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

            batteryTemperature = GetBatteryTemperature();

            if (metricsText != null)
            {
                metricsText.text =
                    "Device: " + SystemInfo.deviceModel + "\n" +
                    "Build: " + Application.version + "\n" +
                    "Resolution: " + Screen.width + " x " + Screen.height + "\n" +
                    "FPS: " + fps.ToString("F0") + "\n" +
                    "Frame Time: " + frameTime.ToString("F2") + " ms\n" +
                    "RAM: " + SystemInfo.systemMemorySize + " MB\n" +
                    "Battery: " +
                    (SystemInfo.batteryLevel >= 0
                        ? (SystemInfo.batteryLevel * 100f).ToString("F0") + "%"
                        : "Unavailable") + "\n" +
                    "Battery Temp: " +
                    (batteryTemperature >= 0
                        ? batteryTemperature.ToString("F1") + " °C"
                        : "Unavailable");
            }

            frames = 0;
            timer = 0f;
        }
    }

    float GetBatteryTemperature()
    {
        if (Application.platform != RuntimePlatform.Android)
            return -1f;

        try
        {
            using (AndroidJavaClass unityPlayer =
                new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity =
                unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaObject filter =
                new AndroidJavaObject(
                    "android.content.IntentFilter",
                    "android.intent.action.BATTERY_CHANGED"))
            using (AndroidJavaObject batteryIntent =
                activity.Call<AndroidJavaObject>(
                    "registerReceiver", null, filter))
            {
                int temperature = batteryIntent.Call<int>(
                    "getIntExtra", "temperature", -1);

                return temperature >= 0
                    ? temperature / 10f
                    : -1f;
            }
        }
        catch (System.Exception)
        {
            return -1f;
        }
    }
}
