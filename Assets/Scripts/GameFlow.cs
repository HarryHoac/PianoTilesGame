using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class GameFlow : MonoBehaviour
{
    [Header("Refs")]
    public RhythmGame rhythm;   // có thể để trống, script này tự gọi bằng SendMessage
    public ScoreManager score;

    [Header("UI Panels")]
    public GameObject menuPanel;
    public GameObject hudPanel;
    public GameObject pausePanel;
    public GameObject resultsPanel;

    [Header("Buttons (auto-find nếu để trống)")]
    public Button pauseButton;
    public Button resumeButton;
    public Button quitButton;
    public Button retryButton;
    public Button backButton;

    [Header("Menu Controls (optional)")]
    [SerializeField] private TMP_Dropdown songDropdown;

    void Awake()
    {
#if UNITY_2023_1_OR_NEWER
        if (Object.FindFirstObjectByType<EventSystem>() == null)
#else
        if (Object.FindObjectOfType<EventSystem>() == null)
#endif
        {
            var es = new GameObject("EventSystem", typeof(EventSystem));
            es.AddComponent<StandaloneInputModule>();
        }

        EnsurePanel(menuPanel, 0);
        EnsurePanel(hudPanel, 100);
        EnsurePanel(pausePanel, 200);
        EnsurePanel(resultsPanel, 300);

        if (!pauseButton && hudPanel) pauseButton = FindButtonContains(hudPanel.transform, "pause") ?? hudPanel.GetComponentInChildren<Button>(true);
        if (!resumeButton && pausePanel) resumeButton = FindButtonContains(pausePanel.transform, "resume") ?? pausePanel.GetComponentInChildren<Button>(true);
        if (!quitButton && pausePanel) quitButton = FindButtonContains(pausePanel.transform, "quit") ?? pausePanel.GetComponentInChildren<Button>(true);
        if (!retryButton && resultsPanel) retryButton = FindButtonContains(resultsPanel.transform, "retry") ?? resultsPanel.GetComponentInChildren<Button>(true);
        if (!backButton && resultsPanel) backButton = FindButtonContains(resultsPanel.transform, "back") ?? resultsPanel.GetComponentInChildren<Button>(true);

        if (pauseButton) { pauseButton.onClick.RemoveAllListeners(); pauseButton.onClick.AddListener(Pause); }
        if (resumeButton) { resumeButton.onClick.RemoveAllListeners(); resumeButton.onClick.AddListener(Resume); }
        if (quitButton) { quitButton.onClick.RemoveAllListeners(); quitButton.onClick.AddListener(OnBackToMenu); }
        if (retryButton) { retryButton.onClick.RemoveAllListeners(); retryButton.onClick.AddListener(OnRetry); }
        if (backButton) { backButton.onClick.RemoveAllListeners(); backButton.onClick.AddListener(OnBackToMenu); }
    }

    void Start()
    {
        SetPanels(menu: true, hud: false, pause: false, results: false);
        Time.timeScale = 1f;
        CloseAllDropdownsAndClearBlockers();
        // nếu RhythmGame có SetPaused thì gọi, không có cũng không sao
        rhythm?.gameObject.SendMessage("SetPaused", false, SendMessageOptions.DontRequireReceiver);
    }

    // ===== MENU / PLAY =====
    // GÁN hàm này cho PlayButton → OnClick
    public void OnPressPlay()
    {
        int idx = songDropdown ? songDropdown.value : 0;
        // gọi theo tên method nếu có; nếu không có thì bỏ qua (không crash)
        rhythm?.gameObject.SendMessage("StartSongFromDropdownIndex", idx, SendMessageOptions.DontRequireReceiver);

        ShowHUD();
        Time.timeScale = 1f;
        rhythm?.gameObject.SendMessage("SetPaused", false, SendMessageOptions.DontRequireReceiver);
        ClearSelection();
    }

    // ===== PUBLIC API =====
    public void Pause()
    {
        SetPanels(menu: false, hud: false, pause: true, results: false);
        Time.timeScale = 0f;
        rhythm?.gameObject.SendMessage("SetPaused", true, SendMessageOptions.DontRequireReceiver);
        Debug.Log("PAUSE clicked");
    }

    public void Resume()
    {
        SetPanels(menu: false, hud: true, pause: false, results: false);
        rhythm?.gameObject.SendMessage("SetPaused", false, SendMessageOptions.DontRequireReceiver);
        Time.timeScale = 1f;
    }

    public void OnSongFinishedShowResults()
    {
        SetPanels(menu: false, hud: false, pause: false, results: true);
        Time.timeScale = 1f;
    }

    public void OnRetry()
    {
        rhythm?.gameObject.SendMessage("RestartLastSong", SendMessageOptions.DontRequireReceiver);
        ShowHUD();
        Debug.Log("RETRY clicked");
    }

    public void OnBackToMenu()
    {
        // dừng gameplay nếu RhythmGame có method, không có cũng không crash
        rhythm?.gameObject.SendMessage("StopAndCleanup", SendMessageOptions.DontRequireReceiver);

        Time.timeScale = 1f;
        ShowMenu();
        CloseAllDropdownsAndClearBlockers();
        Debug.Log("BACK TO MENU clicked");
    }

    // ===== UI HELPERS =====
    public void ShowMenu()
    {
        SetPanels(menu: true, hud: false, pause: false, results: false);
        ClearSelection();
    }

    public void ShowHUD()
    {
        SetPanels(menu: false, hud: true, pause: false, results: false);
        ClearSelection();
    }

    void SetPanels(bool menu, bool hud, bool pause, bool results)
    {
        SetActive(menuPanel, menu);
        SetActive(hudPanel, hud);
        SetActive(pausePanel, pause);
        SetActive(resultsPanel, results);

        ToggleRaycasters(menuPanel, menu);
        ToggleRaycasters(hudPanel, hud);
        ToggleRaycasters(pausePanel, pause);
        ToggleRaycasters(resultsPanel, results);
    }

    void SetActive(GameObject go, bool on)
    {
        if (go && go.activeSelf != on) go.SetActive(on);
    }

    void ToggleRaycasters(GameObject root, bool on)
    {
        if (!root) return;
        foreach (var cg in root.GetComponentsInChildren<CanvasGroup>(true))
        { cg.blocksRaycasts = on; cg.interactable = on; }
        foreach (var gr in root.GetComponentsInChildren<GraphicRaycaster>(true))
            gr.enabled = on;
        foreach (var g in root.GetComponentsInChildren<Graphic>(true))
            g.raycastTarget = on; // bật lại khi mở panel
    }

    void EnsurePanel(GameObject panel, int sortOrder)
    {
        if (!panel) return;
        var canvas = panel.GetComponent<Canvas>() ?? panel.AddComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = sortOrder;
        if (!panel.GetComponent<GraphicRaycaster>()) panel.AddComponent<GraphicRaycaster>();
    }

    Button FindButtonContains(Transform root, string token)
    {
        if (!root) return null;
        token = token.ToLowerInvariant();
        foreach (var b in root.GetComponentsInChildren<Button>(true))
            if (b && b.name.ToLowerInvariant().Contains(token)) return b;
        return null;
    }

    void CloseAllDropdownsAndClearBlockers()
    {
#if UNITY_2023_1_OR_NEWER
        var dds = Object.FindObjectsByType<TMP_Dropdown>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var imgs = Object.FindObjectsByType<Image>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
        var dds  = Object.FindObjectsOfType<TMP_Dropdown>(true);
        var imgs = Object.FindObjectsOfType<Image>(true);
#endif
        foreach (var dd in dds) if (dd) dd.Hide();

        foreach (var img in imgs)
        {
            if (!img) continue;
            string n = img.gameObject.name;
            if (n.Contains("Blocker") || n.Contains("TMP Dropdown Blocker"))
                Destroy(img.gameObject);
        }
        ClearSelection();
    }

    void ClearSelection()
    {
        if (EventSystem.current) EventSystem.current.SetSelectedGameObject(null);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool pausedOpen = pausePanel && pausePanel.activeInHierarchy;
            if (pausedOpen) Resume(); else Pause();
        }
    }
}
