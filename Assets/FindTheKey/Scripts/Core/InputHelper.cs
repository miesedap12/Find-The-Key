using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using K = UnityEngine.InputSystem.Key;
#else
using K = UnityEngine.KeyCode;
#endif

/// <summary>
/// Pembungkus input. Otomatis memakai Input System (baru) jika aktif,
/// atau Input Manager (lama) jika tidak.
/// </summary>
public static class InputHelper
{
    private static bool Held(K key)
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        return kb != null && kb[key].isPressed;
#else
        return Input.GetKey(key);
#endif
    }

    private static bool Down(K key)
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        return kb != null && kb[key].wasPressedThisFrame;
#else
        return Input.GetKeyDown(key);
#endif
    }

    public static Vector2 Move
    {
        get
        {
            float x = ((Held(K.D) || Held(K.RightArrow)) ? 1f : 0f) - ((Held(K.A) || Held(K.LeftArrow)) ? 1f : 0f);
            float y = ((Held(K.W) || Held(K.UpArrow)) ? 1f : 0f) - ((Held(K.S) || Held(K.DownArrow)) ? 1f : 0f);
            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        }
    }

    public static Vector2 Look
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            Mouse mouse = Mouse.current;
            return mouse == null ? Vector2.zero : mouse.delta.ReadValue() * 0.1f;
#else
            return new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
#endif
        }
    }

    public static bool SprintHeld => Held(K.LeftShift);
    public static bool JumpPressed => Down(K.Space);
    public static bool InteractPressed => Down(K.E);
    public static bool FlashlightPressed => Down(K.F);
    public static bool HintPressed => Down(K.H);
    public static bool PausePressed => Down(K.Escape);
    public static bool RestartPressed => Down(K.R);

    /// <summary>Enter atau Space, dipakai untuk memulai game dari menu.</summary>
    public static bool SubmitPressed
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            return Down(K.Enter) || Down(K.Space);
#else
            return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space);
#endif
        }
    }
}
