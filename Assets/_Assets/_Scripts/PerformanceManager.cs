using UnityEngine;

public class PerformanceManager : MonoBehaviour
{
    [Header("FPS Settings")]
    [SerializeField] private bool unlockFPS = true;
    [SerializeField] private int targetFPS = 120;        // Explicit 120 for Pixel 9a / 120 Hz devices
    [SerializeField] private float checkInterval = 1f;

    [Header("Dynamic Scaling")]
    [SerializeField] private float lowFPSThreshold = 25f;
    [SerializeField] private float highFPSThreshold = 50f;
    [SerializeField] private float minRenderScale = 0.6f;
    [SerializeField] private float maxRenderScale = 1f;
    [SerializeField] private float scaleStep = 0.1f;

    private float timer;
    private int frameCount;
    private float currentFPS;
    private float currentScale = 1f;

    private void Awake()
    {
        // IMPORTANT: Set as early as possible
        if (unlockFPS)
        {
            Application.targetFrameRate = targetFPS;
        }
        else
        {
            Application.targetFrameRate = 60;
        }

        QualitySettings.vSyncCount = 0;   // Critical for mobile

        currentScale = maxRenderScale;
        ApplyRenderScale(currentScale);
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        frameCount++;

        if (timer >= checkInterval)
        {
            currentFPS = frameCount / timer;
            AdjustPerformance(currentFPS);
            timer = 0f;
            frameCount = 0;
        }
    }

    void AdjustPerformance(float fps)
    {
        // LOW FPS ? reduce load
        if (fps < lowFPSThreshold)
        {
            currentScale -= scaleStep;
            currentScale = Mathf.Clamp(currentScale, minRenderScale, maxRenderScale);
            ApplyRenderScale(currentScale);

            if (QualitySettings.GetQualityLevel() > 0)
                QualitySettings.DecreaseLevel();
        }
        // HIGH FPS ? increase quality
        else if (fps > highFPSThreshold)
        {
            currentScale += scaleStep;
            currentScale = Mathf.Clamp(currentScale, minRenderScale, maxRenderScale);
            ApplyRenderScale(currentScale);

            if (QualitySettings.GetQualityLevel() < QualitySettings.names.Length - 1)
                QualitySettings.IncreaseLevel();
        }
    }

    void ApplyRenderScale(float scale)
    {
        var asset = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline
            as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;

        if (asset != null)
        {
            asset.renderScale = scale;
        }
    }
}