using UnityEngine;

/// <summary>
/// Menyembunyikan kunci di satu tempat acak setiap game dimulai:
/// di dalam salah satu lemari/laci, atau tergeletak di salah satu KeySpot.
/// Tekan [H] untuk petunjuk ruangan (mengurangi waktu).
/// </summary>
public class KeyHider : MonoBehaviour
{
    [SerializeField] private Searchable[] containers;
    [SerializeField] private KeySpot[] looseSpots;
    [SerializeField] private KeyPickup looseKey;
    [SerializeField] private float hintPenalty = 30f;

    private string hintRoom = "";
    private bool hintUsed;
    private bool keyFound;
    private PlayerInventory inventory;

    public void Configure(Searchable[] searchables, KeySpot[] spots, KeyPickup key)
    {
        containers = searchables;
        looseSpots = spots;
        looseKey = key;
    }

    private void Awake()
    {
        int containerCount = containers != null ? containers.Length : 0;
        int spotCount = looseSpots != null ? looseSpots.Length : 0;
        int total = containerCount + spotCount;
        if (total == 0)
        {
            Debug.LogWarning("KeyHider: tidak ada tempat untuk menyembunyikan kunci.", this);
            return;
        }

        int pick = Random.Range(0, total);
        if (pick < containerCount)
        {
            containers[pick].SetHasKey(true);
            hintRoom = containers[pick].RoomName;
            if (looseKey != null) looseKey.gameObject.SetActive(false);
        }
        else
        {
            KeySpot spot = looseSpots[pick - containerCount];
            hintRoom = spot.RoomName;
            if (looseKey != null) looseKey.transform.position = spot.transform.position;
        }
    }

    private void Start()
    {
        inventory = FindAnyObjectByType<PlayerInventory>();
        if (inventory != null) inventory.KeyChanged += OnKeyChanged;
    }

    private void OnDestroy()
    {
        if (inventory != null) inventory.KeyChanged -= OnKeyChanged;
    }

    private void OnKeyChanged(bool hasKey)
    {
        if (hasKey) keyFound = true;
    }

    private void Update()
    {
        if (keyFound || !GameManager.IsPlaying || !InputHelper.HintPressed) return;

        UIManager ui = UIManager.Instance;
        if (ui == null) return;

        if (!hintUsed)
        {
            hintUsed = true;
            if (GameManager.Instance != null) GameManager.Instance.AddTimePenalty(hintPenalty);
            ui.ShowMessage($"Petunjuk: kunci tersembunyi di {hintRoom.ToUpper()}  (-{hintPenalty:0} detik)", 5f);
        }
        else
        {
            ui.ShowMessage($"Petunjuk: kunci tersembunyi di {hintRoom.ToUpper()}", 4f);
        }
    }
}
