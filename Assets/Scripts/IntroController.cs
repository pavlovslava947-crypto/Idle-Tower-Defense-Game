using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class IntroController : MonoBehaviour
{
    [SerializeField] private VideoPlayer _videoPlayer;
    [SerializeField] private string _videoFileName = "CompanyIntro.mp4";
    [SerializeField] private string _mainMenuScene = "MainMenuScene";

    private bool _isLoading = false;
    private bool _videoStarted = false;

    void Start()
    {
        Debug.Log("[Intro] Сцена заставки запущена!");

        _videoPlayer.playOnAwake = false;
        _videoPlayer.skipOnDrop = false;
        _videoPlayer.source = VideoSource.Url;

        string folderPath = Application.streamingAssetsPath.TrimEnd('/', '\\');
        _videoPlayer.url = $"{folderPath}/{_videoFileName}";
        Debug.Log($"[Intro] Пытаюсь загрузить видео по адресу: {_videoPlayer.url}");

#if UNITY_WEBGL && !UNITY_EDITOR
        _videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
#endif

        _videoPlayer.prepareCompleted += OnVideoPrepared;
        _videoPlayer.errorReceived += OnVideoError;
        _videoPlayer.Prepare();
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log($"[Intro] Видео подготовлено! Длительность: {vp.length} сек.");
        _videoPlayer.prepareCompleted -= OnVideoPrepared;
        vp.Play();
    }

    private void OnVideoError(VideoPlayer vp, string message)
    {
        Debug.LogError($"[Intro] ОШИБКА ВИДЕО: {message} | URL: {vp.url}");
        LoadScene("Ошибка загрузки/декодирования видео");
    }

    void Update()
    {
        if (_isLoading) return;

        if (!_videoStarted)
        {
            if (_videoPlayer.isPlaying && _videoPlayer.frame > 0)
            {
                _videoStarted = true;
                Debug.Log("[Intro] Воспроизведение реально пошло (frame > 0).");
            }
            return;
        }

        if (!_videoPlayer.isPlaying)
        {
            LoadScene("Видео доиграло до конца");
        }
    }

    private void LoadScene(string reason)
    {
        if (_isLoading) return;
        _isLoading = true;

        Debug.Log($"[Intro] Переход в меню. Причина: {reason}");
        _videoPlayer.errorReceived -= OnVideoError;
        SceneManager.LoadSceneAsync(_mainMenuScene);
    }
}
