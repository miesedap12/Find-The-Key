using UnityEngine;

/// <summary>
/// Pintu keluar. Butuh kunci untuk dibuka. Berayun lewat rotasi pivot (engsel).
/// Taruh script ini di objek engsel; daun pintunya jadi child yang punya Collider.
/// </summary>
public class Door : MonoBehaviour, IInteractable
{
    [Header("Engsel")]
    [SerializeField] private Transform pivot;
    [SerializeField] private float openAngle = -90f;
    [SerializeField] private float openSpeed = 90f; // derajat per detik

    [Header("Aturan")]
    [SerializeField] private bool requiresKey = true;

    private bool isOpen;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        if (pivot == null) pivot = transform;
        closedRotation = pivot.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    private void Update()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;
        pivot.localRotation = Quaternion.RotateTowards(pivot.localRotation, target, openSpeed * Time.deltaTime);
    }

    public string GetPrompt(PlayerInventory player)
    {
        if (isOpen) return null;
        if (requiresKey && (player == null || !player.HasKey)) return "Pintu keluar terkunci - butuh kunci";
        return "[E] Buka Pintu Keluar";
    }

    public void Interact(PlayerInventory player)
    {
        if (isOpen) return;

        if (requiresKey && (player == null || !player.HasKey))
        {
            AudioFX.Play("locked", transform.position, 0.8f);
            if (UIManager.Instance != null)
                UIManager.Instance.ShowMessage("Pintu terkunci! Cari kuncinya dulu.", 2.5f);
            return;
        }

        isOpen = true;
        AudioFX.Play("open", transform.position, 1f);
        if (UIManager.Instance != null)
            UIManager.Instance.ShowMessage("Pintu terbuka! Cepat keluar!", 3f);
    }
}
