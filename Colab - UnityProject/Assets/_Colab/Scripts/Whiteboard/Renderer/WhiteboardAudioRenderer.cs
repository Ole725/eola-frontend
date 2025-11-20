using System.Collections;
using System.IO;
using _Colab.Scripts.Whiteboard;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// This class is used to render audio content on a whiteboard.
/// </summary>
public class WhiteboardAudioRenderer : MonoBehaviour
{
    private WhiteboardObject whiteboardObject;


    void Awake()
    {
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerObjectDestroyed);
    }


    private void OnLocalPlayerObjectSpawned(object obj)
    {
        whiteboardObject = GetComponent<WhiteboardObject>();
        whiteboardObject.OnMediaContentChanged += HandleOnMediaContentChanged;
    }

    private void OnLocalPlayerObjectDestroyed(object obj)
    {
        if (whiteboardObject.audioSource != null)
        {
            whiteboardObject.audioSource.Stop();
        }
        whiteboardObject.OnMediaContentChanged -= HandleOnMediaContentChanged;
    }

    private void HandleOnMediaContentChanged(ContentType contentType, string contentUrl)
    {
        if (contentType == ContentType.Audio)
        {
            LoadAudioContent(contentUrl);
        }
    }

    private void LoadAudioContent(string contentUrl)
    {
        whiteboardObject.loadedContentType = ContentType.Audio;
        StartCoroutine(SetupAudioPlayer(contentUrl));

        if (UIPanelManager.Instance.openPanels.Contains(WhiteboardUIPanel.Instance))
        {
            WhiteboardUIPanel.Instance.ToggleContentTypeDependentControls();
        }
    }

    IEnumerator SetupAudioPlayer(string contentUrl)
    {
        using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(contentUrl, GetAudioType(contentUrl)))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Failed to download audio: " + www.error);
            }
            else
            {
                AudioClip audioClip = DownloadHandlerAudioClip.GetContent(www);

                if (audioClip != null)
                {
                    // Set the downloaded audio clip to the AudioSource
                    whiteboardObject.audioSource.clip = audioClip;
                }
                else
                {
                    Debug.LogError("Failed to convert audio from download handler.");
                }
            }
        }
    }

    AudioType GetAudioType(string url)
    {
        string extension = Path.GetExtension(url).ToLower();

        switch (extension)
        {
            case ".mp3":
                return AudioType.MPEG;
            case ".wav":
                return AudioType.WAV;
            default:
                Debug.LogWarning("Unsupported audio file type: " + extension);
                return AudioType.UNKNOWN;
        }
    }
}
