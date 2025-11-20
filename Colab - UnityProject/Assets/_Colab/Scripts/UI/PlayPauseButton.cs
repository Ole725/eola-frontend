using _Colab.Scripts.Whiteboard;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class PlayPauseButton : MonoBehaviour
{
    public Sprite playImage;
    public Sprite pauseImage;

    private MonoBehaviour mediaSource;

    private AudioSource audioSource;
    private VideoPlayer videoPlayer;

    private Image buttonImage;
    private bool isPlaying = true;

    private void Awake()
    {
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.OpenUIPanel, OnOpenUIPanel);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.CloseUIPanel, OnCloseUIPanel);
    }

    private void OnOpenUIPanel(object obj)
    {
        var args = (OpenPanelEventArgs)obj;
        if (args.PanelID == PanelID.WhiteboardPanel)
        {
            SetupAudioVideoSource(WhiteboardUIPanel.Instance.currentWhiteboardObject.loadedContentType);
            WhiteboardUIPanel.Instance.currentWhiteboardObject.OnMediaContentChanged += HandleOnMediaContentChanged;
        }
    }

    private void OnCloseUIPanel(object obj)
    {
        var args = (ClosePanelEventArgs)obj;
        if (args.PanelID == PanelID.WhiteboardPanel)
        {
            WhiteboardUIPanel.Instance.currentWhiteboardObject.OnMediaContentChanged -= HandleOnMediaContentChanged;
        }
    }

    void Start()
    {
        buttonImage = GetComponent<Image>();
        buttonImage.sprite = isPlaying ? pauseImage : playImage;

        GetComponent<Button>().onClick.AddListener(TogglePlayPause);
    }

    private void HandleOnMediaContentChanged(ContentType contentType, string contentUrl)
    {
        SetupAudioVideoSource(contentType);
    }

    private void SetupAudioVideoSource(ContentType contentType)
    {
        if (contentType == ContentType.Audio)
        {
            audioSource = WhiteboardUIPanel.Instance.currentWhiteboardObject.audioSource;
            videoPlayer = null;
        }
        else if (contentType == ContentType.Video)
        {
            videoPlayer = WhiteboardUIPanel.Instance.currentWhiteboardObject.videoController.GetComponent<VideoPlayer>();
            audioSource = null;
        }
    }

    void TogglePlayPause()
    {
        isPlaying = !isPlaying;

        buttonImage.sprite = isPlaying ? pauseImage : playImage;

        if (audioSource != null)
        {
            ToggleAudioPlayPause();
        }
        else if (videoPlayer != null)
        {
            ToggleVideoPlayPause();
        }
    }

    void ToggleVideoPlayPause()
    {
        if (videoPlayer.isPlaying)
        {
            videoPlayer.Play();
        }
        else
        {
            videoPlayer.Pause();
        }
    }

    void ToggleAudioPlayPause()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Play();
        }
        else
        {
            audioSource.Pause();
        }
    }
}

