using UnityEngine;

/// <summary>
/// Menembakkan raycast dari kamera untuk mencari objek IInteractable di depan pemain.
/// </summary>
[RequireComponent(typeof(PlayerInventory))]
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactMask = ~0;

    private PlayerInventory inventory;
    private readonly RaycastHit[] hits = new RaycastHit[8];

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
    }

    private void Update()
    {
        if (!GameManager.IsPlaying)
        {
            SetPrompt(null);
            return;
        }

        IInteractable target = FindTarget();
        SetPrompt(target != null ? target.GetPrompt(inventory) : null);

        if (target != null && InputHelper.InteractPressed)
            target.Interact(inventory);
    }

    private IInteractable FindTarget()
    {
        Transform cam = playerCamera.transform;
        int count = Physics.RaycastNonAlloc(cam.position, cam.forward, hits,
            interactDistance, interactMask, QueryTriggerInteraction.Ignore);

        // Ambil benda terdekat (abaikan collider milik pemain sendiri).
        int nearest = -1;
        float best = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            if (hits[i].collider.transform.IsChildOf(transform)) continue;
            if (hits[i].distance < best)
            {
                best = hits[i].distance;
                nearest = i;
            }
        }

        if (nearest < 0) return null;
        return hits[nearest].collider.GetComponentInParent<IInteractable>();
    }

    private static void SetPrompt(string text)
    {
        if (UIManager.Instance != null) UIManager.Instance.SetPrompt(text);
    }
}
