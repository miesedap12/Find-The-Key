# Find The Key v2 - Game 3D First-Person (Unity 6)

Kamu terkunci di dalam rumah berwarna-warni dengan 6 ruangan. Temukan KUNCI yang tersembunyi
di salah satu lemari, laci, atau meja, lalu kabur lewat PINTU MERAH sebelum waktu habis (7 menit).
Lokasi kunci diacak setiap kali main (18 kemungkinan tempat).

## Cara Pasang

1. Buat project Unity 6 dari template **Universal 3D (URP)**.
2. **Jika sebelumnya sudah memasang versi lama: hapus dulu folder `Assets/FindTheKey` di Unity** (klik kanan > Delete).
3. Salin folder `Assets/FindTheKey` dari ZIP ini ke folder `Assets` project kamu
   (atau seret folder `FindTheKey` dari File Explorer ke jendela Project di Unity).
4. Tunggu Unity selesai compile. Tab **Console** tidak boleh ada error merah.
5. Klik menu **Tools > Find The Key > Build Game Scene**. Tunggu progress bar sampai dialog "Scene berhasil dibuat".
   (Pilih "Don't Save" jika ditanya soal SampleScene.)
6. Tekan **Play**. Di menu utama klik **MULAI GAME** (atau tekan Enter / Spasi).

## Kontrol

| Tombol | Fungsi |
|---|---|
| W A S D / Panah | Bergerak |
| Mouse | Melihat sekitar |
| Shift | Lari |
| Spasi | Lompat |
| E | Buka lemari / laci / pintu, ambil kunci |
| F | Senter on/off |
| H | Petunjuk ruangan tempat kunci (-30 detik, sekali bayar) |
| Esc | Pause (ada slider sensitivitas & volume) |
| R | Ulangi saat menang / kalah |

## Isi Rumah

| Ruangan | Warna dinding | Perabotan |
|---|---|---|
| Kamar Tidur | Biru langit | Kasur, meja nakas + laci, lemari pakaian (2 pintu), meja kerja + laci + laptop, rak buku, karpet pink |
| Kamar Mandi | Mint | Bak mandi, toilet, wastafel + lemari bawah, mesin cuci, keranjang cucian |
| Dapur | Kuning | Kulkas, 2 kabinet, wastafel, kompor + cerobong, microwave, kabinet atas, meja island + laci + 3 bangku |
| Lorong | Peach | Meja konsol + laci + cermin, gantungan jaket, karpet merah panjang, lukisan |
| Ruang Tamu | Lavender | Sofa, 2 kursi, meja kopi, TV + laci, lemari pajangan, rak buku, lampu lantai, karpet oranye |
| Ruang Makan | Hijau muda | Meja makan + 6 kursi, buffet 2 pintu, rak sepatu, keset, PINTU KELUAR MERAH |

- **Pintu keluar = MERAH** dengan kosen putih, dan berkedip menyala setelah kunci didapat.
- **Jendela = bingkai BIRU terang** dengan kaca tembus pandang.
- Pintu antar ruangan = kosen kayu coklat (tanpa daun pintu).
- Setelah kunci didapat: muncul panah kompas + jarak ke pintu keluar di HUD.

## Struktur Folder

```
Assets/FindTheKey/
├── Editor/                    Pembuat scene otomatis (menu Tools), dipecah per bagian
│   ├── GameSceneBuilder.Core.cs        alur utama, material, tekstur prosedural
│   ├── GameSceneBuilder.House.cs       dinding, jendela, pintu merah, halaman, pohon
│   ├── GameSceneBuilder.Blocks.cs      pintu berengsel, laci, kabinet, lampu, lukisan
│   ├── GameSceneBuilder.FurnitureA.cs  ruang tamu / makan / kamar tidur
│   ├── GameSceneBuilder.FurnitureB.cs  dapur / kamar mandi / lorong
│   ├── GameSceneBuilder.Rooms.cs       penempatan perabotan per ruangan
│   ├── GameSceneBuilder.Gameplay.cs    pemain, kunci, manajer, post-processing
│   └── GameSceneBuilder.UI.cs          HUD, menu, pause, menang, kalah
├── Scripts/
│   ├── Core/    GameManager, GameSettings, AudioFX (suara prosedural), InputHelper
│   ├── Player/  PlayerController, PlayerInteractor, PlayerInventory, Flashlight
│   ├── World/   Searchable (lemari/laci), KeyHider, KeySpot, KeyPickup, Door,
│   │            ExitBeacon (kompas + pintu berkedip), RoomTracker, ExitZone, IInteractable
│   └── UI/      UIManager, SettingSlider
├── Scenes/      (dibuat otomatis)  MainGame.unity + post-processing
├── Materials/   (dibuat otomatis)
└── Textures/    (dibuat otomatis)  kayu, ubin, karpet, rumput
```

## Alur Game

1. Menu utama -> `GameManager.StartGame()` -> timer 7:00 berjalan.
2. `KeyHider` memilih 1 dari 18 tempat acak (15 lemari/laci + 3 titik terbuka: meja kopi, meja dapur, atas buffet).
3. Pemain membuka lemari/laci dengan **E** (`Searchable`). Jika berisi kunci, kunci otomatis diambil.
4. `ExitBeacon` mengganti misi, menyalakan kompas, dan membuat pintu merah berkedip.
5. Buka pintu merah, lari ke teras -> `ExitZone` -> menang. Waktu terbaik tersimpan (PlayerPrefs).
6. Timer habis -> kalah. Ulangi langsung main tanpa melewati menu.

## Kustomisasi Cepat

- **Durasi**: objek `GameManager` > `Time Limit`.
- **Harga petunjuk**: komponen `KeyHider` > `Hint Penalty`.
- **Sensitivitas / volume**: slider di menu atau Pause.
- **Warna ruangan**: `WallMat()` dan `FloorMat()` di `GameSceneBuilder.House.cs`, lalu build ulang scene.
- **Tambah tempat sembunyi**: buat perabot baru dengan `HingeDoor()` / `Drawer()` di `GameSceneBuilder.Blocks.cs`
  (otomatis terdaftar sebagai kemungkinan lokasi kunci).
- **Ganti model primitif** dengan aset 3D: hapus objek di `Furniture`, pasang model, tambahkan komponen `Searchable` bila perlu.

## Troubleshooting

- **Menu Tools tidak muncul**: ada error compile (cek Console) atau folder `Editor` salah tempat. Pastikan `Assets/FindTheKey/Editor` ada.
- **Error duplikat class `GameManager`/`UIManager`**: folder `FindTheKey` versi lama belum dihapus. Hapus lalu salin ulang.
- **Material pink**: project bukan URP. Buat project dari template Universal 3D.
- **Kamera tidak bergerak di Editor**: klik sekali di jendela Game agar fokus.
- **Input tidak jalan**: Project Settings > Player > Active Input Handling = Input System Package atau Both.
- **Layar terlalu gelap/terang**: ubah `RenderSettings.ambientLight` di `GameSceneBuilder.Core.cs` (`SetupRenderSettings`) lalu build ulang.
