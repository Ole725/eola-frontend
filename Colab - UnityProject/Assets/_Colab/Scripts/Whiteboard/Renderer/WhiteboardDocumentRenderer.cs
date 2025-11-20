using System.Collections;
using System.IO;
using _Colab.Scripts.Whiteboard;
using UnityEngine;
using VoltstroStudios.UnityWebBrowser.Communication;
using VoltstroStudios.UnityWebBrowser.Core;

/// <summary>
/// This class is used to render browser content on a whiteboard.
/// </summary>
public class WhiteboardDocumentRenderer : MonoBehaviour
{
    /// <summary>
    /// The in port to communicate on
    /// </summary>
    [Header("TCP Settings")] [Range(1024, 65353)] [Tooltip("The in port to communicate on")]
    public int inPort = 5555;
    /// <summary>
    /// The out port to communicate on
    /// </summary>
    [Range(1024, 65353)] [Tooltip("The out port to communicate on")]
    public int outPort = 5556;

    [SerializeField]
    private BaseUwbClientManager clientManager;
    private WebBrowserClient webBrowserClient;
    private WhiteboardObject whiteboardObject;
    private string tempFilePath;


    private void Awake()
    {
        whiteboardObject = GetComponent<WhiteboardObject>();
        webBrowserClient = clientManager.browserClient;
        webBrowserClient.CachePath = CreateTempFileInfo();
        webBrowserClient.communicationLayer = InitializeCommunicationLayer();
        whiteboardObject.OnMediaContentChanged += HandleOnMediaContentChanged;
    }

    private FileInfo CreateTempFileInfo()
    {
        // Generate a random file name
        string tempFileName = Path.GetRandomFileName();
        // Combine it with the temp path
        tempFilePath = Path.Combine(Path.GetTempPath(), tempFileName);
        // Create a new file info object
        FileInfo fileInfo = new FileInfo(tempFilePath);
        return fileInfo;
    }

    void OnDisable()
    {
        // Call the method to delete the temp file when the object is disabled
        DeleteTempFile();
    }

    void OnDestroy()
    {
        // Also call the method to delete the temp file when the object is destroyed
        DeleteTempFile();
    }

    private void DeleteTempFile()
    {
        if (File.Exists(tempFilePath))
        {
            File.Delete(tempFilePath);
            Debug.Log("Temporary file deleted.");
        }
    }

    private void HandleOnMediaContentChanged(ContentType contentType, string contentUrl)
    {
        if (contentType == ContentType.Document)
        {
            whiteboardObject.loadedContentType = ContentType.Document;
            // LoadWebBrowserContent(contentUrl);
        }
    }

    private TCPCommunicationLayer InitializeCommunicationLayer()
    {
        // Create and initialize the TCP communication layer
        var tcpCommunicationLayer = ScriptableObject.CreateInstance<TCPCommunicationLayer>();
        //CheckPort();
        tcpCommunicationLayer.inPort = inPort;
        tcpCommunicationLayer.outPort = outPort;
        // clientManager.browserClient.communicationLayer = tcpCommunicationLayer;
        return tcpCommunicationLayer;
    }

    private void CheckPort()
    {
        var whiteboards = GameObject.FindGameObjectsWithTag("Whiteboard");

        foreach (GameObject whiteboard in whiteboards)
        {
            if (gameObject != whiteboard)
            {
                var documentRenderer = whiteboard.GetComponent<WhiteboardDocumentRenderer>();
                if (documentRenderer.inPort == inPort)
                {
                    inPort += 2;
                }
                if (documentRenderer.outPort == outPort)
                {
                    outPort += 2;
                }
            }
        }
    }
    private void LoadWebBrowserContent(string contentUrl)
    {
        whiteboardObject.loadedContentType = ContentType.Document;
        if (UIPanelManager.Instance.openPanels.Contains(WhiteboardUIPanel.Instance))
        {
            WhiteboardUIPanel.Instance.ToggleContentTypeDependentControls();
        }

        StartCoroutine(LoadUrlWhenReady(contentUrl));

    }
    private IEnumerator LoadUrlWhenReady(string contentUrl)
    {
        yield return new WaitUntil(() => webBrowserClient.IsConnected);
        webBrowserClient.LoadUrl(contentUrl);
    }
}
