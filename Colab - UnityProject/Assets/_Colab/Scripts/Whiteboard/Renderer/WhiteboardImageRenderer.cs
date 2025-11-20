using System.Collections;
using _Colab.Scripts.Whiteboard;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

/// <summary>
/// This class is used to render image content on a whiteboard.
/// </summary>
public class WhiteboardImageRenderer : MonoBehaviour
{
    private WhiteboardObject whiteboardObject;


    void Awake()
    {
        whiteboardObject = GetComponent<WhiteboardObject>();
        whiteboardObject.OnMediaContentChanged += HandleOnMediaContentChanged;
    }


    private void HandleOnMediaContentChanged(ContentType contentType, string contentUrl)
    {
        if (contentType == ContentType.Image)
        {
            StartCoroutine(LoadImage(contentUrl));
        }
    }

    IEnumerator LoadImage(string contentUrl)
    {
        using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(contentUrl))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                // Get the downloaded texture
                Texture2D texture = DownloadHandlerTexture.GetContent(www);

                var imageComponent = whiteboardObject.imageController.GetComponent<Image>();
                // Apply the texture to the Image component
                imageComponent.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);

                if (UIPanelManager.Instance.openPanels.Contains(WhiteboardUIPanel.Instance))
                {
                    WhiteboardUIPanel.Instance.ToggleContentTypeDependentControls();
                }
            }
            else
            {
                Debug.LogError("Failed to load image. Error: " + www.error);
            }
        }
    }
}
