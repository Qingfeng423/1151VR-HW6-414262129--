using UnityEngine;
using UnityEngine.UI;

public class GameDirector : MonoBehaviour
{
    [Header("UI 元件（留空則自動在左上／右上建立）")]
    public Text scoreText;
    public Text timerText;
    public GameObject gameOverPanel; // 可選：時間到顯示的結束提示

    [Header("動態建立 UI 設定")]
    public bool autoCreateCornerUI = true;
    public float margin = 20f;
    public int fontSize = 28;
    public Color textColor = Color.white;

    [Header("遊戲時間設定")]
    public float timeRemaining = 60f;

    public int Score { get; private set; } = 0;
    public bool IsGameOver { get; private set; } = false;

    private Canvas _runtimeCanvas;

    void Awake()
    {
        if (autoCreateCornerUI && (scoreText == null || timerText == null))
        {
            EnsureCornerUI();
        }
    }

    void Start()
    {
        UpdateScoreUI();
        UpdateTimerUI();
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (IsGameOver) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            StopGame();
        }

        UpdateTimerUI();
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;
        Score += amount;
        UpdateScoreUI();
    }

    void StopGame()
    {
        IsGameOver = true;
        UpdateTimerUI();
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Debug.Log($"時間結束！最終分數：{Score}");
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {Score}";
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
            timerText.text = $"Time: {Mathf.CeilToInt(timeRemaining)}";
    }

    private void EnsureCornerUI()
    {
        GameObject canvasGO = new GameObject("RuntimeHUDCanvas");
        _runtimeCanvas = canvasGO.AddComponent<Canvas>();
        _runtimeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _runtimeCanvas.sortingOrder = 32767; // 避免被一般畫面元素遮住

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        canvasGO.AddComponent<GraphicRaycaster>();

        Font builtinFont = GetBuiltinFont();

        if (scoreText == null)
        {
            scoreText = CreateCornerText(
                canvasGO.transform,
                "ScoreText_TopLeft",
                builtinFont,
                isLeft: true,
                offsetX: margin,
                offsetY: -margin,
                align: TextAnchor.UpperLeft
            );
        }

        if (timerText == null)
        {
            timerText = CreateCornerText(
                canvasGO.transform,
                "TimerText_TopRight",
                builtinFont,
                isLeft: false,
                offsetX: -margin,
                offsetY: -margin,
                align: TextAnchor.UpperRight
            );
        }
    }

    private Text CreateCornerText(
        Transform parent,
        string objectName,
        Font font,
        bool isLeft,
        float offsetX,
        float offsetY,
        TextAnchor align)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(parent, false);

        Text txt = go.AddComponent<Text>();
        txt.font = font;
        txt.fontSize = fontSize;
        txt.color = textColor;
        txt.alignment = align;
        txt.raycastTarget = false;

        RectTransform rt = go.GetComponent<RectTransform>();
        Vector2 anchorAndPivot = isLeft ? new Vector2(0f, 1f) : new Vector2(1f, 1f);
        rt.anchorMin = anchorAndPivot;
        rt.anchorMax = anchorAndPivot;
        rt.pivot = anchorAndPivot;
        rt.anchoredPosition = new Vector2(offsetX, offsetY);
        rt.sizeDelta = new Vector2(360f, 60f);

        return txt;
    }

    private Font GetBuiltinFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        return font;
    }
}