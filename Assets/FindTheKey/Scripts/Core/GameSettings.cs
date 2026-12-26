using UnityEngine;

/// <summary>
/// Pengaturan pemain yang disimpan di PlayerPrefs (sensitivitas mouse, volume, rekor waktu).
/// </summary>
public static class GameSettings
{
    private const string SensKey = "FTK_Sensitivity";
    private const string VolKey = "FTK_Volume";
    private const string BestKey = "FTK_BestTime";

    private static float sens = -1f;
    private static float vol = -1f;

    public static float MouseSensitivity
    {
        get
        {
            if (sens < 0f) sens = PlayerPrefs.GetFloat(SensKey, 2f);
            return sens;
        }
        set
        {
            sens = Mathf.Clamp(value, 0.5f, 6f);
            PlayerPrefs.SetFloat(SensKey, sens);
        }
    }

    public static float Volume
    {
        get
        {
            if (vol < 0f) vol = PlayerPrefs.GetFloat(VolKey, 0.8f);
            return vol;
        }
        set
        {
            vol = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolKey, vol);
            ApplyVolume();
        }
    }

    /// <summary>Waktu tercepat untuk kabur (detik). 0 = belum ada rekor.</summary>
    public static float BestTime
    {
        get => PlayerPrefs.GetFloat(BestKey, 0f);
        set
        {
            PlayerPrefs.SetFloat(BestKey, value);
            PlayerPrefs.Save();
        }
    }

    public static void ApplyVolume()
    {
        AudioListener.volume = Volume;
    }
}
