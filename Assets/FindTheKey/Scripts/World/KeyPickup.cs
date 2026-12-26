using UnityEngine;

/// <summary>
/// Kunci yang tergeletak terbuka dan bisa diambil pemain. Model berputar dan melayang pelan.
/// Taruh script ini di objek root yang punya Collider (bukan trigger).
/// </summary>
public class KeyPickup : MonoBehaviour, IInteractable
{
    [Header("Visual")]
    [SerializeField] private Transform model;
    [SerializeField] private float rotateSpeed = 90f;
    [SerializeField] private float bobHeight = 0.05f;
    [SerializeField] private float bobSpeed = 2f;

    private Vector3 modelStartLocalPos;

    public void Configure(Transform modelTransform)
    {
        model = modelTransform;
    }

    private void Start()
    {
        if (model != null) modelStartLocalPos = model.localPosition;
    }

    private void Update()
    {
        if (model == null) return;
        model.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.Self);
        model.localPosition = modelStartLocalPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    public string GetPrompt(PlayerInventory player) => "[E] Ambil Kunci";

    public void Interact(PlayerInventory player)
    {
        if (player == null) return;

        player.GiveKey();
        AudioFX.Play("pickup", transform.position, 1f);

        if (UIManager.Instance != null)
            UIManager.Instance.ShowMessage("Kunci ditemukan! Sekarang cari PINTU MERAH.", 5f);

        Destroy(gameObject);
    }
}
