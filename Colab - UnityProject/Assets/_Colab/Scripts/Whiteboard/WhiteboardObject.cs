using System;
using System.Collections;
using System.IO;
using _Colab.Scripts.AssetLibrary;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace _Colab.Scripts.Whiteboard
{
    /// <summary>
    /// The `WhiteboardObject` class represents an object in the whiteboard scene.
    /// It provides functionalities for object outlining, fullscreen mode, and tooltip management.
    /// </summary>
    public class WhiteboardObject : MonoBehaviour
    {
        [Header("Whiteboard Object Settings")]
        [SerializeField] public int mediaId;

        private int myInstanceID;
        private Canvas worldScreenCanvas;
        private Vector3 localPosition;
        private Vector2 sizeDelta;
        private Vector2 anchoredPosition;

        [Header("Whiteboard Object References")]
        public RectTransform browserWindow;
        public RectTransform worldScreenTransform;
        [SerializeField] private GameObject mouseTooltip;
        [SerializeField] private Transform tooltipTransform;

        /// <summary>
        /// Holds the Currently Loaded Media Content Type
        /// </summary>
        [SerializeField] public ContentType loadedContentType = ContentType.None;

        /// <summary>
        /// Holds the Audiosource of the Whiteboard Object
        /// </summary>
        [SerializeField] public AudioSource audioSource;

        /// <summary>
        /// Holds the Media Content Controllers
        /// </summary>
        [SerializeField] public GameObject imageController;
        [SerializeField] public GameObject videoController;
        [SerializeField] public GameObject audioController;
        [SerializeField] public GameObject fileController;
        [SerializeField] public GameObject pdfController;
        

        /// <summary>
        /// Action Event that is called when the media content of the object changes.
        /// </summary>
        public Action<ContentType, string> OnMediaContentChanged;

        public string contentUrl;

        private void Awake()
        {
            myInstanceID = gameObject.GetInstanceID();
            mouseTooltip.SetActive(false);
            OnMediaContentChanged += HandleOnMediaContentChanged;
        }

        private void HandleOnMediaContentChanged(ContentType contentType, string contentUrl)
        {
            if (contentType == ContentType.File)
            {
                LoadFileContent(contentUrl);
            }
        }

        private void LoadFileContent(string contentUrl)
        {
            // var text = fileController.GetComponentInChildren<TMP_Text>();
            // text.text = ExtractFileNameFromUrl(contentUrl);

            if (UIPanelManager.Instance.openPanels.Contains(WhiteboardUIPanel.Instance))
            {
                WhiteboardUIPanel.Instance.ToggleContentTypeDependentControls();
            }
        }

        string ExtractFileNameFromUrl(string url)
        {
            // Use Path.GetFileName to get the file name and extension from the URL
            Debug.Log("Extracting File Name from URL: " + url);
            return Path.GetFileName(url);
        }


        #region Public Functions
        /// <summary>
        /// Loads the media URL from the server and sets the content type of the object.
        /// </summary>
        /// <returns></returns>
        public IEnumerator LoadMediaURL()
        {
            var mediaApiUrl = $"{Config.Instance.NetworkSettings.url}/api/media/{mediaId}";
            var webRequest = UnityWebRequest.Get(mediaApiUrl);

            yield return webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                HandleRequestError(webRequest);
            }
            else
            {
                var fileMedia = JsonConvert.DeserializeObject<Media>(webRequest.downloadHandler.text);
                contentUrl = $"{Config.Instance.NetworkSettings.url}/{fileMedia.contentUrl}";

                var fileExtension = GetFileExtension(contentUrl);

                videoController.SetActive(false);
                fileController.SetActive(false);
                audioController.SetActive(false);
                imageController.SetActive(false);
                pdfController.SetActive(false);

                SetLoadedContentType(fileExtension);

                switch (fileExtension)
                {
                    //Handle Video Files
                    case "mp4":
                        OnMediaContentChanged?.Invoke(ContentType.Video, contentUrl);
                        videoController.SetActive(true);
                        break;

                    //Handle Audio Files
                    case "wav":
                    case "mp3":
                        OnMediaContentChanged?.Invoke(ContentType.Audio, contentUrl);
                        audioController.SetActive(true);
                        break;

                    //Handle Image Files
                    case "png":
                    case "jpeg":
                    case "jpg":
                        OnMediaContentChanged?.Invoke(ContentType.Image, contentUrl);
                        imageController.SetActive(true);
                        break;

                    //Handle PDF Files
                    case "pdf":
                        OnMediaContentChanged?.Invoke(ContentType.Document, contentUrl);
                        pdfController.SetActive(true);
                        break;

                    default:
                        OnMediaContentChanged?.Invoke(ContentType.File, contentUrl);
                        fileController.SetActive(true);
                        break;
                }
            }
        }

        private void SetLoadedContentType(string fileExtension)
        {
            switch (fileExtension)
            {
                case "mp4":
                    loadedContentType = ContentType.Video;
                    break;
                case "wav":
                case "mp3":
                    loadedContentType = ContentType.Audio;
                    break;
                case "png":
                case "jpeg":
                case "jpg":
                    loadedContentType = ContentType.Image;
                    break;
                case "pdf":
                    loadedContentType = ContentType.Document;
                    break;
                default:
                    loadedContentType = ContentType.File;
                    break;
            }
        }

        #endregion


        #region Private Functions
        private bool IsMyID(GameObject hitObject)
        {
            return myInstanceID == hitObject.GetInstanceID();
        }

        private void OnEnable()
        {
            AssetLibraryRaycaster.OnObjectHit += HandleOnObjectHit;
        }

        private void OnDisable()
        {
            AssetLibraryRaycaster.OnObjectHit -= HandleOnObjectHit;
        }

        private void HandleOnObjectHit(GameObject hitObject)
        {
            if (!hitObject.GetComponent<WhiteboardObject>())
            {
                AssetLibraryUIManager.Instance.ResetTooltips();
                DisplayMouseTooltip(false, hitObject);
                return;
            }
            DisplayMouseTooltip(true, hitObject);
            HandleObjectClick(hitObject);
        }

        private void HandleObjectClick(GameObject hitObject)
        {
            if (!IsMyID(hitObject))
                return;

            if (Input.GetMouseButtonUp(0))
            {
                EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel,
                    new OpenPanelEventArgs(PanelID.WhiteboardPanel, this, true));
                DisplayMouseTooltip(false, hitObject);
            }
        }

        private void DisplayMouseTooltip(bool state, GameObject hitObject)
        {
            if (state & IsMyID(hitObject))
            {
                var cam = Camera.main;

                mouseTooltip.SetActive(true);
                Vector3 screenPos = cam.WorldToScreenPoint(tooltipTransform.position);
                mouseTooltip.transform.position = screenPos;

                var distance = (cam.transform.position - tooltipTransform.position).magnitude;

                var minDistance = 10f;
                var maxDistance = 50f;
                var minScale = 0.5f;
                var maxScale = 0.2f;

                var scale = Mathf.Lerp(minScale, maxScale, Mathf.InverseLerp(minDistance, maxDistance, distance));
                mouseTooltip.transform.localScale = new Vector3(scale, scale, scale);
            }
            else
            {
                mouseTooltip.SetActive(false);
            }
        }

        private void HandleRequestError(UnityWebRequest request)
        {
            // Handle errors with UnityWebRequest and output an error message
            Debug.LogError($"Request Error: {request.error}\nResponse Code: {request.responseCode}\nRequestURL: {request.url}");
        }

        private string GetFileExtension(string url)
        {
            // Extract the file extension from the URL
            string[] urlParts = url.Split('.');
            string fileExtension = urlParts[urlParts.Length - 1].ToLower();
            return fileExtension;
        }
        #endregion
    }
}
