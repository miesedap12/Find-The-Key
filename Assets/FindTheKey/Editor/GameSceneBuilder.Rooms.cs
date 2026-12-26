using UnityEngine;

/// <summary>Penempatan perabotan di tiap ruangan.</summary>
public static partial class GameSceneBuilder
{
    private static void BuildAllRooms()
    {
        BuildBedroom();
        BuildBathroom();
        BuildKitchen();
        BuildHall();
        BuildLiving();
        BuildDining();
    }

    // ===================================================================
    private static void BuildBedroom()
    {
        string room = RoomNames[BED];

        // Kepala ranjang menempel di dinding barat
        Bed(-8.75f, -6.3f, 90f, "FF8FAB");
        Nightstand(-9.62f, -5.1f, 90f, room);
        Wardrobe(-2.45f, -3.8f, 270f, room);
        Desk(-3.6f, -7.5f, 0f, room);
        OfficeChair(-3.6f, -6.5f, 180f, "3A86FF");
        Bookshelf(-8.6f, -1.33f, 180f, 1.8f, 1.9f, "8B5A2B");
        Rug("BedRug", -5.8f, -4.0f, 3.4f, 2.4f, "E56B8F", "F7A8C0");
        Plant(-9.4f, -1.7f, 1.1f);
        Plant(-2.6f, -1.7f, 1.0f, "3A86FF");

        Painting(-3.6f, 1.7f, -7.82f, 0f, 1.0f, 0.7f, "7A4A24", "FFD166", "EF476F");
        Painting(-9.82f, 1.9f, -6.3f, 90f, 1.3f, 0.6f, "5E3719", "8ECAE6", "FB8500");

        CeilingLight(-6f, -4.5f, "FFF3C4", new Color(1f, 0.86f, 0.72f));
    }

    // ===================================================================
    private static void BuildBathroom()
    {
        string room = RoomNames[BATH];

        Bathtub(-1.47f, -6.95f, 0f);
        Toilet(1.5f, -6.8f, 270f);
        Vanity(1.6f, -4.2f, 270f, room);
        WashingMachine(-1.55f, -3.2f, 90f);
        Rug("BathMat", 0f, -2.6f, 1.3f, 0.8f, "FF8FAB", "FFC2D4");

        Transform basket = Furn("LaundryBasket", -1.5f, -2.0f);
        Cyl("Basket", basket, new Vector3(0f, 0.25f, 0f), 0.4f, 0.5f, Paint("F4A261", 0.3f));
        Box("Towel", basket, new Vector3(0f, 0.52f, 0f), new Vector3(0.3f, 0.06f, 0.3f), Paint("FFFFFF", 0.1f), false);

        CeilingLight(0f, -4.5f, "EAFBFF", new Color(0.85f, 0.95f, 1f), 1.5f, 6.5f);
    }

    // ===================================================================
    private static void BuildKitchen()
    {
        string room = RoomNames[KIT];
        const string cab = "7FC8A9";

        Fridge(2.6f, -7.5f, 0f, room);
        KitchenBase(3.45f, -7.55f, 0.9f, cab, room, "Kabinet Dapur (kiri)");
        KitchenBase(4.45f, -7.55f, 1.1f, cab, room, null);
        SinkUnit(5.8f, -7.55f, 1.6f, cab);
        Stove(7.0f, -7.55f);
        KitchenBase(7.85f, -7.55f, 0.9f, cab, room, "Kabinet Dapur (kanan)");
        KitchenBase(9.05f, -7.55f, 1.5f, cab, room, null);

        // Meja kerja (counter) di atas lemari, dengan celah untuk kompor
        Material top = Paint("F2E8D5", 0.55f);
        Box("CounterTopL", furnitureRoot, new Vector3(4.8f, 0.88f, -7.53f), new Vector3(3.6f, 0.04f, 0.64f), top);
        Box("CounterTopR", furnitureRoot, new Vector3(8.6f, 0.88f, -7.53f), new Vector3(2.4f, 0.04f, 0.64f), top);
        Microwave(8.8f, -7.55f);

        UpperCabinet(3.85f, -7.675f, 1.7f);
        UpperCabinet(8.65f, -7.675f, 2.3f);

        Island(6.2f, -4.4f, 0f, room);
        Stool(5.5f, -3.2f, "FF9F1C");
        Stool(6.2f, -3.2f, "3A86FF");
        Stool(6.9f, -3.2f, "E63946");

        Transform bin = Furn("TrashBin", 9.5f, -1.7f);
        Cyl("Bin", bin, new Vector3(0f, 0.3f, 0f), 0.4f, 0.6f, Paint("9AA5B1", 0.5f));
        Rug("KitchenRug", 6.2f, -6.3f, 4.4f, 1.0f, "E63946", "FF8A8A");
        Plant(9.45f, -2.2f, 1.0f, "FFD23F");
        Painting(2.18f, 1.7f, -4.5f, 90f, 1.0f, 0.7f, "FFFFFF", "FFB703", "E63946");

        CeilingLight(6.2f, -4.4f, "FFF6D0", new Color(1f, 0.92f, 0.75f), 1.8f, 9f);
        PointLight("StoveLight", furnitureRoot, new Vector3(7f, 2.2f, -6.5f), new Color(1f, 0.9f, 0.7f), 0.8f, 4f);
    }

    // ===================================================================
    private static void BuildHall()
    {
        string room = RoomNames[HALL];

        ConsoleTable(-8.0f, -0.675f, 0f, room);
        CoatRack(9.4f, 0.4f);
        Plant(9.3f, -0.5f, 0.9f);
        Plant(-9.4f, 0.45f, 0.9f, "3A86FF");
        Rug("Runner", 0f, 0f, 17.5f, 1.0f, "7B1E3A", "C0394F");

        foreach (float px in new[] { -8.5f, -2.5f, 3.0f, 8.5f })
            Painting(px, 1.7f, 0.82f, 180f, 0.8f, 0.6f, "FFFFFF", "A8DADC", "E63946");
        foreach (float px in new[] { -2.5f, 2.0f, 8.0f })
            Painting(px, 1.7f, -0.82f, 0f, 0.8f, 0.6f, "FFFFFF", "FFE8A3", "3A86FF");

        foreach (float lx in new[] { -7f, 0f, 7f })
            CeilingLight(lx, 0f, "FFD9A0", new Color(1f, 0.75f, 0.45f), 1.1f, 6f);
    }

    // ===================================================================
    private static void BuildLiving()
    {
        string room = RoomNames[LIV];

        TvStand(-4.5f, 7.625f, 180f, room);
        Sofa(-4.5f, 3.4f, 0f, "2A9D8F", "57CCB9");
        CoffeeTable(-4.5f, 5.2f, 0f, "A0652E");
        AddKeySpot(new Vector3(-4.5f, 0.45f, 5.2f), room, "atas Meja Kopi");
        Armchair(-8.2f, 4.8f, 90f, "F4A261");
        Armchair(-0.8f, 4.8f, 270f, "F4A261");
        Rug("LivingRug", -4.5f, 4.9f, 5.0f, 3.4f, "E76F51", "F4A261");

        Bookshelf(-8.3f, 1.325f, 0f, 1.8f, 1.9f, "8B5A2B");
        DisplayCabinet(2.65f, 6.9f, 270f, room);

        Plant(-9.4f, 7.4f, 1.2f);
        Plant(2.4f, 2.0f, 1.0f, "8338EC");
        FloorLamp(1.5f, 7.3f);
        FloorLamp(-9.3f, 2.3f);

        Painting(2.82f, 1.7f, 2.3f, 270f, 0.9f, 0.7f, "7A4A24", "CDB4DB", "FFAFCC");
        Painting(-1.6f, 1.7f, 1.18f, 0f, 1.1f, 0.8f, "FFFFFF", "BDE0FE", "FFC8DD");

        CeilingLight(-4.5f, 4.5f, "FFE9C8", new Color(1f, 0.85f, 0.65f), 1.8f, 10f);
        CeilingLight(-8f, 6.5f, "FFE9C8", new Color(1f, 0.85f, 0.65f), 0.9f, 6f);
        CeilingLight(0.5f, 5.5f, "FFE9C8", new Color(1f, 0.85f, 0.65f), 0.9f, 6f);
    }

    // ===================================================================
    private static void BuildDining()
    {
        string room = RoomNames[DIN];

        DiningTable(7.2f, 4.6f, 0f);
        Chair(6.7f, 3.55f, 0f, "E63946");
        Chair(7.7f, 3.55f, 0f, "FFD23F");
        Chair(6.7f, 5.65f, 180f, "3A86FF");
        Chair(7.7f, 5.65f, 180f, "2A9D8F");
        Chair(5.6f, 4.6f, 90f, "FF9F1C");
        Chair(8.8f, 4.6f, 270f, "8338EC");
        Rug("DiningRug", 7.2f, 4.6f, 3.6f, 2.6f, "1B7F8C", "3FB5C0");

        Buffet(8.4f, 1.375f, 0f, room);
        ShoeCabinet(4.4f, 7.675f, 180f, room);
        Rug("Doormat", 6.5f, 7.2f, 1.5f, 0.8f, "F2C14E", "F7D774");

        Plant(9.4f, 7.3f, 1.2f);
        Plant(3.5f, 1.7f, 1.0f, "FF8FAB");
        Painting(9.82f, 1.7f, 6.5f, 270f, 1.0f, 0.7f, "7A4A24", "FFE8A3", "3A86FF");
        Painting(9.82f, 1.7f, 2.0f, 270f, 0.7f, 0.5f, "FFFFFF", "BDE0FE", "FF8FAB");

        CeilingLight(7.2f, 4.6f, "FFE9A8", new Color(1f, 0.88f, 0.65f), 1.8f, 9f);
    }
}
