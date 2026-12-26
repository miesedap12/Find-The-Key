/// <summary>
/// Semua objek yang bisa ditekan [E] oleh pemain mengimplementasikan interface ini.
/// </summary>
public interface IInteractable
{
    /// <summary>Teks petunjuk di layar. Kembalikan null/kosong untuk menyembunyikan petunjuk.</summary>
    string GetPrompt(PlayerInventory player);

    /// <summary>Dipanggil saat pemain menekan tombol interaksi.</summary>
    void Interact(PlayerInventory player);
}
