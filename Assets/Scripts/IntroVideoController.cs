using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class IntroVideoController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private string nextSceneName = "Nivel1";

    [Header("Opciones")]
    [SerializeField] private bool allowSkip = true;

    private bool isLoadingScene = false;

    void Awake()
    {
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }
    }

    void OnEnable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoFinished;
        }
    }

    void OnDisable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }

    void Start()
    {
        if (videoPlayer == null)
        {
            LoadNextScene();
            return;
        }

        videoPlayer.isLooping = false;
        videoPlayer.Play();
    }

    void Update()
    {
        if (isLoadingScene) return;

        if (allowSkip && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape)))
        {
            SkipVideo();
        }
    }

    public void SkipVideo()
    {
        if (isLoadingScene) return;

        if (videoPlayer != null && videoPlayer.isPlaying)
        {
            videoPlayer.Stop();
        }

        LoadNextScene();
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        LoadNextScene();
    }

    private void LoadNextScene()
    {
        if (isLoadingScene) return;
        isLoadingScene = true;
        SceneManager.LoadScene(nextSceneName);
    }
}