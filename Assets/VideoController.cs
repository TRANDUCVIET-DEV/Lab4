using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class VideoController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject finishText;

    private Keyboard keyboard;
    private bool isEnding = false;   // tránh gọi nhiều lần

    void Awake()
    {
        keyboard = Keyboard.current;
    }

    void Start()
    {
        // Ẩn text lúc đầu
        finishText.SetActive(false);

        // Đăng ký event
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;

        // Chuẩn bị video
        videoPlayer.Prepare();
    }

    void Update()
    {
        if (keyboard == null || isEnding) return;

        // Nhấn V để play lại video (test)
        if (keyboard.vKey.wasPressedThisFrame)
        {
            Debug.Log("Press V - Play Video");
            videoPlayer.Play();
        }

        // Nhấn S để Skip video
        if (keyboard.sKey.wasPressedThisFrame)
        {
            Debug.Log("Press S - Skip Video");
            SkipVideo();
        }
    }

    // Khi video load xong
    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video Prepared - Auto Play");
        vp.Play();
    }

    // Khi video chạy đến cuối
    void OnVideoFinished(VideoPlayer vp)
    {
        if (isEnding) return;
        isEnding = true;

        Debug.Log("Video Finished");

        // Hiện UI
        finishText.SetActive(true);

        // Sau 3s chuyển scene
        Invoke(nameof(LoadNextScene), 3f);
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void SkipVideo()
    {
        if (isEnding) return;
        isEnding = true;

        videoPlayer.Stop();

        // Hiện UI giống khi video kết thúc
        finishText.SetActive(true);

        // Sau 3s chuyển scene
        Invoke(nameof(LoadNextScene), 3f);
    }
}
