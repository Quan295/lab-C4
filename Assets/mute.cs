using UnityEngine;

public class mute : MonoBehaviour
{
    private bool isMuted = false;
    private bool isPaused = false;

    void Update()
    {
        // Phím M: Mute / Unmute toàn bộ âm thanh
        if (Input.GetKeyDown(KeyCode.M))
        {
            isMuted = !isMuted;
            AudioListener.volume = isMuted ? 0f : 1f;
        }

        // Phím P: Pause / Resume toàn bộ âm thanh
        if (Input.GetKeyDown(KeyCode.P))
        {
            isPaused = !isPaused;

            if (isPaused)
                AudioListener.pause = true;
            else
                AudioListener.pause = false;
        }
    }
}
