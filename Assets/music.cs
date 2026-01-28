using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class music : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Play();
    }

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.S))
        {
            EditorApplication.isPlaying = false;
        }
#endif
    }
}
