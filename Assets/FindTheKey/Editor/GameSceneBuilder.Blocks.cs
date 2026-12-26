using UnityEngine;

/// <summary>
/// Balok bangunan perabotan: pintu berengsel, laci, kabinet berongga, buku, karpet, lampu, lukisan.
/// Semua perabotan memakai sistem lokal: sisi depan = +Z, sisi kanan = +X.
/// </summary>
public static partial class GameSceneBuilder
{
    private static Material Gold => Paint("E3B23C", 0.7f);

    private static void AddKeySpot(Vector3 worldPos, string room, string label)
    {
        GameObject go = new GameObject("KeySpot_" + label);
        go.transform.SetParent(furnitureRoot, false);
        go.transform.position = worldPos;
        KeySpot ks = go.AddComponent<KeySpot>();
        ks.Configure(room, label);
        keySpots.Add(ks);
    }

    /// <summary>
    /// Pintu berengsel yang bisa dibuka. hingeLocal = posisi engsel (tepi pintu) di sisi depan perabot.
    /// hingeLeft = true: engsel di kiri, daun pintu membentang ke +X.
    /// </summary>
    private static Searchable HingeDoor(Transform parent, string name, Vector3 hingeLocal, float w, float h,
        Material mat, bool hingeLeft, string room, string label, bool interactive = true)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = hingeLocal;

        float dir = hingeLeft ? 1f : -1f;
        Box("Panel", pivot.transform, new Vector3(dir * w / 2f, 0f, 0f), new Vector3(w, h, 0.04f), mat);
        Box("Handle", pivot.transform, new Vector3(dir * (w - 0.07f), 0f, 0.04f), new Vector3(0.03f, 0.16f, 0.03f), Gold, false);

        if (!interactive) return null;

        Searchable s = pivot.AddComponent<Searchable>();
        s.Configure(Vector3.zero, new Vector3(0f, hingeLeft ? -105f : 105f, 0f), room, label);
        searchables.Add(s);
        return s;
    }

    /// <summary>Laci yang bisa ditarik keluar. frontCenter = titik tengah panel depan laci.</summary>
    private static Searchable Drawer(Transform parent, string name, Vector3 frontCenter, float w, float h,
        float depth, Material front, string room, string label)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = frontCenter;

        Material inner = Paint("4A3526", 0.2f);
        Transform p = pivot.transform;
        Box("Front", p, Vector3.zero, new Vector3(w, h, 0.03f), front);
        Box("Handle", p, new Vector3(0f, 0f, 0.03f), new Vector3(w * 0.3f, 0.03f, 0.03f), Gold, false);
        Box("TrayBottom", p, new Vector3(0f, -h / 2f + 0.03f, -depth / 2f - 0.015f), new Vector3(w - 0.06f, 0.03f, depth), inner, false);
        Box("TrayL", p, new Vector3(-(w / 2f - 0.04f), 0f, -depth / 2f - 0.015f), new Vector3(0.03f, h - 0.08f, depth), inner, false);
        Box("TrayR", p, new Vector3(w / 2f - 0.04f, 0f, -depth / 2f - 0.015f), new Vector3(0.03f, h - 0.08f, depth), inner, false);
        Box("TrayBack", p, new Vector3(0f, 0f, -depth - 0.015f), new Vector3(w - 0.06f, h - 0.08f, 0.03f), inner, false);

        Searchable s = pivot.AddComponent<Searchable>();
        s.Configure(new Vector3(0f, 0f, 0.32f), Vector3.zero, room, label);
        searchables.Add(s);
        return s;
    }

    /// <summary>
    /// Kabinet berongga (depan terbuka). baseCenter = tengah alas. Pasang HingeDoor di depannya.
    /// </summary>
    private static Transform HollowCabinet(Transform parent, string name, Vector3 baseCenter, Vector3 size,
        Material body, Material inner, int shelves)
    {
        Transform c = new GameObject(name).transform;
        c.SetParent(parent, false);
        c.localPosition = baseCenter;

        float w = size.x, h = size.y, d = size.z;
        const float t = 0.04f;

        Box("Back", c, new Vector3(0f, h / 2f, -d / 2f + t / 2f), new Vector3(w, h, t), inner);
        Box("Left", c, new Vector3(-w / 2f + t / 2f, h / 2f, 0f), new Vector3(t, h, d), body);
        Box("Right", c, new Vector3(w / 2f - t / 2f, h / 2f, 0f), new Vector3(t, h, d), body);
        Box("Top", c, new Vector3(0f, h - t / 2f, 0f), new Vector3(w, t, d), body);
        Box("Bottom", c, new Vector3(0f, t / 2f, 0f), new Vector3(w, t, d), body);
        for (int s = 1; s <= shelves; s++)
            Box("Shelf", c, new Vector3(0f, h * s / (shelves + 1f), 0f), new Vector3(w - 2f * t, t * 0.8f, d - t), body, false);

        // Penghalang tak terlihat supaya pemain tidak bisa masuk ke dalam kabinet
        GameObject blocker = new GameObject("Blocker");
        blocker.transform.SetParent(c, false);
        blocker.transform.localPosition = new Vector3(0f, h / 2f, -0.02f);
        BoxCollider bc = blocker.AddComponent<BoxCollider>();
        bc.size = new Vector3(w - 2f * t, h - 2f * t, Mathf.Max(0.1f, d - 0.12f));
        return c;
    }

    /// <summary>Deretan buku warna-warni di rak.</summary>
    private static void Books(Transform parent, Vector3 start, float width, float height, float depth, int seed)
    {
        string[] colors = { "E63946", "457B9D", "F4A261", "2A9D8F", "E9C46A", "8338EC", "FF7096", "3A86FF" };
        float x = 0f;
        int i = 0;
        while (x < width - 0.06f)
        {
            float bw = 0.04f + Hash(seed, i) * 0.05f;
            float bh = height * (0.65f + Hash(i, seed) * 0.35f);
            if (x + bw > width) break;
            Box("Book", parent, start + new Vector3(x + bw / 2f, bh / 2f, 0f), new Vector3(bw, bh, depth),
                Paint(colors[(i + seed) % colors.Length], 0.3f), false);
            x += bw + 0.005f;
            i++;
        }
    }

    private static void Rug(string name, float x, float z, float w, float d, string borderHex, string innerHex, float yaw = 0f)
    {
        Transform t = Furn(name, x, z, yaw);
        Box("Border", t, new Vector3(0f, 0.012f, 0f), new Vector3(w, 0.024f, d),
            Tiled("Rug_" + borderHex + "_" + w + "x" + d, texCarpet, borderHex, w, d, 0.6f, 0.05f), false);
        Box("Inner", t, new Vector3(0f, 0.016f, 0f), new Vector3(w - 0.4f, 0.024f, d - 0.4f),
            Tiled("RugIn_" + innerHex + "_" + w + "x" + d, texCarpet, innerHex, w - 0.4f, d - 0.4f, 0.6f, 0.05f), false);
    }

    private static void CeilingLight(float x, float z, string fixtureHex, Color lightColor, float intensity = 1.6f, float range = 8f)
    {
        Transform t = Furn("CeilingLight", x, z);
        Cyl("Fixture", t, new Vector3(0f, 2.96f, 0f), 0.5f, 0.08f, Emissive(fixtureHex, 1.2f), false);
        PointLight("Light", t, new Vector3(x, 2.55f, z), lightColor, intensity, range);
    }

    private static void TableLamp(Transform parent, Vector3 localPos, string shadeHex = "FFE9A8")
    {
        Cyl("LampBase", parent, localPos + new Vector3(0f, 0.08f, 0f), 0.12f, 0.16f, Paint("5B4636", 0.4f), false);
        Cyl("LampShade", parent, localPos + new Vector3(0f, 0.27f, 0f), 0.24f, 0.2f, Emissive(shadeHex, 1.3f), false);
    }

    private static void FloorLamp(float x, float z, string shadeHex = "FFE9A8")
    {
        Transform t = Furn("FloorLamp", x, z);
        Cyl("Base", t, new Vector3(0f, 0.02f, 0f), 0.3f, 0.04f, Paint("2D2D2D", 0.5f));
        Cyl("Pole", t, new Vector3(0f, 0.8f, 0f), 0.04f, 1.6f, Paint("2D2D2D", 0.5f), false);
        Cyl("Shade", t, new Vector3(0f, 1.7f, 0f), 0.4f, 0.3f, Emissive(shadeHex, 1.4f), false);
        PointLight("Light", t, new Vector3(x, 1.7f, z), new Color(1f, 0.85f, 0.6f), 0.9f, 5f);
    }

    private static void Plant(float x, float z, float scale = 1f, string potHex = "D9693F")
    {
        Transform t = Furn("Plant", x, z);
        Cyl("Pot", t, new Vector3(0f, 0.22f * scale, 0f), 0.36f * scale, 0.44f * scale, Paint(potHex, 0.3f));
        Cyl("Soil", t, new Vector3(0f, 0.43f * scale, 0f), 0.32f * scale, 0.04f * scale, Paint("4A3322", 0.1f), false);
        string[] greens = { "2E9E4F", "3FB765", "27854A" };
        for (int i = 0; i < 5; i++)
        {
            float a = i * 72f * Mathf.Deg2Rad;
            Sph("Leaf", t, new Vector3(Mathf.Cos(a) * 0.18f * scale, (0.75f + 0.12f * (i % 2)) * scale, Mathf.Sin(a) * 0.18f * scale),
                0.42f * scale, Paint(greens[i % 3], 0.2f));
        }
        Sph("Leaf", t, new Vector3(0f, 1.0f * scale, 0f), 0.45f * scale, Paint(greens[0], 0.2f));
    }

    /// <summary>Lukisan dinding. y = tinggi tengah, yaw: depan lukisan menghadap ke dalam ruangan.</summary>
    private static void Painting(float x, float y, float z, float yaw, float w, float h,
        string frameHex, string artHex, string accentHex)
    {
        Transform t = Furn("Painting", x, z, yaw, y);
        Box("Frame", t, Vector3.zero, new Vector3(w, h, 0.05f), Paint(frameHex, 0.4f), false);
        Box("Art", t, new Vector3(0f, 0f, 0.028f), new Vector3(w - 0.12f, h - 0.12f, 0.01f), Paint(artHex, 0.2f), false);
        Sph("Accent", t, new Vector3(w * 0.12f, h * 0.08f, 0.04f), h * 0.4f, Paint(accentHex, 0.2f));
        Box("Stripe", t, new Vector3(-w * 0.1f, -h * 0.25f, 0.036f), new Vector3(w * 0.5f, h * 0.12f, 0.01f), Paint(accentHex, 0.2f), false);
    }

    private static void Pillow(Transform parent, Vector3 pos, Vector3 size, string hex, Vector3 euler)
    {
        Prim(PrimitiveType.Cube, "Pillow", parent, pos, size, Paint(hex, 0.1f), false, euler);
    }
}
