using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroController : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Start()
    {
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        LoadGameplay();
    }

    public void SkipVideo()
    {
        LoadGameplay();
    }

    void LoadGameplay()
    {
        SceneManager.LoadScene("GameplayScene");
    }
}
