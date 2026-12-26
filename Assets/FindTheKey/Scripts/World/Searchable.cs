using UnityEngine;

/// <summary>
/// Lemari, laci, atau kabinet yang bisa dibuka dengan [E]. Salah satunya menyimpan kunci.
/// Taruh script ini di objek "pivot": engsel (untuk pintu) atau panel depan (untuk laci).
/// Collider ada di objek anaknya.
/// </summary>
public class Searchable : MonoBehaviour, IInteractable
{
    [SerializeField] private Vector3 slideOffset;   // geser lokal saat terbuka (laci)
    [SerializeField] private Vector3 openEuler;     // putar lokal saat terbuka (pintu berengsel)
    [SerializeField] private string roomName = "";
    [SerializeField] private string label = "Laci";
    [SerializeField] private float slideSpeed = 1.6f;   // meter per detik
    [SerializeField] private float rotateSpeed = 220f;  // derajat per detik

    private Vector3 closedPos;
    private Quaternion closedRot;
    private Quaternion openRot;
    private bool isOpen;
    private bool searched;
    private bool hasKey;

    public string RoomName => roomName;
    public string Label => label;
    public bool HasKey => hasKey;

    public void Configure(Vector3 slide, Vector3 euler, string room, string itemLabel)
    {
        slideOffset = slide;
        openEuler = euler;
        roomName = room;
        label = itemLabel;
    }

    public void SetHasKey(bool value) => hasKey = value;

    private void Awake()
    {
        closedPos = transform.localPosition;
        closedRot = transform.localRotation;
        openRot = closedRot * Quaternion.Euler(openEuler);
    }

    private void Update()
    {
        Vector3 targetPos = isOpen ? closedPos + slideOffset : closedPos;
        Quaternion targetRot = isOpen ? openRot : closedRot;
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPos, slideSpeed * Time.deltaTime);
        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, targetRot, rotateSpeed * Time.deltaTime);
    }

    public string GetPrompt(PlayerInventory player)
    {
        return isOpen ? $"[E] Tutup {label}" : $"[E] Buka {label}";
    }

    public void Interact(PlayerInventory player)
    {
        isOpen = !isOpen;
        bool isDrawer = slideOffset.sqrMagnitude > 0.0001f;
        AudioFX.Play(isDrawer ? "drawer" : "open", transform.position, 0.8f);

        if (!isOpen || searched) return;
        searched = true;

        UIManager ui = UIManager.Instance;
        if (hasKey && player != null)
        {
            hasKey = false;
            player.GiveKey();
            AudioFX.Play("pickup", transform.position, 1f);
            if (ui != null) ui.ShowMessage($"Kamu menemukan KUNCI di {label}! Sekarang cari PINTU MERAH.", 5f);
        }
        else if (ui != null)
        {
            ui.ShowMessage($"{label} kosong.", 2f);
        }
    }
}
