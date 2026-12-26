using System;
using UnityEngine;

/// <summary>
/// Menyimpan status barang yang dibawa pemain (saat ini: kunci).
/// </summary>
public class PlayerInventory : MonoBehaviour
{
    public bool HasKey { get; private set; }

    /// <summary>Dipanggil saat status kunci berubah. Parameter: apakah pemain punya kunci.</summary>
    public event Action<bool> KeyChanged;

    public void GiveKey()
    {
        HasKey = true;
        KeyChanged?.Invoke(true);
    }

    public void RemoveKey()
    {
        HasKey = false;
        KeyChanged?.Invoke(false);
    }
}
