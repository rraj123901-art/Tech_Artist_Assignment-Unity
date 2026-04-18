using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public enum GameState
{
    MainMenu,
    Playing,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject mainMenu;
    public GameObject gameUI;
    public GameObject gameOverUI;
    public TMP_Text distanceText;
    public TMP_Text collectibleText;

    [Header("Game")]
    public GameState currentState;

    [Header("Distance Settings")]
    [SerializeField] private float distanceMultiplier = 1f;

    [Header("Sky FX")]
    [SerializeField] private float effectDuration = 0.15f;
    [SerializeField] private Color collisionSkyColor = new Color(0.8f, 0.1f, 0.1f, 1f);
    [SerializeField] private Color collectibleSkyColor = new Color(1f, 0.85f, 0.3f, 1f);

    private Material skyMaterial;
    private Color originalSkyColor;
    private Color originalEquatorColor;
    private Color originalGroundColor;

    private Coroutine skyRoutine;

    private float distance;
    private int collectibles;
    private int lastDistance = -1;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        skyMaterial = RenderSettings.skybox;

        if (skyMaterial != null)
        {
            if (skyMaterial.HasProperty("_SkyColor"))
                originalSkyColor = skyMaterial.GetColor("_SkyColor");

            if (skyMaterial.HasProperty("_EquatorColor"))
                originalEquatorColor = skyMaterial.GetColor("_EquatorColor");

            if (skyMaterial.HasProperty("_GroundColor"))
                originalGroundColor = skyMaterial.GetColor("_GroundColor");
        }
    }

    void Start()
    {
        Time.timeScale = 1f;

        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        SetState(GameState.MainMenu);
    }

    void Update()
    {
        if (currentState == GameState.Playing)
            UpdateDistance();
    }

    public void SetState(GameState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case GameState.MainMenu:
                mainMenu.SetActive(true);
                gameUI.SetActive(false);
                if (gameOverUI) gameOverUI.SetActive(false);
                RestoreSky();
                break;

            case GameState.Playing:
                mainMenu.SetActive(false);
                gameUI.SetActive(true);
                if (gameOverUI) gameOverUI.SetActive(false);
                StartGame();
                break;

            case GameState.GameOver:
                mainMenu.SetActive(false);
                gameUI.SetActive(false);
                if (gameOverUI) gameOverUI.SetActive(true);

                TriggerCollisionSky();
                Time.timeScale = 0f;
                break;
        }
    }

    public void OnPlayButton()
    {
        SetState(GameState.Playing);
    }

    void StartGame()
    {
        distance = 0f;
        collectibles = 0;
        lastDistance = -1;

        UpdateDistanceUI();

        if (collectibleText != null)
            collectibleText.SetText("0");
    }

    void UpdateDistance()
    {
        distance += Time.deltaTime * distanceMultiplier;
        UpdateDistanceUI();
    }

    void UpdateDistanceUI()
    {
        if (distanceText != null)
        {
            int floorDist = Mathf.FloorToInt(distance);
            if (floorDist != lastDistance)
            {
                distanceText.SetText("{0} m", floorDist);
                lastDistance = floorDist;
            }
        }
    }

    public void AddCollectible(int amount)
    {
        if (currentState != GameState.Playing) return;

        collectibles += amount;

        if (collectibleText != null)
        {
            collectibleText.SetText("{0}", collectibles);
        }

        TriggerCollectibleSky();
    }

    public void TriggerCollisionSky()
    {
        StartSkyEffect(collisionSkyColor);
    }

    public void TriggerCollectibleSky()
    {
        StartSkyEffect(collectibleSkyColor);
    }

    private void StartSkyEffect(Color targetColor)
    {
        if (skyMaterial == null || !skyMaterial.HasProperty("_SkyColor")) return;

        if (skyRoutine != null)
            StopCoroutine(skyRoutine);

        skyRoutine = StartCoroutine(SkyFlashRoutine(targetColor));
    }

    private IEnumerator SkyFlashRoutine(Color flashColor)
    {
        skyMaterial.SetColor("_SkyColor", flashColor);

        if (skyMaterial.HasProperty("_EquatorColor"))
            skyMaterial.SetColor("_EquatorColor", originalEquatorColor);

        if (skyMaterial.HasProperty("_GroundColor"))
            skyMaterial.SetColor("_GroundColor", originalGroundColor);

        yield return new WaitForSecondsRealtime(effectDuration);

        float t = 0f;
        float duration = 0.15f;

        Color startColor = skyMaterial.GetColor("_SkyColor");

        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float lerp = t / duration;

            skyMaterial.SetColor("_SkyColor",
                Color.Lerp(startColor, originalSkyColor, lerp));

            yield return null;
        }

        skyMaterial.SetColor("_SkyColor", originalSkyColor);
    }

    private void RestoreSky()
    {
        if (skyMaterial == null) return;

        if (skyMaterial.HasProperty("_SkyColor"))
            skyMaterial.SetColor("_SkyColor", originalSkyColor);

        if (skyMaterial.HasProperty("_EquatorColor"))
            skyMaterial.SetColor("_EquatorColor", originalEquatorColor);

        if (skyMaterial.HasProperty("_GroundColor"))
            skyMaterial.SetColor("_GroundColor", originalGroundColor);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}