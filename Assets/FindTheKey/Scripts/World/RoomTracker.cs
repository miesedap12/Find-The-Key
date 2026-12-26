using UnityEngine;

/// <summary>
/// Menampilkan nama ruangan tempat pemain berada di HUD.
/// Setiap ruangan didefinisikan sebagai persegi (xMin, zMin, xMax, zMax).
/// </summary>
public class RoomTracker : MonoBehaviour
{
    [SerializeField] private string[] roomNames;
    [SerializeField] private Vector4[] roomRects;
    [SerializeField] private string outsideName = "Di Luar Rumah";

    private PlayerInventory player;
    private string current = "";
    private float nextCheck;

    public void Configure(string[] names, Vector4[] rects)
    {
        roomNames = names;
        roomRects = rects;
    }

    private void Start()
    {
        player = FindAnyObjectByType<PlayerInventory>();
    }

    private void Update()
    {
        if (player == null || roomNames == null || Time.unscaledTime < nextCheck) return;
        nextCheck = Time.unscaledTime + 0.2f;

        Vector3 p = player.transform.position;
        string found = outsideName;
        for (int i = 0; i < roomRects.Length; i++)
        {
            Vector4 r = roomRects[i];
            if (p.x >= r.x && p.x <= r.z && p.z >= r.y && p.z <= r.w)
            {
                found = roomNames[i];
                break;
            }
        }

        if (found == current) return;
        current = found;
        if (UIManager.Instance != null) UIManager.Instance.SetRoom("Lokasi: " + current);
    }
}
