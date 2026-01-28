using UnityEngine;
using UnityEngine.Video;

public class VideoEventController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject endVideoPanel;

    void Start()
    {
        // Ẩn panel lúc đầu
        endVideoPanel.SetActive(false);

        // Đăng ký event
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;

        // Chuẩn bị video
        videoPlayer.Prepare();
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video đã chuẩn bị xong");
        vp.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video kết thúc");
        endVideoPanel.SetActive(true);
    }
}
