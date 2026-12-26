using System;
using UnityEngine;

/// <summary>
/// Bagian rumah: lantai, dinding berlubang (pintu & jendela), pintu keluar merah,
/// atap, teras, halaman, pohon, dan matahari.
///
/// Denah (tampak atas, utara = +Z, 20 x 16 meter, pusat di 0,0):
///
///   z=+8  +--------Ruang Tamu--------+--Ruang Makan--[PINTU MERAH]--+
///   z=+1  +----------------------- Lorong ---------------------------+
///   z=-1  +--Kamar Tidur--+-Mandi-+------------ Dapur --------------+
///   z=-8  x=-10          x=-2    x=2                               x=10
/// </summary>
public static partial class GameSceneBuilder
{
    private enum OpKind { Doorway, Window, Exit }

    private struct Op
    {
        public float a, b, y0, y1;
        public OpKind kind;

        public Op(float a, float b, float y0, float y1, OpKind kind)
        {
            this.a = a; this.b = b; this.y0 = y0; this.y1 = y1; this.kind = kind;
        }
    }

    private static Op Doorway(float a, float b, float height = 2.3f) => new Op(a, b, 0f, height, OpKind.Doorway);
    private static Op Window(float a, float b, float y0 = 1.0f, float y1 = 2.2f) => new Op(a, b, y0, y1, OpKind.Window);
    private static Op ExitOp(float a, float b) => new Op(a, b, 0f, 2.4f, OpKind.Exit);

    private static Door exitDoor;
    private static Transform exitTarget;
    private static Renderer exitPanelRenderer;
    private static Light exitGlow;

    private static Material WallMat(int room)
    {
        switch (room)
        {
            case BED: return Paint("8EC5F2", 0.15f);   // biru langit
            case BATH: return Paint("8FE3CF", 0.35f);  // mint
            case KIT: return Paint("FFD966", 0.2f);    // kuning
            case HALL: return Paint("F6B59B", 0.15f);  // peach
            case LIV: return Paint("C3A6F0", 0.15f);   // lavender
            default: return Paint("A8E08A", 0.15f);    // hijau muda
        }
    }

    private static Material FloorMat(int room)
    {
        Vector4 r = RoomRects[room];
        float w = r.z - r.x, d = r.w - r.y;
        switch (room)
        {
            case BED: return Tiled("F_Bed", texWood, "E4B27A", w, d, 2f);
            case BATH: return Tiled("F_Bath", texSmallTile, "74C9DB", w, d, 1f, 0.6f);
            case KIT: return Tiled("F_Kit", texTile, "F8A860", w, d, 1f, 0.5f);
            case HALL: return Tiled("F_Hall", texWood, "8E5B3A", w, d, 2f);
            case LIV: return Tiled("F_Liv", texWood, "EBC896", w, d, 2f);
            default: return Tiled("F_Din", texWood, "C07B45", w, d, 2f);
        }
    }

    private static void BuildHouse()
    {
        houseRoot = new GameObject("House").transform;
        Material ext = Paint("F6E7C1", 0.1f);

        // ---- Lantai tiap ruangan ----
        for (int i = 0; i < RoomRects.Length; i++)
        {
            Vector4 r = RoomRects[i];
            Box("Floor_" + RoomNames[i], houseRoot,
                new Vector3((r.x + r.z) / 2f, -0.05f, (r.y + r.w) / 2f),
                new Vector3(r.z - r.x, 0.1f, r.w - r.y), FloorMat(i));
        }

        // ---- Langit-langit & atap ----
        Box("Ceiling", houseRoot, new Vector3(0f, 3.1f, 0f), new Vector3(20.6f, 0.2f, 16.6f), Paint("FFF8EA", 0.1f));
        Box("Roof", houseRoot, new Vector3(0f, 3.35f, 0f), new Vector3(21.6f, 0.3f, 17.6f), Paint("B5523B", 0.1f));

        // ---- Dinding luar ----
        // Selatan (z=-8): sisi rendah = luar, sisi tinggi = dalam
        Wall(true, -8f, -10.15f, -2f, ext, WallMat(BED), Window(-7f, -5f));
        Wall(true, -8f, -2f, 2f, ext, WallMat(BATH), Window(-0.7f, 0.7f, 1.5f, 2.4f));
        Wall(true, -8f, 2f, 10.15f, ext, WallMat(KIT), Window(4.8f, 6.4f, 1.1f, 2.2f));
        // Utara (z=8): sisi rendah = dalam, sisi tinggi = luar
        Wall(true, 8f, -10.15f, 3f, WallMat(LIV), ext, Window(-8.5f, -6.5f), Window(-2.5f, -0.5f));
        Wall(true, 8f, 3f, 10.15f, WallMat(DIN), ext, ExitOp(5.7f, 7.3f), Window(8.3f, 9.5f));
        // Barat (x=-10): sisi rendah = luar, sisi tinggi = dalam
        Wall(false, -10f, -8.15f, -1f, ext, WallMat(BED), Window(-5.5f, -3.5f));
        Wall(false, -10f, -1f, 1f, ext, WallMat(HALL));
        Wall(false, -10f, 1f, 8.15f, ext, WallMat(LIV), Window(3.5f, 5.5f));
        // Timur (x=10): sisi rendah = dalam, sisi tinggi = luar
        Wall(false, 10f, -8.15f, -1f, WallMat(KIT), ext, Window(-5f, -3.5f, 1.1f, 2.2f));
        Wall(false, 10f, -1f, 1f, WallMat(HALL), ext);
        Wall(false, 10f, 1f, 8.15f, WallMat(DIN), ext, Window(3f, 5f));

        // ---- Dinding dalam ----
        Wall(true, -1f, -10f, -2f, WallMat(BED), WallMat(HALL), Doorway(-5.6f, -4.4f));
        Wall(true, -1f, -2f, 2f, WallMat(BATH), WallMat(HALL), Doorway(-0.6f, 0.6f));
        Wall(true, -1f, 2f, 10f, WallMat(KIT), WallMat(HALL), Doorway(3.4f, 4.6f));
        Wall(true, 1f, -10f, 3f, WallMat(HALL), WallMat(LIV), Doorway(-5.6f, -4.4f), Doorway(0f, 1.2f));
        Wall(true, 1f, 3f, 10f, WallMat(HALL), WallMat(DIN), Doorway(4.8f, 6f));
        Wall(false, -2f, -8f, -1f, WallMat(BED), WallMat(BATH));
        Wall(false, 2f, -8f, -1f, WallMat(BATH), WallMat(KIT));
        Wall(false, 3f, 1f, 8f, WallMat(LIV), WallMat(DIN), Doorway(3.8f, 5.8f, 2.4f));

        BuildExitDoor();
        BuildExterior();
    }

    // ===================================================================
    //  Dinding berlubang
    // ===================================================================

    /// <summary>
    /// Dinding lurus setebal 0,3 m (dua lapis 0,15 m, masing-masing sisi punya warna sendiri).
    /// alongX = true: dinding membentang sepanjang X pada z = fixedCoord (matLow = sisi -Z, matHigh = sisi +Z).
    /// alongX = false: sepanjang Z pada x = fixedCoord (matLow = sisi -X, matHigh = sisi +X).
    /// </summary>
    private static void Wall(bool alongX, float fixedCoord, float from, float to,
        Material matLow, Material matHigh, params Op[] ops)
    {
        Array.Sort(ops, (p, q) => p.a.CompareTo(q.a));

        float cursor = from;
        foreach (Op op in ops)
        {
            if (op.a > cursor) Slabs(alongX, fixedCoord, cursor, op.a, 0f, WallH, matLow, matHigh);
            if (op.y0 > 0.001f) Slabs(alongX, fixedCoord, op.a, op.b, 0f, op.y0, matLow, matHigh);
            if (op.y1 < WallH - 0.001f) Slabs(alongX, fixedCoord, op.a, op.b, op.y1, WallH, matLow, matHigh);

            if (op.kind == OpKind.Window) WindowFixture(alongX, fixedCoord, op);
            else if (op.kind == OpKind.Doorway) DoorFrame(alongX, fixedCoord, op);

            cursor = op.b;
        }
        if (to > cursor) Slabs(alongX, fixedCoord, cursor, to, 0f, WallH, matLow, matHigh);
    }

    private static void Slabs(bool alongX, float f, float a, float b, float y0, float y1, Material matLow, Material matHigh)
    {
        const float t = 0.15f;
        float len = b - a;
        float h = y1 - y0;
        if (len <= 0.001f || h <= 0.001f) return;

        float mid = (a + b) / 2f;
        float ym = (y0 + y1) / 2f;

        if (alongX)
        {
            Box("Wall", houseRoot, new Vector3(mid, ym, f - t / 2f), new Vector3(len, h, t), matLow);
            Box("Wall", houseRoot, new Vector3(mid, ym, f + t / 2f), new Vector3(len, h, t), matHigh);
        }
        else
        {
            Box("Wall", houseRoot, new Vector3(f - t / 2f, ym, mid), new Vector3(t, h, len), matLow);
            Box("Wall", houseRoot, new Vector3(f + t / 2f, ym, mid), new Vector3(t, h, len), matHigh);
        }
    }

    /// <summary>Jendela: kaca tembus pandang + bingkai BIRU terang + ambang putih.</summary>
    private static void WindowFixture(bool alongX, float f, Op op)
    {
        float w = op.b - op.a;
        float h = op.y1 - op.y0;
        float mid = (op.a + op.b) / 2f;
        float ym = (op.y0 + op.y1) / 2f;
        const float ft = 0.09f;
        const float depth = 0.34f;

        Vector3 P(float along, float y) => alongX ? new Vector3(along, y, f) : new Vector3(f, y, along);
        Vector3 S(float alongSize, float ySize, float depthSize) =>
            alongX ? new Vector3(alongSize, ySize, depthSize) : new Vector3(depthSize, ySize, alongSize);

        Material frame = Paint("1E6FF2", 0.45f);
        Material sill = Paint("FFFFFF", 0.3f);

        Box("WindowGlass", houseRoot, P(mid, ym), S(w, h, 0.03f), matGlass);
        Box("FrameTop", houseRoot, P(mid, op.y1 - ft / 2f), S(w, ft, depth), frame, false);
        Box("FrameBottom", houseRoot, P(mid, op.y0 + ft / 2f), S(w, ft, depth), frame, false);
        Box("FrameLeft", houseRoot, P(op.a + ft / 2f, ym), S(ft, h, depth), frame, false);
        Box("FrameRight", houseRoot, P(op.b - ft / 2f, ym), S(ft, h, depth), frame, false);
        Box("FrameCrossV", houseRoot, P(mid, ym), S(ft * 0.7f, h, depth * 0.6f), frame, false);
        Box("FrameCrossH", houseRoot, P(mid, ym), S(w, ft * 0.7f, depth * 0.6f), frame, false);
        Box("Sill", houseRoot, P(mid, op.y0 - 0.025f), S(w + 0.2f, 0.05f, depth + 0.22f), sill, false);
    }

    /// <summary>Kosen pintu antar ruangan (kayu coklat tua).</summary>
    private static void DoorFrame(bool alongX, float f, Op op)
    {
        float mid = (op.a + op.b) / 2f;
        float w = op.b - op.a;
        const float ft = 0.07f;
        const float depth = 0.34f;

        Vector3 P(float along, float y) => alongX ? new Vector3(along, y, f) : new Vector3(f, y, along);
        Vector3 S(float alongSize, float ySize, float depthSize) =>
            alongX ? new Vector3(alongSize, ySize, depthSize) : new Vector3(depthSize, ySize, alongSize);

        Material wood = Paint("6B4226", 0.3f);
        Box("DoorFrameL", houseRoot, P(op.a + ft / 2f, op.y1 / 2f), S(ft, op.y1, depth), wood, false);
        Box("DoorFrameR", houseRoot, P(op.b - ft / 2f, op.y1 / 2f), S(ft, op.y1, depth), wood, false);
        Box("DoorFrameTop", houseRoot, P(mid, op.y1 - ft / 2f), S(w, ft, depth), wood, false);
    }

    // ===================================================================
    //  Pintu keluar MERAH
    // ===================================================================

    private static void BuildExitDoor()
    {
        const float hingeX = 5.7f;
        const float width = 1.6f;
        const float height = 2.35f;
        const float wallZ = 8f;

        Material white = Paint("FFFFFF", 0.3f);

        // Kosen putih
        Box("ExitFrameL", houseRoot, new Vector3(hingeX - 0.05f, 1.2f, wallZ), new Vector3(0.1f, 2.4f, 0.36f), white, false);
        Box("ExitFrameR", houseRoot, new Vector3(hingeX + width + 0.05f, 1.2f, wallZ), new Vector3(0.1f, 2.4f, 0.36f), white, false);
        Box("ExitFrameTop", houseRoot, new Vector3(hingeX + width / 2f, 2.42f, wallZ), new Vector3(width + 0.2f, 0.1f, 0.36f), white, false);

        // Daun pintu (engsel di sisi kiri, membuka ke luar / +Z)
        GameObject doorRoot = new GameObject("ExitDoor");
        doorRoot.transform.position = new Vector3(hingeX, 0f, wallZ);

        Material redMat = CreateMat("ExitDoorRed", H("E02424"), 0.55f);
        redMat.EnableKeyword("_EMISSION");
        if (redMat.HasProperty("_EmissionColor")) redMat.SetColor("_EmissionColor", Color.black);
        Register("ExitDoorRed", redMat);

        GameObject panel = Box("Panel", doorRoot.transform, new Vector3(width / 2f, height / 2f, 0f), new Vector3(width, height, 0.1f), redMat);
        exitPanelRenderer = panel.GetComponent<Renderer>();

        Material darkRed = Paint("A81212", 0.5f);
        Box("InsetTop", doorRoot.transform, new Vector3(width / 2f, 1.75f, 0.055f), new Vector3(1.2f, 0.7f, 0.02f), darkRed, false);
        Box("InsetBottom", doorRoot.transform, new Vector3(width / 2f, 0.7f, 0.055f), new Vector3(1.2f, 1.0f, 0.02f), darkRed, false);
        Sph("Handle", doorRoot.transform, new Vector3(width - 0.15f, 1.05f, 0.1f), 0.12f, Emissive("FFD24D", 0.8f));

        exitDoor = doorRoot.AddComponent<Door>();
        SetRef(exitDoor, "pivot", doorRoot.transform);

        // Titik tujuan kompas
        exitTarget = new GameObject("ExitTarget").transform;
        exitTarget.position = new Vector3(hingeX + width / 2f, 1.2f, wallZ);

        // Cahaya merah di depan pintu (bagian dalam)
        exitGlow = PointLight("ExitGlow", houseRoot, new Vector3(6.5f, 2.4f, 7.2f), new Color(1f, 0.3f, 0.15f), 1.5f, 5f);

        // Zona kemenangan di teras
        GameObject zone = new GameObject("ExitZone");
        zone.transform.position = new Vector3(6.5f, 1.25f, 9.6f);
        BoxCollider bc = zone.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(3f, 2.5f, 2.8f);
        zone.AddComponent<ExitZone>();
    }

    // ===================================================================
    //  Halaman, teras, pohon, matahari
    // ===================================================================

    private static void BuildExterior()
    {
        Transform ext = new GameObject("Exterior").transform;

        // Rumput
        Box("Grass", ext, new Vector3(0f, -0.2f, 0f), new Vector3(80f, 0.3f, 80f),
            Tiled("G_Grass", texGrass, "FFFFFF", 80f, 80f, 4f, 0.1f));

        // Teras kayu + tiang + atap kecil
        Box("PorchDeck", ext, new Vector3(6.5f, -0.05f, 9.6f), new Vector3(3.4f, 0.1f, 3.2f),
            Tiled("F_Porch", texWood, "B98A5A", 3.4f, 3.2f, 2f));
        Material white = Paint("FFFFFF", 0.3f);
        Cyl("Pillar", ext, new Vector3(4.95f, 1.5f, 11.0f), 0.25f, 3f, white);
        Cyl("Pillar", ext, new Vector3(8.05f, 1.5f, 11.0f), 0.25f, 3f, white);
        Box("PorchRoof", ext, new Vector3(6.5f, 3.05f, 9.95f), new Vector3(3.8f, 0.15f, 3.9f), Paint("8E3B2B", 0.1f));

        // Jalan setapak
        Box("Path", ext, new Vector3(6.5f, -0.03f, 14f), new Vector3(1.8f, 0.04f, 6.4f), Paint("DDD0B4", 0.1f), false);

        // Pohon
        string[] leaf = { "3E9B47", "4DB04F", "2F8A4A", "66B94A" };
        float[,] trees =
        {
            { -13f, -4f, 1.2f }, { -14f, 5f, 1.4f }, { 13.5f, -3f, 1.3f }, { 14f, 6f, 1.1f },
            { -6f, -12f, 1.3f }, { 1f, -13f, 1.0f }, { 9f, -12.5f, 1.4f }, { -3f, 13f, 1.2f },
            { 11f, 13.5f, 1.3f }, { -11f, 12f, 1.0f }, { 17f, 0f, 1.5f }, { -17f, 0f, 1.6f },
        };
        for (int i = 0; i < trees.GetLength(0); i++)
        {
            float x = trees[i, 0], z = trees[i, 1], s = trees[i, 2];
            Transform t = new GameObject("Tree").transform;
            t.SetParent(ext, false);
            t.position = new Vector3(x, 0f, z);
            Cyl("Trunk", t, new Vector3(0f, 1.1f * s, 0f), 0.4f * s, 2.2f * s, Paint("7A5230", 0.1f));
            Material leafMat = Paint(leaf[i % leaf.Length], 0.1f);
            Sph("Leaves", t, new Vector3(0f, 3.0f * s, 0f), 2.6f * s, leafMat);
            Sph("Leaves", t, new Vector3(0.7f * s, 2.5f * s, 0.3f * s), 1.7f * s, leafMat);
            Sph("Leaves", t, new Vector3(-0.6f * s, 2.6f * s, -0.4f * s), 1.6f * s, leafMat);
        }

        // Semak di sepanjang dinding
        float[] bushX = { -8.5f, -3f, 3f, 8.5f };
        foreach (float bx in bushX)
            Sph("Bush", ext, new Vector3(bx, 0.45f, -8.8f), 1.1f, Paint("3F9E4D", 0.1f), true);
        for (int i = 0; i < 3; i++)
        {
            Sph("Bush", ext, new Vector3(-10.8f, 0.45f, -5f + i * 4.5f), 1.1f, Paint("57B04A", 0.1f), true);
            Sph("Bush", ext, new Vector3(10.8f, 0.45f, -5f + i * 4.5f), 1.1f, Paint("57B04A", 0.1f), true);
        }

        // Bedeng bunga di samping teras
        string[] flowers = { "FF4D6D", "FFD23F", "FF9EC4", "FFFFFF", "B96BFF" };
        System.Random rng = new System.Random(5);
        float[] bedX = { 3.9f, 9.1f };
        foreach (float bx in bedX)
        {
            Box("FlowerBed", ext, new Vector3(bx, 0.1f, 10.4f), new Vector3(1.3f, 0.25f, 2.6f), Paint("5A3A22", 0.1f));
            for (int i = 0; i < 9; i++)
            {
                float fx = bx + ((float)rng.NextDouble() - 0.5f) * 1.0f;
                float fz = 10.4f + ((float)rng.NextDouble() - 0.5f) * 2.2f;
                Sph("Flower", ext, new Vector3(fx, 0.38f, fz), 0.22f, Paint(flowers[i % flowers.Length], 0.3f));
            }
        }

        // Matahari
        GameObject sun = new GameObject("Sun");
        sun.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        Light l = sun.AddComponent<Light>();
        l.type = LightType.Directional;
        l.color = new Color(1f, 0.95f, 0.82f);
        l.intensity = 1.25f;
        l.shadows = LightShadows.Soft;
    }
}
