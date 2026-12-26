using UnityEngine;

/// <summary>Perabotan dapur, kamar mandi, dan lorong.</summary>
public static partial class GameSceneBuilder
{
    // ===================================================================
    //  Dapur
    // ===================================================================

    private static void Fridge(float x, float z, float yaw, string room)
    {
        Transform t = Furn("Fridge", x, z, yaw);
        Material white = Paint("F2F5F7", 0.6f);
        HollowCabinet(t, "Body", Vector3.zero, new Vector3(0.75f, 1.85f, 0.7f), white, Paint("DDEBF2", 0.3f), 4);
        HingeDoor(t, "Door", new Vector3(-0.375f, 0.925f, 0.37f), 0.75f, 1.81f, Paint("E9EEF1", 0.7f), true, room, "Kulkas");
        Box("FreezerLine", t, new Vector3(0f, 1.35f, 0.395f), new Vector3(0.74f, 0.015f, 0.01f), Paint("9AA5B1", 0.5f), false);
    }

    /// <summary>Lemari dapur bawah. label != null: berongga dan pintunya bisa dibuka; selain itu padat.</summary>
    private static void KitchenBase(float x, float z, float w, string hex, string room, string label)
    {
        Transform t = Furn("KitchenBase", x, z);
        Material body = Paint(hex, 0.3f);
        const float h = 0.86f;
        const float d = 0.6f;

        if (label != null)
        {
            HollowCabinet(t, "Body", Vector3.zero, new Vector3(w, h, d), body, Paint("EADDC4", 0.2f), 1);
            HingeDoor(t, "Door", new Vector3(-w / 2f + 0.02f, h / 2f, d / 2f + 0.02f), w - 0.04f, h - 0.04f, body, true, room, label);
        }
        else
        {
            Box("Body", t, new Vector3(0f, h / 2f, 0f), new Vector3(w, h, d), body);
            int panels = Mathf.Max(1, Mathf.RoundToInt(w / 0.6f));
            float pw = w / panels;
            for (int i = 0; i < panels; i++)
            {
                float px = -w / 2f + pw * (i + 0.5f);
                Box("Front", t, new Vector3(px, h / 2f, d / 2f + 0.008f), new Vector3(pw - 0.05f, h - 0.1f, 0.016f), Paint(hex, 0.45f), false);
                Box("Handle", t, new Vector3(px + pw * 0.3f, h / 2f + 0.2f, d / 2f + 0.025f), new Vector3(0.03f, 0.14f, 0.03f), Gold, false);
            }
        }
    }

    private static void SinkUnit(float x, float z, float w, string hex)
    {
        KitchenBase(x, z, w, hex, null, null);
        Transform t = Furn("Sink", x, z);
        Box("Basin", t, new Vector3(0f, 0.9f, 0f), new Vector3(0.7f, 0.01f, 0.4f), Paint("8E9AA6", 0.8f), false);
        Cyl("Faucet", t, new Vector3(0f, 1.05f, -0.22f), 0.04f, 0.3f, Paint("C0C4CC", 0.8f), false);
        Box("Spout", t, new Vector3(0f, 1.18f, -0.12f), new Vector3(0.03f, 0.03f, 0.2f), Paint("C0C4CC", 0.8f), false);
    }

    private static void Stove(float x, float z)
    {
        Transform t = Furn("Stove", x, z);
        Box("Body", t, new Vector3(0f, 0.43f, 0f), new Vector3(0.8f, 0.86f, 0.6f), Paint("E6E8EB", 0.6f));
        Box("Plate", t, new Vector3(0f, 0.875f, 0f), new Vector3(0.8f, 0.03f, 0.6f), Paint("202226", 0.7f));
        foreach (float bx in new[] { -0.18f, 0.18f })
            foreach (float bz in new[] { -0.12f, 0.12f })
                Cyl("Burner", t, new Vector3(bx, 0.9f, bz), 0.17f, 0.015f, Paint("0B0B0D", 0.5f), false);
        Box("OvenDoor", t, new Vector3(0f, 0.38f, 0.307f), new Vector3(0.7f, 0.5f, 0.015f), Paint("2A2D33", 0.8f), false);
        Box("OvenGlass", t, new Vector3(0f, 0.4f, 0.317f), new Vector3(0.5f, 0.28f, 0.01f), Paint("101114", 0.9f), false);
        Box("OvenHandle", t, new Vector3(0f, 0.66f, 0.33f), new Vector3(0.55f, 0.03f, 0.03f), Paint("C0C4CC", 0.8f), false);
        for (int i = 0; i < 4; i++)
            Cyl("Knob", t, new Vector3(-0.27f + i * 0.18f, 0.78f, 0.31f), 0.05f, 0.03f, Paint("E63946", 0.4f), false, new Vector3(90f, 0f, 0f));

        // Cerobong asap
        Box("Hood", t, new Vector3(0f, 1.85f, -0.12f), new Vector3(0.8f, 0.12f, 0.45f), Paint("B0B7BF", 0.7f));
        Box("Chimney", t, new Vector3(0f, 2.45f, -0.2f), new Vector3(0.3f, 1.1f, 0.25f), Paint("B0B7BF", 0.7f));
    }

    private static void UpperCabinet(float x, float z, float w)
    {
        Transform t = Furn("UpperCabinet", x, z);
        Material m = Paint("5FB39B", 0.35f);
        Box("Body", t, new Vector3(0f, 1.9f, 0f), new Vector3(w, 0.7f, 0.35f), m);
        int panels = Mathf.Max(1, Mathf.RoundToInt(w / 0.6f));
        float pw = w / panels;
        for (int i = 0; i < panels; i++)
        {
            float px = -w / 2f + pw * (i + 0.5f);
            Box("Front", t, new Vector3(px, 1.9f, 0.18f), new Vector3(pw - 0.05f, 0.62f, 0.016f), Paint("78C7B0", 0.45f), false);
            Box("Handle", t, new Vector3(px + pw * 0.3f, 1.65f, 0.2f), new Vector3(0.03f, 0.12f, 0.03f), Gold, false);
        }
    }

    private static void Island(float x, float z, float yaw, string room)
    {
        Transform t = Furn("Island", x, z, yaw);
        Box("Body", t, new Vector3(0f, 0.45f, 0f), new Vector3(2.0f, 0.9f, 0.9f), Paint("7FC8A9", 0.35f));
        Box("Top", t, new Vector3(0f, 0.92f, 0f), new Vector3(2.15f, 0.05f, 1.05f), Paint("F2E8D5", 0.55f));
        Box("PanelL", t, new Vector3(-0.5f, 0.45f, 0.458f), new Vector3(0.8f, 0.7f, 0.016f), Paint("9AD9BE", 0.4f), false);
        Drawer(t, "Drawer", new Vector3(0.5f, 0.5f, 0.465f), 0.8f, 0.3f, 0.4f, Paint("9AD9BE", 0.4f), room, "Laci Meja Dapur");
        Box("PanelLow", t, new Vector3(0.5f, 0.2f, 0.458f), new Vector3(0.8f, 0.3f, 0.016f), Paint("9AD9BE", 0.4f), false);

        // Mangkuk buah
        Cyl("Bowl", t, new Vector3(-0.55f, 0.98f, 0f), 0.32f, 0.08f, Paint("FFFFFF", 0.6f), false);
        Sph("Banana", t, new Vector3(-0.58f, 1.04f, 0.02f), 0.1f, Paint("FFE135", 0.5f));
        Sph("Apple", t, new Vector3(-0.5f, 1.05f, -0.03f), 0.1f, Paint("E63946", 0.5f));
        Sph("Lime", t, new Vector3(-0.55f, 1.04f, 0.02f), 0.09f, Paint("7BD43B", 0.5f));
        AddKeySpot(t.position + t.right * 0.5f + Vector3.up * 0.98f, room, "atas Meja Dapur");
    }

    private static void Stool(float x, float z, string hex)
    {
        Transform t = Furn("Stool", x, z);
        Cyl("Seat", t, new Vector3(0f, 0.65f, 0f), 0.36f, 0.07f, Paint(hex, 0.3f));
        Cyl("Leg", t, new Vector3(0f, 0.32f, 0f), 0.06f, 0.64f, Paint("2D2D2D", 0.5f), false);
        Cyl("Foot", t, new Vector3(0f, 0.02f, 0f), 0.34f, 0.04f, Paint("2D2D2D", 0.5f), false);
    }

    private static void Microwave(float x, float z)
    {
        Transform t = Furn("Microwave", x, z);
        Box("Body", t, new Vector3(0f, 1.04f, 0f), new Vector3(0.5f, 0.28f, 0.34f), Paint("D8DCE0", 0.6f), false);
        Box("Window", t, new Vector3(-0.07f, 1.04f, 0.175f), new Vector3(0.28f, 0.2f, 0.01f), Paint("15171A", 0.9f), false);
        Box("Panel", t, new Vector3(0.17f, 1.04f, 0.175f), new Vector3(0.1f, 0.2f, 0.01f), Paint("3A3F47", 0.5f), false);
    }

    // ===================================================================
    //  Kamar mandi
    // ===================================================================

    private static void Toilet(float x, float z, float yaw)
    {
        Transform t = Furn("Toilet", x, z, yaw);
        Material white = Paint("FFFFFF", 0.8f);
        Box("Pedestal", t, new Vector3(0f, 0.2f, -0.05f), new Vector3(0.3f, 0.4f, 0.4f), white);
        Prim(PrimitiveType.Cylinder, "Bowl", t, new Vector3(0f, 0.42f, 0.08f), new Vector3(0.4f, 0.03f, 0.46f), white, true, Vector3.zero);
        Box("Tank", t, new Vector3(0f, 0.6f, -0.26f), new Vector3(0.42f, 0.45f, 0.18f), white);
        Cyl("Flush", t, new Vector3(0f, 0.85f, -0.26f), 0.06f, 0.03f, Paint("C0C4CC", 0.8f), false);
    }

    private static void Bathtub(float x, float z, float yaw)
    {
        Transform t = Furn("Bathtub", x, z, yaw);
        Box("Body", t, new Vector3(0f, 0.3f, 0f), new Vector3(0.75f, 0.6f, 1.8f), Paint("FFFFFF", 0.8f));
        Box("Water", t, new Vector3(0f, 0.605f, 0.05f), new Vector3(0.6f, 0.01f, 1.62f), Paint("7FD4F5", 0.9f), false);
        Cyl("Faucet", t, new Vector3(0f, 0.75f, -0.8f), 0.05f, 0.2f, Paint("C0C4CC", 0.8f), false, new Vector3(0f, 0f, 0f));
        Sph("Duck", t, new Vector3(0.1f, 0.66f, 0.3f), 0.14f, Paint("FFE135", 0.5f));
        Sph("DuckHead", t, new Vector3(0.1f, 0.75f, 0.35f), 0.08f, Paint("FFE135", 0.5f));
    }

    private static void Vanity(float x, float z, float yaw, string room)
    {
        Transform t = Furn("Vanity", x, z, yaw);
        Material body = Paint("F6EBD9", 0.35f);
        HollowCabinet(t, "Body", Vector3.zero, new Vector3(1.0f, 0.8f, 0.5f), body, Paint("EADDC4", 0.2f), 0);
        HingeDoor(t, "Door", new Vector3(-0.5f, 0.4f, 0.27f), 1.0f, 0.76f, Paint("F2D7B5", 0.4f), true, room, "Lemari Wastafel");
        Box("Top", t, new Vector3(0f, 0.82f, 0f), new Vector3(1.06f, 0.04f, 0.54f), Paint("FFFFFF", 0.8f));
        Cyl("Basin", t, new Vector3(0f, 0.845f, 0.02f), 0.36f, 0.02f, Paint("DDE8EE", 0.9f), false);
        Cyl("Faucet", t, new Vector3(0f, 0.95f, -0.2f), 0.04f, 0.2f, Paint("C0C4CC", 0.8f), false);
        // Cermin berbingkai kuning
        Box("MirrorFrame", t, new Vector3(0f, 1.6f, -0.24f), new Vector3(0.92f, 0.82f, 0.03f), Paint("FFC857", 0.5f), false);
        Box("Mirror", t, new Vector3(0f, 1.6f, -0.222f), new Vector3(0.82f, 0.72f, 0.01f), Paint("CFEFFF", 0.95f), false);
    }

    private static void WashingMachine(float x, float z, float yaw)
    {
        Transform t = Furn("WashingMachine", x, z, yaw);
        Box("Body", t, new Vector3(0f, 0.45f, 0f), new Vector3(0.6f, 0.9f, 0.6f), Paint("F4F6F8", 0.6f));
        Cyl("Door", t, new Vector3(0f, 0.45f, 0.305f), 0.38f, 0.03f, Paint("7FB4D6", 0.9f), false, new Vector3(90f, 0f, 0f));
        Cyl("Knob", t, new Vector3(0.2f, 0.8f, 0.305f), 0.07f, 0.03f, Paint("E63946", 0.4f), false, new Vector3(90f, 0f, 0f));
        Box("Display", t, new Vector3(-0.1f, 0.8f, 0.305f), new Vector3(0.2f, 0.06f, 0.01f), Emissive("38E8A8", 1f), false);
    }

    // ===================================================================
    //  Lorong
    // ===================================================================

    private static void ConsoleTable(float x, float z, float yaw, string room)
    {
        Transform t = Furn("ConsoleTable", x, z, yaw);
        Material wood = Paint("C9863F", 0.4f);
        Box("Top", t, new Vector3(0f, 0.8f, 0f), new Vector3(1.2f, 0.05f, 0.35f), wood);
        Box("Body", t, new Vector3(0f, 0.66f, 0f), new Vector3(1.1f, 0.22f, 0.33f), Paint("B07334", 0.4f));
        Drawer(t, "Drawer", new Vector3(0f, 0.66f, 0.175f), 1.0f, 0.2f, 0.28f, Paint("D89A52", 0.4f), room, "Laci Meja Lorong");
        foreach (float lx in new[] { -0.54f, 0.54f })
            Box("Leg", t, new Vector3(lx, 0.34f, 0f), new Vector3(0.05f, 0.68f, 0.3f), wood, false);
        Box("Shelf", t, new Vector3(0f, 0.2f, 0f), new Vector3(1.05f, 0.03f, 0.3f), wood, false);

        Cyl("Vase", t, new Vector3(-0.4f, 0.97f, 0f), 0.14f, 0.28f, Paint("FF6B8B", 0.6f), false);
        Sph("Flower", t, new Vector3(-0.4f, 1.17f, 0f), 0.16f, Paint("FFD23F", 0.3f));
        TableLamp(t, new Vector3(0.4f, 0.825f, 0f), "FFD1A0");
        // Cermin di dinding
        Box("MirrorFrame", t, new Vector3(0f, 1.55f, -0.15f), new Vector3(0.9f, 0.7f, 0.03f), Paint("E3B23C", 0.7f), false);
        Box("Mirror", t, new Vector3(0f, 1.55f, -0.132f), new Vector3(0.8f, 0.6f, 0.01f), Paint("CFEFFF", 0.95f), false);
    }

    private static void CoatRack(float x, float z)
    {
        Transform t = Furn("CoatRack", x, z);
        Cyl("Base", t, new Vector3(0f, 0.02f, 0f), 0.4f, 0.04f, Paint("4A3526", 0.4f));
        Cyl("Pole", t, new Vector3(0f, 0.9f, 0f), 0.05f, 1.8f, Paint("4A3526", 0.4f));
        for (int i = 0; i < 4; i++)
        {
            float a = i * 90f * Mathf.Deg2Rad;
            Box("Hook", t, new Vector3(Mathf.Cos(a) * 0.1f, 1.7f, Mathf.Sin(a) * 0.1f), new Vector3(0.14f, 0.03f, 0.03f), Paint("4A3526", 0.4f), false);
        }
        Box("Coat", t, new Vector3(0.12f, 1.35f, 0f), new Vector3(0.1f, 0.6f, 0.3f), Paint("E63946", 0.2f), false);
        Box("Coat", t, new Vector3(-0.12f, 1.4f, 0f), new Vector3(0.1f, 0.55f, 0.3f), Paint("3A86FF", 0.2f), false);
        Sph("Hat", t, new Vector3(0f, 1.82f, 0f), 0.2f, Paint("FFD23F", 0.2f));
    }
}
