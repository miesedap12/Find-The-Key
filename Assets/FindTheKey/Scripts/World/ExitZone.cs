using UnityEngine;

/// <summary>
/// Area di balik pintu keluar. Saat pemain masuk, game dimenangkan.
/// Collider-nya harus berupa Trigger.
/// </summary>
[RequireComponent(typeof(Collider))]
public class ExitZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;
        if (GameManager.Instance != null) GameManager.Instance.WinGame();
    }
}
