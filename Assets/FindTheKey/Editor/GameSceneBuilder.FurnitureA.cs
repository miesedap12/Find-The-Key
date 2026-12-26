using UnityEngine;

/// <summary>Perabotan ruang tamu, ruang makan, dan kamar tidur.</summary>
public static partial class GameSceneBuilder
{
    // ===================================================================
    //  Ruang tamu
    // ===================================================================

    private static void Sofa(float x, float z, float yaw, string bodyHex, string cushionHex)
    {
        Transform t = Furn("Sofa", x, z, yaw);
        Material body = Paint(bodyHex, 0.3f);
        Material cush = Paint(cushionHex, 0.15f);

        Box("Base", t, new Vector3(0f, 0.22f, 0f), new Vector3(2.3f, 0.44f, 0.95f), body);
        Box("Back", t, new Vector3(0f, 0.72f, -0.38f), new Vector3(2.3f, 0.56f, 0.2f), body);
        Box("ArmL", t, new Vector3(-1.07f, 0.45f, 0f), new Vector3(0.16f, 0.7f, 0.95f), body);
        Box("ArmR", t, new Vector3(1.07f, 0.45f, 0f), new Vector3(0.16f, 0.7f, 0.95f), body);
        for (int i = -1; i <= 1; i++)
        {
            Box("Seat", t, new Vector3(i * 0.72f, 0.5f, 0.08f), new Vector3(0.7f, 0.14f, 0.7f), cush, false);
            Box("BackCushion", t, new Vector3(i * 0.72f, 0.78f, -0.22f), new Vector3(0.7f, 0.4f, 0.16f), cush, false);
        }
        Pillow(t, new Vector3(-0.85f, 0.72f, -0.05f), new Vector3(0.36f, 0.36f, 0.12f), "FFD23F", new Vector3(0f, 18f, 8f));
        Pillow(t, new Vector3(0.85f, 0.72f, -0.05f), new Vector3(0.36f, 0.36f, 0.12f), "FF6B8B", new Vector3(0f, -18f, -8f));
    }

    private static void Armchair(float x, float z, float yaw, string hex)
    {
        Transform t = Furn("Armchair", x, z, yaw);
        Material body = Paint(hex, 0.3f);
        Box("Base", t, new Vector3(0f, 0.22f, 0f), new Vector3(0.95f, 0.44f, 0.9f), body);
        Box("Back", t, new Vector3(0f, 0.68f, -0.37f), new Vector3(0.95f, 0.72f, 0.16f), body);
        Box("ArmL", t, new Vector3(-0.41f, 0.5f, 0.02f), new Vector3(0.13f, 0.6f, 0.84f), body);
        Box("ArmR", t, new Vector3(0.41f, 0.5f, 0.02f), new Vector3(0.13f, 0.6f, 0.84f), body);
        Box("Seat", t, new Vector3(0f, 0.5f, 0.06f), new Vector3(0.64f, 0.14f, 0.62f), Paint("FFF1D6", 0.15f), false);
    }

    private static void CoffeeTable(float x, float z, float yaw, string woodHex)
    {
        Transform t = Furn("CoffeeTable", x, z, yaw);
        Material wood = Paint(woodHex, 0.4f);
        Box("Top", t, new Vector3(0f, 0.4f, 0f), new Vector3(1.2f, 0.06f, 0.65f), wood);
        Box("Shelf", t, new Vector3(0f, 0.15f, 0f), new Vector3(1.1f, 0.03f, 0.55f), wood, false);
        foreach (float lx in new[] { -0.55f, 0.55f })
            foreach (float lz in new[] { -0.27f, 0.27f })
                Box("Leg", t, new Vector3(lx, 0.185f, lz), new Vector3(0.06f, 0.37f, 0.06f), wood, false);
        // Majalah warna-warni
        Box("Magazine", t, new Vector3(-0.3f, 0.44f, 0.05f), new Vector3(0.28f, 0.015f, 0.2f), Paint("E63946", 0.3f), false);
        Box("Magazine", t, new Vector3(-0.28f, 0.455f, 0.03f), new Vector3(0.26f, 0.015f, 0.19f), Paint("3A86FF", 0.3f), false);
    }

    private static void TvStand(float x, float z, float yaw, string room)
    {
        Transform t = Furn("TvStand", x, z, yaw);
        Material wood = Paint("5A3B28", 0.4f);
        Box("Body", t, new Vector3(0f, 0.25f, 0f), new Vector3(1.9f, 0.5f, 0.45f), wood);
        Box("DoorL", t, new Vector3(-0.45f, 0.25f, 0.228f), new Vector3(0.8f, 0.4f, 0.015f), Paint("6E4A33", 0.4f), false);
        Box("HandleL", t, new Vector3(-0.1f, 0.25f, 0.245f), new Vector3(0.03f, 0.14f, 0.02f), Gold, false);
        Drawer(t, "Drawer", new Vector3(0.48f, 0.25f, 0.24f), 0.82f, 0.4f, 0.38f, Paint("6E4A33", 0.4f), room, "Laci Meja TV");

        Box("TvBase", t, new Vector3(0f, 0.53f, 0f), new Vector3(0.4f, 0.05f, 0.25f), Paint("111111", 0.4f), false);
        Box("Tv", t, new Vector3(0f, 1.0f, 0f), new Vector3(1.4f, 0.8f, 0.06f), Paint("111111", 0.5f), false);
        Box("Screen", t, new Vector3(0f, 1.0f, 0.035f), new Vector3(1.3f, 0.7f, 0.01f), Emissive("2B6CFF", 1.1f), false);
        PointLight("TvGlow", t, new Vector3(x, 1.0f, z) + t.forward * 0.8f, new Color(0.4f, 0.6f, 1f), 0.8f, 4f);
    }

    private static void Bookshelf(float x, float z, float yaw, float w, float h, string woodHex)
    {
        Transform t = Furn("Bookshelf", x, z, yaw);
        Material wood = Paint(woodHex, 0.35f);
        const float d = 0.35f;
        Box("Back", t, new Vector3(0f, h / 2f, -d / 2f + 0.01f), new Vector3(w, h, 0.02f), wood);
        Box("SideL", t, new Vector3(-w / 2f + 0.02f, h / 2f, 0f), new Vector3(0.04f, h, d), wood);
        Box("SideR", t, new Vector3(w / 2f - 0.02f, h / 2f, 0f), new Vector3(0.04f, h, d), wood);
        int shelves = 5;
        for (int s = 0; s <= shelves; s++)
        {
            float y = 0.04f + (h - 0.08f) * s / shelves;
            Box("Shelf", t, new Vector3(0f, y, 0f), new Vector3(w - 0.08f, 0.03f, d), wood, s == 0);
            if (s < shelves)
                Books(t, new Vector3(-w / 2f + 0.06f, y + 0.015f, 0f), w - 0.12f, (h - 0.08f) / shelves - 0.08f, d - 0.12f, s + (int)(x * 7f));
        }
    }

    private static void DisplayCabinet(float x, float z, float yaw, string room)
    {
        Transform t = Furn("DisplayCabinet", x, z, yaw);
        Material wood = Paint("7B4B2A", 0.4f);
        Transform c = HollowCabinet(t, "Body", Vector3.zero, new Vector3(0.9f, 1.9f, 0.4f), wood, Paint("F1E3C8", 0.2f), 3);
        HingeDoor(t, "Door", new Vector3(-0.45f, 0.95f, 0.22f), 0.9f, 1.84f, matGlass, true, room, "Lemari Pajangan");
        // Pajangan di dalam
        Sph("Trophy", c, new Vector3(-0.2f, 0.5f, 0f), 0.16f, Gold);
        Box("Vase", c, new Vector3(0.2f, 0.58f, 0f), new Vector3(0.12f, 0.3f, 0.12f), Paint("E76F51", 0.5f), false);
        Box("Box", c, new Vector3(-0.2f, 1.18f, 0f), new Vector3(0.2f, 0.2f, 0.2f), Paint("3A86FF", 0.3f), false);
        Sph("Globe", c, new Vector3(0.2f, 1.28f, 0f), 0.22f, Paint("2A9D8F", 0.4f));
    }

    // ===================================================================
    //  Ruang makan
    // ===================================================================

    private static void DiningTable(float x, float z, float yaw)
    {
        Transform t = Furn("DiningTable", x, z, yaw);
        Material wood = Paint("8B5A2B", 0.45f);
        Box("Top", t, new Vector3(0f, 0.74f, 0f), new Vector3(2.0f, 0.06f, 1.0f), wood);
        foreach (float lx in new[] { -0.9f, 0.9f })
            foreach (float lz in new[] { -0.42f, 0.42f })
                Box("Leg", t, new Vector3(lx, 0.36f, lz), new Vector3(0.08f, 0.72f, 0.08f), wood, false);
        Box("Runner", t, new Vector3(0f, 0.775f, 0f), new Vector3(1.7f, 0.01f, 0.28f), Paint("E63946", 0.2f), false);
        Cyl("Bowl", t, new Vector3(0f, 0.8f, 0f), 0.3f, 0.07f, Paint("FFFFFF", 0.6f), false);
        Sph("Apple", t, new Vector3(-0.05f, 0.86f, 0.02f), 0.1f, Paint("E63946", 0.5f));
        Sph("Orange", t, new Vector3(0.06f, 0.86f, -0.02f), 0.1f, Paint("FF9F1C", 0.5f));
        Sph("Lime", t, new Vector3(0f, 0.9f, 0f), 0.09f, Paint("7BD43B", 0.5f));
    }

    private static void Chair(float x, float z, float yaw, string hex)
    {
        Transform t = Furn("Chair", x, z, yaw);
        Material wood = Paint("7A4A24", 0.4f);
        Box("Seat", t, new Vector3(0f, 0.45f, 0f), new Vector3(0.45f, 0.05f, 0.45f), Paint(hex, 0.3f));
        Box("Back", t, new Vector3(0f, 0.78f, -0.21f), new Vector3(0.45f, 0.55f, 0.04f), Paint(hex, 0.3f));
        foreach (float lx in new[] { -0.19f, 0.19f })
            foreach (float lz in new[] { -0.19f, 0.19f })
                Box("Leg", t, new Vector3(lx, 0.21f, lz), new Vector3(0.04f, 0.42f, 0.04f), wood, false);
    }

    private static void Buffet(float x, float z, float yaw, string room)
    {
        Transform t = Furn("Buffet", x, z, yaw);
        Material wood = Paint("A0652E", 0.4f);
        HollowCabinet(t, "Body", Vector3.zero, new Vector3(1.8f, 0.85f, 0.45f), wood, Paint("F1E3C8", 0.2f), 1);
        HingeDoor(t, "DoorL", new Vector3(-0.9f, 0.43f, 0.24f), 0.9f, 0.8f, Paint("B87438", 0.4f), true, room, "Buffet (kiri)");
        HingeDoor(t, "DoorR", new Vector3(0.9f, 0.43f, 0.24f), 0.9f, 0.8f, Paint("B87438", 0.4f), false, room, "Buffet (kanan)");
        Box("TopSlab", t, new Vector3(0f, 0.87f, 0f), new Vector3(1.9f, 0.04f, 0.5f), Paint("6B3E1B", 0.5f));
        // Vas bunga
        Cyl("Vase", t, new Vector3(-0.6f, 1.0f, 0f), 0.16f, 0.26f, Paint("3A86FF", 0.6f), false);
        Sph("Flower", t, new Vector3(-0.62f, 1.2f, 0f), 0.14f, Paint("FF4D6D", 0.3f));
        Sph("Flower", t, new Vector3(-0.55f, 1.17f, 0.03f), 0.12f, Paint("FFD23F", 0.3f));
        Sph("Flower", t, new Vector3(-0.66f, 1.15f, -0.03f), 0.12f, Paint("FFFFFF", 0.3f));
        AddKeySpot(t.position + t.right * 0.4f + Vector3.up * 0.92f, room, "atas Buffet");
    }

    private static void ShoeCabinet(float x, float z, float yaw, string room)
    {
        Transform t = Furn("ShoeCabinet", x, z, yaw);
        HollowCabinet(t, "Body", Vector3.zero, new Vector3(1.0f, 1.0f, 0.35f), Paint("D9D2C5", 0.3f), Paint("F1E3C8", 0.2f), 2);
        HingeDoor(t, "Door", new Vector3(-0.5f, 0.5f, 0.19f), 1.0f, 0.96f, Paint("4E8FD4", 0.4f), true, room, "Rak Sepatu");
        Box("Top", t, new Vector3(0f, 1.02f, 0f), new Vector3(1.04f, 0.04f, 0.38f), Paint("8B5A2B", 0.4f));
        // Sepasang sepatu di atas
        Box("ShoeL", t, new Vector3(-0.2f, 1.08f, 0.02f), new Vector3(0.1f, 0.08f, 0.26f), Paint("E63946", 0.3f), false);
        Box("ShoeR", t, new Vector3(-0.06f, 1.08f, 0.02f), new Vector3(0.1f, 0.08f, 0.26f), Paint("E63946", 0.3f), false);
    }

    // ===================================================================
    //  Kamar tidur
    // ===================================================================

    private static void Bed(float x, float z, float yaw, string blanketHex)
    {
        Transform t = Furn("Bed", x, z, yaw);
        Material wood = Paint("7A4A24", 0.4f);
        Box("Frame", t, new Vector3(0f, 0.2f, 0f), new Vector3(1.7f, 0.3f, 2.1f), wood);
        Box("Mattress", t, new Vector3(0f, 0.42f, 0.05f), new Vector3(1.6f, 0.2f, 1.95f), Paint("FFF6E5", 0.1f));
        Box("Blanket", t, new Vector3(0f, 0.54f, 0.4f), new Vector3(1.64f, 0.07f, 1.25f), Paint(blanketHex, 0.1f), false);
        Box("BlanketFold", t, new Vector3(0f, 0.56f, -0.2f), new Vector3(1.64f, 0.09f, 0.2f), Paint("FFFFFF", 0.1f), false);
        Box("Pillow", t, new Vector3(-0.4f, 0.56f, -0.82f), new Vector3(0.6f, 0.14f, 0.34f), Paint("FFE0F0", 0.1f), false);
        Box("Pillow", t, new Vector3(0.4f, 0.56f, -0.82f), new Vector3(0.6f, 0.14f, 0.34f), Paint("FFFFFF", 0.1f), false);
        Box("Headboard", t, new Vector3(0f, 0.7f, -1.04f), new Vector3(1.8f, 1.0f, 0.1f), Paint("5E3719", 0.4f));
        Box("Footboard", t, new Vector3(0f, 0.35f, 1.04f), new Vector3(1.7f, 0.3f, 0.08f), wood, false);
    }

    private static void Nightstand(float x, float z, float yaw, string room)
    {
        Transform t = Furn("Nightstand", x, z, yaw);
        Box("Body", t, new Vector3(0f, 0.25f, 0f), new Vector3(0.5f, 0.5f, 0.45f), Paint("A0652E", 0.4f));
        Drawer(t, "Drawer", new Vector3(0f, 0.33f, 0.24f), 0.42f, 0.18f, 0.36f, Paint("C07B45", 0.4f), room, "Laci Meja Nakas");
        Box("DrawerLow", t, new Vector3(0f, 0.12f, 0.232f), new Vector3(0.42f, 0.18f, 0.015f), Paint("C07B45", 0.4f), false);
        TableLamp(t, new Vector3(0f, 0.5f, 0f), "FFC2D1");
    }

    private static void Wardrobe(float x, float z, float yaw, string room)
    {
        Transform t = Furn("Wardrobe", x, z, yaw);
        Material body = Paint("B07A45", 0.4f);
        Material door = Paint("CF9A5F", 0.4f);
        Transform c = HollowCabinet(t, "Body", Vector3.zero, new Vector3(1.8f, 2.2f, 0.6f), body, Paint("F1E3C8", 0.2f), 0);

        // Tiang gantungan + baju warna-warni
        Cyl("Rod", c, new Vector3(0f, 1.9f, 0f), 0.03f, 1.6f, Paint("C0C4CC", 0.7f), false, new Vector3(0f, 0f, 90f));
        string[] cloth = { "E63946", "3A86FF", "FFD23F", "2A9D8F", "8338EC", "FF7096", "F4A261" };
        for (int i = 0; i < 7; i++)
            Box("Cloth", c, new Vector3(-0.66f + i * 0.22f, 1.45f, 0f), new Vector3(0.08f, 0.8f, 0.4f), Paint(cloth[i], 0.2f), false);

        HingeDoor(t, "DoorL", new Vector3(-0.9f, 1.1f, 0.32f), 0.9f, 2.14f, door, true, room, "Lemari Pakaian (kiri)");
        HingeDoor(t, "DoorR", new Vector3(0.9f, 1.1f, 0.32f), 0.9f, 2.14f, door, false, room, "Lemari Pakaian (kanan)");
    }

    private static void Desk(float x, float z, float yaw, string room)
    {
        Transform t = Furn("Desk", x, z, yaw);
        Material wood = Paint("6FA8DC", 0.4f);
        Box("Top", t, new Vector3(0f, 0.74f, 0f), new Vector3(1.5f, 0.05f, 0.65f), wood);
        Box("Pedestal", t, new Vector3(-0.58f, 0.36f, 0f), new Vector3(0.32f, 0.72f, 0.6f), Paint("5B93C9", 0.4f));
        Box("LegR", t, new Vector3(0.7f, 0.36f, 0f), new Vector3(0.05f, 0.72f, 0.6f), wood, false);
        Drawer(t, "Drawer", new Vector3(-0.58f, 0.55f, 0.315f), 0.28f, 0.22f, 0.4f, Paint("86B6E6", 0.4f), room, "Laci Meja Kerja");
        Box("DrawerLow", t, new Vector3(-0.58f, 0.22f, 0.308f), new Vector3(0.28f, 0.3f, 0.015f), Paint("86B6E6", 0.4f), false);

        // Laptop
        Box("LaptopBase", t, new Vector3(0.15f, 0.775f, 0.05f), new Vector3(0.36f, 0.015f, 0.25f), Paint("C0C4CC", 0.6f), false);
        Prim(PrimitiveType.Cube, "LaptopScreen", t, new Vector3(0.15f, 0.88f, -0.07f), new Vector3(0.36f, 0.22f, 0.01f),
            Emissive("9EC8FF", 1.0f), false, new Vector3(-12f, 0f, 0f));
        TableLamp(t, new Vector3(0.55f, 0.765f, -0.18f), "FFE9A8");
        // Buku & pensil
        Box("Notebook", t, new Vector3(-0.1f, 0.775f, 0.12f), new Vector3(0.2f, 0.02f, 0.28f), Paint("F4A261", 0.3f), false);
    }

    private static void OfficeChair(float x, float z, float yaw, string hex)
    {
        Transform t = Furn("OfficeChair", x, z, yaw);
        Material m = Paint(hex, 0.3f);
        Cyl("Base", t, new Vector3(0f, 0.05f, 0f), 0.5f, 0.05f, Paint("2D2D2D", 0.4f));
        Cyl("Pole", t, new Vector3(0f, 0.25f, 0f), 0.06f, 0.4f, Paint("2D2D2D", 0.4f), false);
        Box("Seat", t, new Vector3(0f, 0.48f, 0f), new Vector3(0.5f, 0.08f, 0.5f), m);
        Box("Back", t, new Vector3(0f, 0.85f, -0.23f), new Vector3(0.5f, 0.62f, 0.07f), m);
    }
}
