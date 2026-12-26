using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_RENDER_PIPELINE_UNIVERSAL
using UnityEngine.Rendering.Universal;
#endif

/// <summary>Pemain, kunci lepas, manajer game, dan efek visual (post-processing).</summary>
public static partial class GameSceneBuilder
{
    private static GameManager gameManager;

    private static void BuildGameplay()
    {
        GameObject player = BuildPlayer();
        KeyPickup looseKey = BuildLooseKey();
        BuildManagers(looseKey);
        BuildUI();
        Selection.activeGameObject = player;
    }

    private static GameObject BuildPlayer()
    {
        // Pemain terbangun di kamar tidur, menghadap ke selatan.
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(-5f, 0.05f, -2.8f);
        player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.3f;
        cc.center = new Vector3(0f, 0.9f, 0f);
        cc.skinWidth = 0.05f;

        GameObject camGO = new GameObject("PlayerCamera");
        camGO.tag = "MainCamera";
        camGO.transform.SetParent(player.transform, false);
        camGO.transform.localPosition = new Vector3(0f, 1.6f, 0f);

        Camera cam = camGO.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 120f;
        cam.fieldOfView = 72f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.55f, 0.78f, 0.95f);
        camGO.AddComponent<AudioListener>();
#if UNITY_RENDER_PIPELINE_UNIVERSAL
        cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
#endif

        // Senter (tekan F)
        GameObject flash = new GameObject("Flashlight");
        flash.transform.SetParent(camGO.transform, false);
        Light spot = flash.AddComponent<Light>();
        spot.type = LightType.Spot;
        spot.range = 16f;
        spot.spotAngle = 60f;
        spot.innerSpotAngle = 30f;
        spot.intensity = 3f;
        spot.color = new Color(1f, 0.96f, 0.85f);
        spot.shadows = LightShadows.None;

        PlayerController pc = player.AddComponent<PlayerController>();
        SetRef(pc, "cameraTransform", camGO.transform);

        player.AddComponent<PlayerInventory>();

        PlayerInteractor interactor = player.AddComponent<PlayerInteractor>();
        SetRef(interactor, "playerCamera", cam);

        Flashlight fl = player.AddComponent<Flashlight>();
        SetRef(fl, "lightSource", spot);
        return player;
    }

    /// <summary>Kunci emas yang bisa tergeletak terbuka (dipindahkan atau dinonaktifkan oleh KeyHider).</summary>
    private static KeyPickup BuildLooseKey()
    {
        GameObject key = new GameObject("LooseKey");
        key.transform.position = new Vector3(0f, 1f, 0f);

        BoxCollider col = key.AddComponent<BoxCollider>();
        col.size = new Vector3(0.5f, 0.7f, 0.3f);

        Transform model = new GameObject("Model").transform;
        model.SetParent(key.transform, false);
        Material gold = Emissive("FFC21A", 0.9f);

        Prim(PrimitiveType.Cylinder, "Head", model, new Vector3(0f, 0.22f, 0f), new Vector3(0.24f, 0.025f, 0.24f), gold, false, new Vector3(90f, 0f, 0f));
        Box("Shaft", model, new Vector3(0f, -0.05f, 0f), new Vector3(0.06f, 0.4f, 0.04f), gold, false);
        Box("Tooth1", model, new Vector3(0.08f, -0.2f, 0f), new Vector3(0.14f, 0.06f, 0.04f), gold, false);
        Box("Tooth2", model, new Vector3(0.06f, -0.1f, 0f), new Vector3(0.1f, 0.06f, 0.04f), gold, false);
        PointLight("Glow", key.transform, key.transform.position, new Color(1f, 0.85f, 0.25f), 0.7f, 2.2f);

        KeyPickup pickup = key.AddComponent<KeyPickup>();
        pickup.Configure(model);
        return pickup;
    }

    private static void BuildManagers(KeyPickup looseKey)
    {
        GameObject go = new GameObject("GameManager");
        gameManager = go.AddComponent<GameManager>();

        KeyHider hider = go.AddComponent<KeyHider>();
        hider.Configure(searchables.ToArray(), keySpots.ToArray(), looseKey);

        ExitBeacon beacon = go.AddComponent<ExitBeacon>();
        beacon.Configure(exitDoor, exitTarget, new[] { exitPanelRenderer }, exitGlow);

        RoomTracker tracker = go.AddComponent<RoomTracker>();
        tracker.Configure(RoomNames, RoomRects);

        Debug.Log($"[Find The Key] Tempat sembunyi kunci: {searchables.Count} lemari/laci + {keySpots.Count} titik terbuka.");
    }

    /// <summary>Bloom, vignette, dan koreksi warna agar tampilan lebih hidup (butuh URP).</summary>
    private static void BuildPostProcessing()
    {
#if UNITY_RENDER_PIPELINE_UNIVERSAL
        try
        {
            string path = Root + "/Scenes/MainGame_PostFX.asset";
            AssetDatabase.DeleteAsset(path);

            VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            Bloom bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(0.9f);
            bloom.intensity.Override(0.6f);
            bloom.scatter.Override(0.6f);

            Vignette vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.28f);
            vignette.smoothness.Override(0.45f);

            ColorAdjustments adjust = profile.Add<ColorAdjustments>(true);
            adjust.saturation.Override(14f);
            adjust.contrast.Override(8f);
            adjust.postExposure.Override(0.15f);

            Tonemapping tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            foreach (VolumeComponent vc in profile.components)
            {
                vc.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(vc, profile);
            }
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            GameObject volumeGO = new GameObject("PostProcessing");
            Volume volume = volumeGO.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[Find The Key] Post-processing dilewati: " + e.Message);
        }
#endif
    }
}
