using UnityEngine;

/// <summary>
/// Senter di kamera pemain. Tekan F untuk menyalakan/mematikan.
/// </summary>
public class Flashlight : MonoBehaviour
{
    [SerializeField] private Light lightSource;
    [SerializeField] private bool startOn = false;

    private void Start()
    {
        if (lightSource != null) lightSource.enabled = startOn;
    }

    private void Update()
    {
        if (lightSource == null || !GameManager.IsPlaying) return;

        if (InputHelper.FlashlightPressed)
        {
            lightSource.enabled = !lightSource.enabled;
            AudioFX.Play("click", lightSource.transform.position, 0.6f);
        }
    }
}
