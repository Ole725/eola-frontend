using System.Collections;
using System.Collections.Generic;
using System.IO;
using _Colab.Scripts.UI;
using Newtonsoft.Json;
using SFB;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using VoltstroStudios.UnityWebBrowser.Communication;
using VoltstroStudios.UnityWebBrowser.Core;
using VoltstroStudios.UnityWebBrowser.Events;

namespace _Colab.Scripts.Whiteboard
{
    /// <summary>
    /// The `BrowserController` class is responsible for managing the web browser functionality within the application.
    /// It loads media content, handles file uploads, and communicates with a web browser client.
    /// </summary>
    public class BrowserController : MonoBehaviour
    {
        // [SerializeField] private int mediaId;
        // [SerializeField] private string apiUrl = "https://127.0.0.1:8000/";
        [SerializeField] private BaseUwbClientManager clientManager;

        private RawImage browserImage;
        private WebBrowserClient webBrowserClient;
        private string tempFilePath;

        /// <summary>
        ///     The in port to communicate on
        /// </summary>
        [Header("TCP Settings")] [Range(1024, 65353)] [Tooltip("The in port to communicate on")]
        public int inPort = 5555;

        /// <summary>
        ///     The out port to communicate on
        /// </summary>
        [Range(1024, 65353)] [Tooltip("The out port to communicate on")]
        public int outPort = 5556;
        

        /// <summary>
        /// Initializes the communication layer for the web browser client using a TCP communication layer.
        /// </summary>
        private void Awake()
        {
            browserImage = GetComponent<RawImage>();
            webBrowserClient = clientManager.browserClient;
            webBrowserClient.CachePath = CreateTempFileInfo();
            webBrowserClient.communicationLayer = InitializeCommunicationLayer();

            webBrowserClient.OnLoadFinish += OnLoadFinished;
        }

        void OnDestroy()
        {
            DeleteTempFile();
            webBrowserClient.OnLoadFinish -= OnLoadFinished;
        }

        #region WebBrowser Setup Functions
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
        private void DeleteTempFile()
        {
            if (File.Exists(tempFilePath))
            {
                File.Delete(tempFilePath);
                Debug.Log("Temporary file deleted.");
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
        #endregion

        private IEnumerator LoadUrlWhenReady(string contentUrl)
        {
            browserImage.enabled = false;
            yield return new WaitUntil(() => webBrowserClient.IsConnected);
            webBrowserClient.LoadUrl(contentUrl);
        }

        private void OnLoadFinished(string url)
        {
            //Slight delay to toggle when browser finished loading visually aswell
            StartCoroutine(ToggleBrowserImage(true));
        }

        public void DisplayPdf(string contentUrl)
        {
            StartCoroutine(LoadUrlWhenReady(contentUrl));
        }

        public void HidePdf()
        {
            StartCoroutine(ToggleBrowserImage(false));
        }

        IEnumerator ToggleBrowserImage(bool state)
        {
            yield return new WaitForSeconds(1f);
            browserImage.enabled = state;
        }
    }
}
