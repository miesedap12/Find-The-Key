using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Menu, Playing, Paused, Won, Lost }

/// <summary>
/// Mengatur alur game: menu, timer, pause, menang, kalah, restart, rekor waktu.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    /// <summary>True jika game sedang berjalan (atau belum ada GameManager di scene).</summary>
    public static bool IsPlaying => Instance == null || Instance.State == GameState.Playing;

    // Setelah "Ulangi" kita langsung main tanpa melewati menu utama lagi.
    private static bool skipMenuOnce;

    [Header("Pengaturan")]
    [SerializeField, Min(30f)] private float timeLimit = 420f; // detik

    public GameState State { get; private set; } = GameState.Menu;
    public float TimeRemaining { get; private set; }
    public float TimeLimit => timeLimit;
    public float ElapsedTime => timeLimit - TimeRemaining;

    public event Action<GameState> StateChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        TimeRemaining = timeLimit;
        GameSettings.ApplyVolume();
        AudioFX.CreateAmbient(gameObject);
    }

    private void Start()
    {
        if (Instance != this) return;
        ApplyState(skipMenuOnce ? GameState.Playing : GameState.Menu);
        skipMenuOnce = false;
        RefreshTimer();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }

    private void Update()
    {
        if (Instance != this) return;

        if (State == GameState.Menu && InputHelper.SubmitPressed)
        {
            StartGame();
            return;
        }

        if (InputHelper.PausePressed)
        {
            if (State == GameState.Playing) PauseGame();
            else if (State == GameState.Paused) ResumeGame();
        }

        if ((State == GameState.Won || State == GameState.Lost) && InputHelper.RestartPressed)
            RestartGame();

        if (State != GameState.Playing) return;

        TimeRemaining -= Time.deltaTime;
        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            RefreshTimer();
            LoseGame();
            return;
        }
        RefreshTimer();
    }

    // ---------- Aksi publik (dipanggil script lain & tombol UI) ----------

    public void StartGame()
    {
        if (State != GameState.Menu) return;
        ApplyState(GameState.Playing);
    }

    public void WinGame()
    {
        if (State != GameState.Playing) return;

        float escape = ElapsedTime;
        float best = GameSettings.BestTime;
        bool record = best <= 0f || escape < best;
        if (record) GameSettings.BestTime = escape;

        string info = $"Waktu kabur: {Format(escape)}   |   Sisa waktu: {Format(TimeRemaining)}\n" +
                      (record ? "REKOR BARU!" : $"Rekor terbaik: {Format(best)}");
        AudioFX.Play2D("win", 0.9f);
        ApplyState(GameState.Won, info);
    }

    public void LoseGame()
    {
        if (State != GameState.Playing) return;
        AudioFX.Play2D("lose", 0.9f);
        ApplyState(GameState.Lost);
    }

    public void PauseGame()
    {
        if (State != GameState.Playing) return;
        ApplyState(GameState.Paused);
    }

    public void ResumeGame()
    {
        if (State != GameState.Paused) return;
        ApplyState(GameState.Playing);
    }

    public void RestartGame()
    {
        skipMenuOnce = true;
        ReloadScene();
    }

    public void BackToMenu()
    {
        skipMenuOnce = false;
        ReloadScene();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    /// <summary>Mengurangi sisa waktu (dipakai sebagai harga petunjuk).</summary>
    public void AddTimePenalty(float seconds)
    {
        TimeRemaining = Mathf.Max(1f, TimeRemaining - seconds);
        RefreshTimer();
    }

    // ---------- Internal ----------

    private static void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ApplyState(GameState newState, string info = "")
    {
        State = newState;
        bool playing = newState == GameState.Playing;

        Time.timeScale = playing ? 1f : 0f;
        Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !playing;

        if (UIManager.Instance != null)
            UIManager.Instance.ShowState(newState, info);

        StateChanged?.Invoke(newState);
    }

    private void RefreshTimer()
    {
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateTimer(TimeRemaining);
    }

    private static string Format(float seconds)
    {
        int total = Mathf.CeilToInt(Mathf.Max(0f, seconds));
        return $"{total / 60:00}:{total % 60:00}";
    }
}
