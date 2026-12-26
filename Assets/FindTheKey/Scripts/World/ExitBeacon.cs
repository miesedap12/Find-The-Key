using UnityEngine;

/// <summary>
/// Setelah kunci didapat: pintu keluar berkedip menyala, HUD menampilkan misi baru,
/// dan kompas (panah + jarak) menunjuk ke pintu keluar.
/// </summary>
public class ExitBeacon : MonoBehaviour
{
    [SerializeField] private Door door;
    [SerializeField] private Transform target;
    [SerializeField] private Renderer[] pulseRenderers;
    [SerializeField] private Light glowLight;
    [SerializeField] private Color pulseColor = new Color(1f, 0.25f, 0.1f);

    private PlayerInventory inventory;
    private Material[] materials;
    private bool active;

    public void Configure(Door exitDoor, Transform targetPoint, Renderer[] renderers, Light glow)
    {
        door = exitDoor;
        target = targetPoint;
        pulseRenderers = renderers;
        glowLight = glow;
    }

    private void Start()
    {
        inventory = FindAnyObjectByType<PlayerInventory>();
        if (inventory != null) inventory.KeyChanged += OnKeyChanged;

        if (pulseRenderers != null)
        {
            materials = new Material[pulseRenderers.Length];
            for (int i = 0; i < pulseRenderers.Length; i++)
            {
                materials[i] = pulseRenderers[i].material;
                materials[i].EnableKeyword("_EMISSION");
            }
        }

        if (glowLight != null) glowLight.intensity = 1.5f;
        if (UIManager.Instance != null)
            UIManager.Instance.SetObjective("MISI: Cari kunci yang tersembunyi di dalam rumah  ([H] petunjuk)");
    }

    private void OnDestroy()
    {
        if (inventory != null) inventory.KeyChanged -= OnKeyChanged;
    }

    private void OnKeyChanged(bool hasKey)
    {
        active = hasKey;
        if (UIManager.Instance == null) return;

        UIManager.Instance.SetObjective(hasKey
            ? "MISI: Kunci didapat! Buka PINTU MERAH dan kabur!"
            : "MISI: Cari kunci yang tersembunyi di dalam rumah  ([H] petunjuk)");
        if (!hasKey) UIManager.Instance.SetCompass(false, 0f, "");
    }

    private void Update()
    {
        UIManager ui = UIManager.Instance;
        if (!active || inventory == null || target == null || ui == null) return;

        float pulse = 0.6f + Mathf.PingPong(Time.time * 1.6f, 1.6f);

        if (materials != null)
        {
            foreach (Material m in materials)
                if (m != null) m.SetColor("_EmissionColor", pulseColor * pulse);
        }
        if (glowLight != null) glowLight.intensity = 1.5f + pulse * 2.5f;

        // Kompas ke pintu keluar
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 toTarget = target.position - inventory.transform.position;
        toTarget.y = 0f;
        Vector3 forward = cam.transform.forward;
        forward.y = 0f;

        float angle = (forward.sqrMagnitude > 0.001f && toTarget.sqrMagnitude > 0.001f)
            ? Vector3.SignedAngle(forward, toTarget, Vector3.up)
            : 0f;

        bool show = GameManager.IsPlaying && !(door != null && door.IsOpen && toTarget.magnitude < 2f);
        ui.SetCompass(show, angle, $"PINTU KELUAR  {toTarget.magnitude:0} m");
    }
}
