using _Colab.Scripts.Whiteboard;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// This class is used to render video content on a whiteboard.
/// </summary>
public class WhiteboardVideoRenderer : MonoBehaviour
{
    private WhiteboardObject whiteboardObject;
    private RenderTexture renderTexture;
    private VideoPlayer videoPlayer;


    void Awake()
    {
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerObjectDestroyed);
    }

    
    private void OnLocalPlayerObjectSpawned(object obj)
    {
        whiteboardObject = GetComponent<WhiteboardObject>();
        videoPlayer = whiteboardObject.videoController.GetComponent<VideoPlayer>();
        whiteboardObject.OnMediaContentChanged += HandleOnMediaContentChanged;
        renderTexture = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
    }

    private void OnLocalPlayerObjectDestroyed(object obj)
    {
        renderTexture.Release();
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }
    }

    private void HandleOnMediaContentChanged(ContentType contentType, string contentUrl)
    {
        if (contentType == ContentType.Video)
        {
            LoadVideoContent(contentUrl);
        }
    }

    private void LoadVideoContent(string contentUrl)
    {
        SetupVideoPlayer(contentUrl);

        if (UIPanelManager.Instance.openPanels.Contains(WhiteboardUIPanel.Instance))
        {
            WhiteboardUIPanel.Instance.ToggleContentTypeDependentControls();
        }
    }

    private void SetupVideoPlayer(string contentUrl)
    {
        whiteboardObject.audioSource.clip = null;
        whiteboardObject.audioSource.Stop();
        var videoPlayer = whiteboardObject.videoController.GetComponent<VideoPlayer>();
        videoPlayer.targetTexture = renderTexture;
        whiteboardObject.videoController.GetComponent<RawImage>().texture = renderTexture;
        videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayer.SetTargetAudioSource(0, whiteboardObject.audioSource);
        videoPlayer.url = contentUrl;
        videoPlayer.isLooping = true;
        videoPlayer.playOnAwake = true;
        videoPlayer.Play();
    }
}
