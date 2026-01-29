using UnityEngine;
using UnityEngine.InputSystem;

public class GlobalAudioController : MonoBehaviour
{
    private bool isMuted = false;
    private bool isPaused = false;
    private Keyboard keyboard;

    void Start()
    {
        keyboard = Keyboard.current;
    }

    void Update()
    {
        if (keyboard == null) return;

        // Nhấn M để Mute / Unmute
        if (keyboard.mKey.wasPressedThisFrame)
        {
            isMuted = !isMuted;
            AudioListener.volume = isMuted ? 0f : 1f;
            Debug.Log("Mute: " + isMuted);
        }

        // Nhấn P để Pause / Resume toàn bộ audio
        if (keyboard.pKey.wasPressedThisFrame)
        {
            isPaused = !isPaused;
            AudioListener.pause = isPaused;
            Debug.Log("Pause: " + isPaused);
        }
    }
}
