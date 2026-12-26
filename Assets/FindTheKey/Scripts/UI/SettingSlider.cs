using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menghubungkan Slider UI dengan pengaturan (sensitivitas mouse atau volume).
/// </summary>
[RequireComponent(typeof(Slider))]
public class SettingSlider : MonoBehaviour
{
    public enum Kind { Sensitivity, Volume }

    [SerializeField] private Kind kind = Kind.Sensitivity;

    private Slider slider;

    public void Configure(Kind newKind)
    {
        kind = newKind;
    }

    private void OnEnable()
    {
        slider = GetComponent<Slider>();
        slider.onValueChanged.RemoveListener(OnChanged);
        slider.SetValueWithoutNotify(kind == Kind.Sensitivity ? GameSettings.MouseSensitivity : GameSettings.Volume);
        slider.onValueChanged.AddListener(OnChanged);
    }

    private void OnDisable()
    {
        if (slider != null) slider.onValueChanged.RemoveListener(OnChanged);
    }

    private void OnChanged(float value)
    {
        if (kind == Kind.Sensitivity) GameSettings.MouseSensitivity = value;
        else GameSettings.Volume = value;
    }
}
