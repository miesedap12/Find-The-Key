using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Membangun seluruh scene "Find The Key" otomatis: rumah 6 ruangan berwarna lengkap dengan
/// perabotan, kunci tersembunyi, pintu keluar, pemain, pencahayaan, efek visual, dan UI.
/// Menu: Tools > Find The Key > Build Game Scene
///
/// File ini (Core): alur utama + helper material, tekstur, dan primitif.
/// </summary>
public static partial class GameSceneBuilder
{
    private const string Root = "Assets/FindTheKey";
    private const string ScenePath = Root + "/Scenes/MainGame.unity";
    private const string MatDir = Root + "/Materials";
    private const string TexDir = Root + "/Textures";
    private const float WallH = 3f;

    // Indeks ruangan
    private const int BED = 0, BATH = 1, KIT = 2, HALL = 3, LIV = 4, DIN = 5;

    private static readonly string[] RoomNames =
        { "Kamar Tidur", "Kamar Mandi", "Dapur", "Lorong", "Ruang Tamu", "Ruang Makan" };

    // (xMin, zMin, xMax, zMax)
    private static readonly Vector4[] RoomRects =
    {
        new Vector4(-10f, -8f, -2f, -1f),
        new Vector4(-2f, -8f, 2f, -1f),
        new Vector4(2f, -8f, 10f, -1f),
        new Vector4(-10f, -1f, 10f, 1f),
        new Vector4(-10f, 1f, 3f, 8f),
        new Vector4(3f, 1f, 10f, 8f),
    };

    private static Scene scene;
    private static Transform houseRoot;
    private static Transform furnitureRoot;
    private static readonly Dictionary<string, Material> matCache = new Dictionary<string, Material>();
    private static readonly List<Searchable> searchables = new List<Searchable>();
    private static readonly List<KeySpot> keySpots = new List<KeySpot>();

    private static Texture2D texWood, texTile, texSmallTile, texCarpet, texGrass;
    private static Material matGlass;

    // ===================================================================
    //  Alur utama
    // ===================================================================

    [MenuItem("Tools/Find The Key/Build Game Scene")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        try
        {
            ShowProgress("Menyiapkan folder...", 0.05f);
            PrepareFolders();
            scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            matCache.Clear();
            searchables.Clear();
            keySpots.Clear();

            ShowProgress("Membuat tekstur...", 0.15f);
            CreateTextures();
            matGlass = Glass("Glass", new Color(0.6f, 0.85f, 1f, 0.28f));

            ShowProgress("Membangun rumah...", 0.3f);
            SetupRenderSettings();
            BuildHouse();

            ShowProgress("Menata perabotan...", 0.55f);
            furnitureRoot = new GameObject("Furniture").transform;
            BuildAllRooms();

            ShowProgress("Membuat pemain, kunci, dan UI...", 0.8f);
            BuildGameplay();
            BuildPostProcessing();

            ShowProgress("Menyimpan scene...", 0.95f);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        EditorUtility.DisplayDialog("Find The Key",
            "Scene berhasil dibuat:\n" + ScenePath + "\n\nTekan Play untuk bermain!", "OK");
    }

    private static void ShowProgress(string info, float value)
    {
        EditorUtility.DisplayProgressBar("Find The Key", info, value);
    }

    private static void PrepareFolders()
    {
        EnsureFolder("Assets", "FindTheKey");
        if (AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.DeleteAsset(MatDir);
        if (AssetDatabase.IsValidFolder(TexDir)) AssetDatabase.DeleteAsset(TexDir);
        EnsureFolder(Root, "Scenes");
        EnsureFolder(Root, "Materials");
        EnsureFolder(Root, "Textures");
    }

    private static void SetupRenderSettings()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.42f, 0.42f, 0.48f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogDensity = 0.006f;
        RenderSettings.fogColor = new Color(0.72f, 0.84f, 0.95f);
    }

    // ===================================================================
    //  Warna & material
    // ===================================================================

    private static Color H(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }

    private static Material CreateMat(string name, Color color, float smooth)
    {
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");

        Material m = new Material(sh) { name = name };
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
        return m;
    }

    private static Material Register(string name, Material m)
    {
        AssetDatabase.CreateAsset(m, MatDir + "/" + name + ".mat");
        matCache[name] = m;
        return m;
    }

    /// <summary>Material warna polos dari kode hex (tanpa #), dengan cache.</summary>
    private static Material Paint(string hex, float smooth = 0.25f)
    {
        string name = "P_" + hex + "_" + Mathf.RoundToInt(smooth * 100f);
        if (matCache.TryGetValue(name, out Material cached)) return cached;
        return Register(name, CreateMat(name, H(hex), smooth));
    }

    private static Material Emissive(string hex, float intensity)
    {
        string name = "E_" + hex + "_" + Mathf.RoundToInt(intensity * 10f);
        if (matCache.TryGetValue(name, out Material cached)) return cached;

        Color c = H(hex);
        Material m = CreateMat(name, c, 0.3f);
        m.EnableKeyword("_EMISSION");
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c * intensity);
        return Register(name, m);
    }

    private static Material Glass(string name, Color color)
    {
        if (matCache.TryGetValue(name, out Material cached)) return cached;

        Material m = CreateMat(name, color, 0.9f);
        if (m.HasProperty("_Surface"))
        {
            m.SetFloat("_Surface", 1f); // Transparent
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetShaderPassEnabled("ShadowCaster", false);
        }
        return Register(name, m);
    }

    /// <summary>Material bertekstur dengan pengulangan sesuai ukuran area (lebar x dalam, ubin per meter).</summary>
    private static Material Tiled(string name, Texture2D tex, string tintHex, float w, float d, float tileMeters, float smooth = 0.3f)
    {
        if (matCache.TryGetValue(name, out Material cached)) return cached;

        Material m = CreateMat(name, H(tintHex), smooth);
        m.mainTexture = tex;
        m.mainTextureScale = new Vector2(w / tileMeters, d / tileMeters);
        return Register(name, m);
    }

    // ===================================================================
    //  Tekstur prosedural (disimpan sebagai PNG di Assets/FindTheKey/Textures)
    // ===================================================================

    private static float Hash(int x, int y)
    {
        float s = Mathf.Sin(x * 12.9898f + y * 78.233f) * 43758.5453f;
        return s - Mathf.Floor(s);
    }

    private static Texture2D MakeTexture(string name, int size, Func<int, int, Color> pixel)
    {
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                t.SetPixel(x, y, pixel(x, y));
        t.Apply();

        string path = TexDir + "/" + name + ".png";
        File.WriteAllBytes(Path.Combine(Directory.GetCurrentDirectory(), path), t.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path);

        TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null)
        {
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static void CreateTextures()
    {
        // Papan kayu: 8 papan horizontal, serat acak, celah gelap antar papan.
        texWood = MakeTexture("Wood", 64, (x, y) =>
        {
            int plank = y / 8;
            float shade = 0.82f + Hash(plank, 3) * 0.18f;
            float grain = 0.94f + Hash(x / 2 + plank * 7, y) * 0.06f;
            bool gap = (y % 8 == 0) || (x == (plank * 23) % 64);
            float v = gap ? 0.55f : shade * grain;
            return new Color(v, v * 0.97f, v * 0.92f, 1f);
        });

        // Ubin catur 2x2 dengan nat.
        texTile = MakeTexture("Tile", 64, (x, y) =>
        {
            bool grout = x % 32 < 2 || y % 32 < 2;
            bool dark = ((x / 32) + (y / 32)) % 2 == 0;
            float v = grout ? 0.6f : (dark ? 0.7f : 1f);
            return new Color(v, v, v, 1f);
        });

        // Ubin kecil 4x4 (kamar mandi).
        texSmallTile = MakeTexture("SmallTile", 64, (x, y) =>
        {
            bool grout = x % 16 < 1 || y % 16 < 1;
            float v = grout ? 0.65f : 0.92f + Hash(x / 16, y / 16) * 0.08f;
            return new Color(v, v, v, 1f);
        });

        // Karpet / bulu halus.
        texCarpet = MakeTexture("Carpet", 32, (x, y) =>
        {
            float v = 0.86f + Hash(x, y) * 0.14f;
            return new Color(v, v, v, 1f);
        });

        // Rumput.
        texGrass = MakeTexture("Grass", 64, (x, y) =>
        {
            float n = Hash(x, y) * 0.5f + Hash(x / 3, y / 3) * 0.5f;
            return new Color(0.28f + n * 0.12f, 0.58f + n * 0.2f, 0.22f + n * 0.08f, 1f);
        });
    }

    // ===================================================================
    //  Primitif & penempatan
    // ===================================================================

    private static GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 pos,
        Vector3 scale, Material mat, bool collider, Vector3 euler)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localEulerAngles = euler;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!collider) UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    private static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Material mat, bool collider = true)
    {
        return Prim(PrimitiveType.Cube, name, parent, pos, size, mat, collider, Vector3.zero);
    }

    private static GameObject Cyl(string name, Transform parent, Vector3 pos, float diameter, float height,
        Material mat, bool collider = true, Vector3 euler = default)
    {
        return Prim(PrimitiveType.Cylinder, name, parent, pos, new Vector3(diameter, height / 2f, diameter), mat, collider, euler);
    }

    private static GameObject Sph(string name, Transform parent, Vector3 pos, float diameter, Material mat, bool collider = false)
    {
        return Prim(PrimitiveType.Sphere, name, parent, pos, Vector3.one * diameter, mat, collider, Vector3.zero);
    }

    /// <summary>Akar perabotan di posisi dunia (x, z) dan putaran yaw. Sisi depan = +Z lokal.</summary>
    private static Transform Furn(string name, float x, float z, float yaw = 0f, float y = 0f)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(furnitureRoot, false);
        go.transform.position = new Vector3(x, y, z);
        go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        return go.transform;
    }

    private static Light PointLight(string name, Transform parent, Vector3 worldPos, Color color, float intensity, float range)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = worldPos;
        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensity;
        l.range = range;
        l.shadows = LightShadows.None;
        return l;
    }

    // ===================================================================
    //  Helper editor
    // ===================================================================

    private static void SetRef(UnityEngine.Object target, string field, UnityEngine.Object value)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty p = so.FindProperty(field);
        if (p == null)
        {
            Debug.LogError("Field tidak ditemukan: " + field + " pada " + target.GetType().Name);
            return;
        }
        p.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }

    private static void AddToBuildSettings(string path)
    {
        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (list.Exists(s => s.path == path)) return;
        list.Insert(0, new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
