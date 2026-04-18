using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FPSDisplay : MonoBehaviour
{
    [Header("UI Reference")]
    public TMP_Text fpsText;
    public TMP_Text deviceInfoText;

    [Header("Settings")]
    public float updateInterval = 0.5f;

    private float timer = 0f;
    private int frameCount = 0;

    void Start()
    {

        if (deviceInfoText != null)
        {
            string info = $"<b>Device:</b> {SystemInfo.deviceName}\n" +
                          $"<b>Memory:</b> {SystemInfo.systemMemorySize} MB\n" +
                          $"<b>Platform:</b> {Application.platform}";

            deviceInfoText.text = info;


            Debug.Log($"DEVICE: {SystemInfo.deviceName} | RAM: {SystemInfo.systemMemorySize}MB | {Application.platform}");
        }
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        frameCount++;


        if (timer >= updateInterval)
        {
            float fps = frameCount / timer;

            if (fpsText != null)
                fpsText.text = Mathf.RoundToInt(fps) + " FPS";


            timer = 0f;
            frameCount = 0;
        }
    }
}