using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mengatur semua tampilan: HUD (timer, kunci, misi, kompas, ruangan, petunjuk)
/// dan panel Menu / Pause / Menang / Kalah.
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    [SerializeField] private GameObject hudRoot;
    [SerializeField] private GameObject crosshair;
    [SerializeField] private Text timerText;
    [SerializeField] private Text keyStatusText;
    [SerializeField] private Text promptText;
    [SerializeField] private Text messageText;
    [SerializeField] private Text objectiveText;
    [SerializeField] private Text roomText;
    [SerializeField] private GameObject compassRoot;
    [SerializeField] private RectTransform compassArrow;
    [SerializeField] private Text compassText;

    [Header("Panel")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private Text winInfoText;

    private PlayerInventory inventory;
    private Coroutine messageRoutine;
    private bool welcomed;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        inventory = FindAnyObjectByType<PlayerInventory>();
        if (inventory != null) inventory.KeyChanged += OnKeyChanged;

        SetKeyStatus(false);
        SetPrompt(null);
        if (messageText != null) messageText.text = "";
        if (compassRoot != null) compassRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        if (inventory != null) inventory.KeyChanged -= OnKeyChanged;
        if (Instance == this) Instance = null;
    }

    // ---------- HUD ----------

    public void UpdateTimer(float seconds)
    {
        if (timerText == null) return;
        int total = Mathf.CeilToInt(Mathf.Max(0f, seconds));
        timerText.text = $"WAKTU {total / 60:00}:{total % 60:00}";
        timerText.color = seconds <= 30f ? new Color(1f, 0.35f, 0.3f) : Color.white;
    }

    public void SetPrompt(string text)
    {
        if (promptText == null) return;
        promptText.text = string.IsNullOrEmpty(text) ? "" : text;
    }

    public void SetObjective(string text)
    {
        if (objectiveText != null) objectiveText.text = text;
    }

    public void SetRoom(string text)
    {
        if (roomText != null) roomText.text = text;
    }

    public void SetCompass(bool visible, float angle, string label)
    {
        if (compassRoot == null) return;
        if (compassRoot.activeSelf != visible) compassRoot.SetActive(visible);
        if (!visible) return;
        if (compassArrow != null) compassArrow.localRotation = Quaternion.Euler(0f, 0f, -angle);
        if (compassText != null) compassText.text = label;
    }

    public void ShowMessage(string text, float duration = 3f)
    {
        if (messageText == null) return;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(MessageRoutine(text, duration));
    }

    private IEnumerator MessageRoutine(string text, float duration)
    {
        messageText.text = text;
        yield return new WaitForSecondsRealtime(duration);
        messageText.text = "";
        messageRoutine = null;
    }

    private void OnKeyChanged(bool hasKey) => SetKeyStatus(hasKey);

    private void SetKeyStatus(bool hasKey)
    {
        if (keyStatusText == null) return;
        keyStatusText.text = hasKey ? "KUNCI: DIDAPAT" : "KUNCI: BELUM";
        keyStatusText.color = hasKey ? new Color(1f, 0.85f, 0.2f) : Color.white;
    }

    // ---------- Panel ----------

    public void ShowState(GameState state, string info)
    {
        bool playing = state == GameState.Playing;

        if (hudRoot != null) hudRoot.SetActive(playing || state == GameState.Paused);
        if (crosshair != null) crosshair.SetActive(playing);
        if (!playing) SetPrompt(null);

        if (menuPanel != null) menuPanel.SetActive(state == GameState.Menu);
        if (pausePanel != null) pausePanel.SetActive(state == GameState.Paused);
        if (winPanel != null) winPanel.SetActive(state == GameState.Won);
        if (losePanel != null) losePanel.SetActive(state == GameState.Lost);

        if (state == GameState.Won && winInfoText != null) winInfoText.text = info;

        if (playing && !welcomed)
        {
            welcomed = true;
            ShowMessage("Kamu terkunci di dalam rumah! Cari kunci yang tersembunyi, lalu kabur lewat PINTU MERAH.", 6f);
        }
    }
}
