using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

/// <summary>Membangun Canvas: HUD, menu utama, pause, menang, dan kalah.</summary>
public static partial class GameSceneBuilder
{
    private static Font UIFont => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    private static readonly Color Gold3 = new Color(1f, 0.82f, 0.25f);

    private static void BuildUI()
    {
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        InputSystemUIInputModule module = es.AddComponent<InputSystemUIInputModule>();
        module.AssignDefaultActions();
#else
        es.AddComponent<StandaloneInputModule>();
#endif

        GameObject canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        UIManager ui = canvasGO.AddComponent<UIManager>();
        Transform root = canvasGO.transform;

        // ================= HUD =================
        RectTransform hud = NewRect("HUD", root);
        Stretch(hud);

        Text timer = NewText(hud, "TimerText", "WAKTU 07:00", 46, TextAnchor.UpperCenter, Color.white,
            new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(600f, 70f));
        Text keyStatus = NewText(hud, "KeyStatusText", "KUNCI: BELUM", 32, TextAnchor.UpperLeft, Color.white,
            new Vector2(0f, 1f), new Vector2(30f, -30f), new Vector2(600f, 50f));
        Text objective = NewText(hud, "ObjectiveText", "", 28, TextAnchor.UpperLeft, new Color(0.8f, 0.95f, 1f),
            new Vector2(0f, 1f), new Vector2(30f, -80f), new Vector2(1200f, 50f));
        Text room = NewText(hud, "RoomText", "", 26, TextAnchor.UpperLeft, new Color(1f, 0.9f, 0.6f),
            new Vector2(0f, 1f), new Vector2(30f, -122f), new Vector2(700f, 50f));
        Text prompt = NewText(hud, "PromptText", "", 40, TextAnchor.MiddleCenter, Gold3,
            new Vector2(0.5f, 0f), new Vector2(0f, 170f), new Vector2(1100f, 70f));
        Text message = NewText(hud, "MessageText", "", 36, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 270f), new Vector2(1500f, 130f));
        NewText(hud, "ControlsHint", "[E] Interaksi    [F] Senter    [H] Petunjuk (-30 dtk)    [Shift] Lari    [Esc] Pause",
            22, TextAnchor.LowerLeft, new Color(1f, 1f, 1f, 0.75f),
            new Vector2(0f, 0f), new Vector2(30f, 20f), new Vector2(1300f, 40f));

        RectTransform cross = NewRect("Crosshair", hud);
        cross.anchorMin = cross.anchorMax = cross.pivot = new Vector2(0.5f, 0.5f);
        cross.sizeDelta = new Vector2(8f, 8f);
        Image crossImg = cross.gameObject.AddComponent<Image>();
        crossImg.color = new Color(1f, 1f, 1f, 0.85f);
        crossImg.raycastTarget = false;

        // Kompas ke pintu keluar
        RectTransform compass = NewRect("Compass", hud);
        compass.anchorMin = compass.anchorMax = compass.pivot = new Vector2(0.5f, 1f);
        compass.anchoredPosition = new Vector2(0f, -110f);
        compass.sizeDelta = new Vector2(600f, 150f);
        Text arrow = NewText(compass, "Arrow", "▲", 70, TextAnchor.MiddleCenter, new Color(1f, 0.35f, 0.3f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(90f, 90f));
        Text compassText = NewText(compass, "CompassText", "", 28, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0f, -50f), new Vector2(600f, 40f));
        compass.gameObject.SetActive(false);

        // ================= Menu utama =================
        GameObject menu = NewPanel(root, "MenuPanel", new Color(0.04f, 0.07f, 0.16f, 0.95f));
        NewText(menu.transform, "Title", "FIND THE KEY", 130, TextAnchor.MiddleCenter, Gold3,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 330f), new Vector2(1500f, 170f));
        NewText(menu.transform, "Subtitle", "Kamu terkunci di dalam rumah. Temukan kuncinya dan kabur sebelum waktu habis!", 34,
            TextAnchor.MiddleCenter, new Color(0.85f, 0.92f, 1f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, 235f), new Vector2(1500f, 60f));
        NewButton(menu.transform, "StartButton", "MULAI GAME", new Vector2(0f, 120f), new Color(0.2f, 0.65f, 0.35f), gameManager.StartGame);
        NewSlider(menu.transform, "SensSlider", "Sensitivitas Mouse", new Vector2(0f, 10f), 0.5f, 6f, SettingSlider.Kind.Sensitivity);
        NewSlider(menu.transform, "VolSlider", "Volume Suara", new Vector2(0f, -60f), 0f, 1f, SettingSlider.Kind.Volume);
        NewText(menu.transform, "Controls",
            "WASD = Jalan     Mouse = Lihat     Shift = Lari     Spasi = Lompat\n" +
            "E = Buka / Ambil     F = Senter     H = Petunjuk (-30 detik)     Esc = Pause\n\n" +
            "Kunci tersembunyi di salah satu lemari, laci, atau meja.\nSetelah dapat, kabur lewat PINTU MERAH!",
            28, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0f, -240f), new Vector2(1500f, 280f));
        NewButton(menu.transform, "QuitButton", "KELUAR", new Vector2(0f, -430f), new Color(0.75f, 0.28f, 0.28f), gameManager.QuitGame);

        // ================= Pause =================
        GameObject pause = NewPanel(root, "PausePanel", new Color(0f, 0f, 0.05f, 0.82f));
        NewText(pause.transform, "Title", "PAUSE", 100, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), new Vector2(1000f, 140f));
        NewButton(pause.transform, "ResumeButton", "LANJUTKAN", new Vector2(0f, 170f), new Color(0.2f, 0.65f, 0.35f), gameManager.ResumeGame);
        NewButton(pause.transform, "RestartButton", "ULANGI", new Vector2(0f, 80f), new Color(0.15f, 0.5f, 0.85f), gameManager.RestartGame);
        NewButton(pause.transform, "MenuButton", "MENU UTAMA", new Vector2(0f, -10f), new Color(0.15f, 0.5f, 0.85f), gameManager.BackToMenu);
        NewButton(pause.transform, "QuitButton", "KELUAR", new Vector2(0f, -100f), new Color(0.75f, 0.28f, 0.28f), gameManager.QuitGame);
        NewSlider(pause.transform, "SensSlider", "Sensitivitas Mouse", new Vector2(0f, -210f), 0.5f, 6f, SettingSlider.Kind.Sensitivity);
        NewSlider(pause.transform, "VolSlider", "Volume Suara", new Vector2(0f, -280f), 0f, 1f, SettingSlider.Kind.Volume);

        // ================= Menang =================
        GameObject win = NewPanel(root, "WinPanel", new Color(0f, 0.12f, 0.04f, 0.88f));
        NewText(win.transform, "Title", "KAMU BERHASIL KABUR!", 96, TextAnchor.MiddleCenter, new Color(0.45f, 1f, 0.55f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, 230f), new Vector2(1700f, 140f));
        Text winInfo = NewText(win.transform, "InfoText", "", 40, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 80f), new Vector2(1500f, 180f));
        NewButton(win.transform, "PlayAgainButton", "MAIN LAGI", new Vector2(0f, -90f), new Color(0.2f, 0.65f, 0.35f), gameManager.RestartGame);
        NewButton(win.transform, "MenuButton", "MENU UTAMA", new Vector2(0f, -180f), new Color(0.15f, 0.5f, 0.85f), gameManager.BackToMenu);
        NewButton(win.transform, "QuitButton", "KELUAR", new Vector2(0f, -270f), new Color(0.75f, 0.28f, 0.28f), gameManager.QuitGame);

        // ================= Kalah =================
        GameObject lose = NewPanel(root, "LosePanel", new Color(0.14f, 0f, 0f, 0.88f));
        NewText(lose.transform, "Title", "WAKTU HABIS!", 100, TextAnchor.MiddleCenter, new Color(1f, 0.4f, 0.35f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, 230f), new Vector2(1400f, 140f));
        NewText(lose.transform, "InfoText", "Kamu gagal kabur tepat waktu.\nCoba lagi, kunci akan disembunyikan di tempat lain!", 38,
            TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), new Vector2(1500f, 140f));
        NewButton(lose.transform, "RetryButton", "COBA LAGI", new Vector2(0f, -90f), new Color(0.2f, 0.65f, 0.35f), gameManager.RestartGame);
        NewButton(lose.transform, "MenuButton", "MENU UTAMA", new Vector2(0f, -180f), new Color(0.15f, 0.5f, 0.85f), gameManager.BackToMenu);
        NewButton(lose.transform, "QuitButton", "KELUAR", new Vector2(0f, -270f), new Color(0.75f, 0.28f, 0.28f), gameManager.QuitGame);

        menu.SetActive(false);
        pause.SetActive(false);
        win.SetActive(false);
        lose.SetActive(false);

        // ================= Hubungkan ke UIManager =================
        SetRef(ui, "hudRoot", hud.gameObject);
        SetRef(ui, "crosshair", cross.gameObject);
        SetRef(ui, "timerText", timer);
        SetRef(ui, "keyStatusText", keyStatus);
        SetRef(ui, "promptText", prompt);
        SetRef(ui, "messageText", message);
        SetRef(ui, "objectiveText", objective);
        SetRef(ui, "roomText", room);
        SetRef(ui, "compassRoot", compass.gameObject);
        SetRef(ui, "compassArrow", arrow.rectTransform);
        SetRef(ui, "compassText", compassText);
        SetRef(ui, "menuPanel", menu);
        SetRef(ui, "pausePanel", pause);
        SetRef(ui, "winPanel", win);
        SetRef(ui, "losePanel", lose);
        SetRef(ui, "winInfoText", winInfo);
    }

    // ===================================================================
    //  Helper UI
    // ===================================================================

    private static RectTransform NewRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static Text NewText(Transform parent, string name, string content, int size, TextAnchor align,
        Color color, Vector2 anchor, Vector2 pos, Vector2 dim)
    {
        RectTransform rt = NewRect(name, parent);
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = dim;

        Text t = rt.gameObject.AddComponent<Text>();
        t.font = UIFont;
        t.text = content;
        t.fontSize = size;
        t.alignment = align;
        t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;

        Outline outline = rt.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        return t;
    }

    private static GameObject NewPanel(Transform parent, string name, Color color)
    {
        RectTransform rt = NewRect(name, parent);
        Stretch(rt);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        return rt.gameObject;
    }

    private static void NewButton(Transform parent, string name, string label, Vector2 pos, Color color, UnityAction onClick)
    {
        RectTransform rt = NewRect(name, parent);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(440f, 76f);

        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;

        Button btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
        cb.pressedColor = new Color(0.65f, 0.65f, 0.65f, 1f);
        btn.colors = cb;
        UnityEventTools.AddPersistentListener(btn.onClick, onClick);

        Text txt = NewText(rt, "Label", label, 34, TextAnchor.MiddleCenter, Color.white,
            new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Stretch(txt.rectTransform);
    }

    private static void NewSlider(Transform parent, string name, string label, Vector2 pos, float min, float max, SettingSlider.Kind kind)
    {
        RectTransform rt = NewRect(name, parent);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(420f, 40f);

        // label di kiri slider
        NewText(rt, "Label", label, 28, TextAnchor.MiddleRight, Color.white,
            new Vector2(0f, 0.5f), new Vector2(-30f, 0f), new Vector2(420f, 40f)).rectTransform.pivot = new Vector2(1f, 0.5f);

        RectTransform bg = NewRect("Background", rt);
        bg.anchorMin = new Vector2(0f, 0.3f);
        bg.anchorMax = new Vector2(1f, 0.7f);
        bg.offsetMin = bg.offsetMax = Vector2.zero;
        bg.gameObject.AddComponent<Image>().color = new Color(0.2f, 0.22f, 0.3f, 1f);

        RectTransform fillArea = NewRect("Fill Area", rt);
        fillArea.anchorMin = new Vector2(0f, 0.3f);
        fillArea.anchorMax = new Vector2(1f, 0.7f);
        fillArea.offsetMin = new Vector2(0f, 0f);
        fillArea.offsetMax = new Vector2(0f, 0f);
        RectTransform fill = NewRect("Fill", fillArea);
        fill.anchorMin = Vector2.zero;
        fill.anchorMax = Vector2.one;
        fill.offsetMin = fill.offsetMax = Vector2.zero;
        fill.gameObject.AddComponent<Image>().color = Gold3;

        RectTransform handleArea = NewRect("Handle Slide Area", rt);
        Stretch(handleArea);
        handleArea.offsetMin = new Vector2(12f, 0f);
        handleArea.offsetMax = new Vector2(-12f, 0f);
        RectTransform handle = NewRect("Handle", handleArea);
        handle.anchorMin = new Vector2(0f, 0f);
        handle.anchorMax = new Vector2(0f, 1f);
        handle.sizeDelta = new Vector2(24f, 0f);
        Image handleImg = handle.gameObject.AddComponent<Image>();
        handleImg.color = Color.white;

        Slider slider = rt.gameObject.AddComponent<Slider>();
        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.targetGraphic = handleImg;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = kind == SettingSlider.Kind.Sensitivity ? 2f : 0.8f;

        SettingSlider setting = rt.gameObject.AddComponent<SettingSlider>();
        setting.Configure(kind);
    }
}
