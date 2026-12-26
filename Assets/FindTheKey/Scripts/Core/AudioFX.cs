using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Efek suara yang dibuat secara prosedural lewat kode, jadi game tidak butuh file audio.
/// ID: pickup, win, lose, step, click, drawer, open, locked, ambient.
/// </summary>
public static class AudioFX
{
    private const int Rate = 44100;
    private static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    public static void Play(string id, Vector3 position, float volume = 1f)
    {
        AudioClip clip = Get(id);
        if (clip != null) AudioSource.PlayClipAtPoint(clip, position, volume);
    }

    public static void Play2D(string id, float volume = 1f)
    {
        Camera cam = Camera.main;
        Play(id, cam != null ? cam.transform.position : Vector3.zero, volume);
    }

    public static AudioClip Get(string id)
    {
        if (cache.TryGetValue(id, out AudioClip c) && c != null) return c;
        c = Generate(id);
        if (c != null) cache[id] = c;
        return c;
    }

    public static AudioSource CreateAmbient(GameObject host)
    {
        AudioSource src = host.AddComponent<AudioSource>();
        src.clip = Get("ambient");
        src.loop = true;
        src.volume = 0.18f;
        src.spatialBlend = 0f;
        src.Play();
        return src;
    }

    private static AudioClip Generate(string id)
    {
        switch (id)
        {
            case "pickup": return Chime(new[] { 880f, 1318f, 1760f }, 0.10f, 0.9f);
            case "win": return Chime(new[] { 523f, 659f, 784f, 1047f }, 0.16f, 1.2f);
            case "lose": return Chime(new[] { 392f, 330f, 262f, 196f }, 0.22f, 1.3f);
            case "step": return Noise(0.13f, 0.12f, 22f, 0f, 0f);
            case "click": return Noise(0.05f, 0.7f, 60f, 0f, 0f);
            case "drawer": return Noise(0.30f, 0.10f, 12f, 70f, 0.5f);
            case "open": return Creak();
            case "locked": return Buzz();
            case "ambient": return Drone();
            default: return null;
        }
    }

    private static AudioClip Make(string name, float[] data)
    {
        AudioClip clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    // Rangkaian nada lembut yang meluruh (lonceng).
    private static AudioClip Chime(float[] freqs, float spacing, float length)
    {
        float[] d = new float[(int)(length * Rate)];
        for (int n = 0; n < freqs.Length; n++)
        {
            int start = (int)(n * spacing * Rate);
            for (int i = start; i < d.Length; i++)
            {
                float t = (i - start) / (float)Rate;
                float env = Mathf.Exp(-t * 5f);
                float s = Mathf.Sin(2f * Mathf.PI * freqs[n] * t) + 0.3f * Mathf.Sin(4f * Mathf.PI * freqs[n] * t);
                d[i] += s * env * 0.25f;
            }
        }
        for (int i = 0; i < d.Length; i++) d[i] = Mathf.Clamp(d[i], -1f, 1f);
        return Make("chime", d);
    }

    // Derau yang disaring (langkah kaki, klik, laci).
    private static AudioClip Noise(float duration, float alpha, float decay, float toneHz, float toneMix)
    {
        float[] d = new float[(int)(duration * Rate)];
        uint seed = 12345u;
        float lp = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            seed = seed * 1664525u + 1013904223u;
            float n = (seed >> 8) / (float)(1 << 24) * 2f - 1f;
            lp += alpha * (n - lp);
            float t = i / (float)Rate;
            float env = Mathf.Exp(-t * decay);
            float s = lp * 1.6f + (toneHz > 0f ? Mathf.Sin(2f * Mathf.PI * toneHz * t) * toneMix : 0f);
            d[i] = Mathf.Clamp(s * env, -1f, 1f);
        }
        return Make("noise", d);
    }

    // Derit pintu kayu.
    private static AudioClip Creak()
    {
        float duration = 0.7f;
        float[] d = new float[(int)(duration * Rate)];
        uint seed = 777u;
        float phase = 0f, lp = 0f;
        for (int i = 0; i < d.Length; i++)
        {
            float t = i / (float)Rate;
            float f = 80f + 50f * (t / duration) + 12f * Mathf.Sin(2f * Mathf.PI * 9f * t);
            phase += f / Rate;
            float saw = 2f * (phase - Mathf.Floor(phase)) - 1f;
            seed = seed * 1664525u + 1013904223u;
            float n = (seed >> 8) / (float)(1 << 24) * 2f - 1f;
            lp += 0.08f * ((saw * 0.8f + n * 0.2f) - lp);
            d[i] = lp * Mathf.Sin(Mathf.PI * t / duration) * 0.9f;
        }
        return Make("creak", d);
    }

    // Dengung dua kali: pintu terkunci.
    private static AudioClip Buzz()
    {
        float[] d = new float[(int)(0.3f * Rate)];
        for (int i = 0; i < d.Length; i++)
        {
            float t = i / (float)Rate;
            bool on = t < 0.09f || (t > 0.15f && t < 0.24f);
            if (!on) continue;
            d[i] = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 110f * t)) * 0.25f;
        }
        return Make("buzz", d);
    }

    // Dengung latar suram yang bisa diulang mulus (frekuensi = kelipatan 1/6 Hz).
    private static AudioClip Drone()
    {
        float duration = 6f;
        float[] d = new float[(int)(duration * Rate)];
        for (int i = 0; i < d.Length; i++)
        {
            float t = i / (float)Rate;
            float s = Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.5f
                    + Mathf.Sin(2f * Mathf.PI * 82.5f * t) * 0.3f
                    + Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.15f;
            float wobble = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 0.5f * t);
            d[i] = s * wobble * 0.5f;
        }
        return Make("ambient", d);
    }
}
