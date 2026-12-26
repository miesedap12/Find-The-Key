using UnityEngine;

/// <summary>
/// Titik di mana kunci bisa tergeletak terbuka (misalnya di atas meja).
/// Dipakai oleh KeyHider sebagai salah satu kemungkinan lokasi kunci.
/// </summary>
public class KeySpot : MonoBehaviour
{
    [SerializeField] private string roomName = "";
    [SerializeField] private string label = "";

    public string RoomName => roomName;
    public string Label => label;

    public void Configure(string room, string itemLabel)
    {
        roomName = room;
        label = itemLabel;
    }
}
