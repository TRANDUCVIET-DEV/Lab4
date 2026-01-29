using UnityEngine;
using UnityEngine.InputSystem;

public class PlayClickSound : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Nhấn Space để phát tiếng click
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            audioSource.Play();
        }
    }
}
