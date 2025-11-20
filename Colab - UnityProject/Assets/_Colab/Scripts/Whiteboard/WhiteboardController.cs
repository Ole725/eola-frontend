using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using _Colab.Scripts.UniNet;
using Mirror;
using SimpleFileBrowser;
using UnityEngine;
using UnityEngine.Networking;

namespace _Colab.Scripts.Whiteboard
{
    /// <summary>
    /// Holds the Content Type of a Whiteboard Object
    /// </summary>
    public enum ContentType
    {
        Video,
        Audio,
        Image,
        Document,
        File,
        None
    }

    /// <summary>
    /// Class responsible for managing the whiteboard functionality within the application.
    /// </summary>
    public class WhiteboardController : MonoBehaviour
    {
        public static WhiteboardController Instance;

        [SerializeField] private double maxFileSizeInMegabytes;

        [SerializeField] private List<WhiteboardObject> whiteboardObjects;
        private bool isUploading;
        private WhiteboardObject currentWhiteboardObject;


        private void Awake()
        {
            Instance = this;
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.NetworkEvent, HandleNetworkEvent);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.OpenUIPanel, OnOpenUIPanel);
            whiteboardObjects = new List<WhiteboardObject>(FindObjectsOfType<WhiteboardObject>());
        }


        #region Event Handlers

        private void OnOpenUIPanel(object obj)
        {
            SetCurrentWhiteboard(obj);
        }

        private void OnLocalPlayerObjectSpawned(object obj)
        {
            InitializeWhiteboardMedia();
        }

        private void OnClientWhiteboardMediaChanged(WhiteboardMediaMessage obj)
        {
            var whiteboard = FindWhiteboardWithMediaId(obj.mediaId);
            if (whiteboard != null)
            {
                StartCoroutine(whiteboard.LoadMediaURL());
            }
        }

        private void OnServerWhiteboardMediaChanged(NetworkConnectionToClient netCon, WhiteboardMediaMessage args)
        {
            NetworkServer.SendToAll(args);
        }

        private void HandleNetworkEvent(object args)
        {
            var netArgs = (NetworkEventArgs)args;

            switch (netArgs.networkEventType)
            {
                case NetworkEventType.OnStartServer:
                    NetworkServer.RegisterHandler<WhiteboardMediaMessage>(OnServerWhiteboardMediaChanged);
                    break;
                case NetworkEventType.OnStopServer:
                    NetworkServer.UnregisterHandler<WhiteboardMediaMessage>();
                    break;
                case NetworkEventType.OnClientConnect:
                    NetworkClient.RegisterHandler<WhiteboardMediaMessage>(OnClientWhiteboardMediaChanged);
                    break;
                case NetworkEventType.OnClientDisconnect:
                    NetworkClient.UnregisterHandler<WhiteboardMediaMessage>();
                    break;
            }
        }

        #endregion

        #region Public Functions
        /// <summary>
        /// Removes the currently selected Whiteboard Object
        /// </summary>
        public void RemoveCurrentWhiteboard()
        {
            currentWhiteboardObject = null;
        }

        /// <summary>
        /// Initiates the file upload process by opening a file dialog for the user to select a file.
        /// </summary>
        public void UploadFile()
        {
            // if (isUploading) return;
            if (currentWhiteboardObject == null) return;
            // var extensions = new[]
            // {
            //     new ExtensionFilter("All Files", "*"),
            //     new ExtensionFilter("Image Files", "png", "jpg", "jpeg"),
            //     new ExtensionFilter("Sound Files", "wav", "mp3"),
            //     new ExtensionFilter("Document Files", "pdf"),
            // };
            //
            // StandaloneFileBrowser.OpenFilePanelAsync("Open File", "", extensions, false, OnUploadFileSelected);

            // Set filters (optional)
            // It is sufficient to set the filters just once (instead of each time before showing the file browser dialog),
            // if all the dialogs will be using the same filters
            FileBrowser.SetFilters( true,
                new FileBrowser.Filter( "Images", ".jpg",".jpeg", ".png" ),
                new FileBrowser.Filter( "Text Files", ".pdf" ),
                new FileBrowser.Filter( "Audio Files", ".wav", ".mp3" )
                );

            StartCoroutine( ShowLoadDialogCoroutine() );
        }

        IEnumerator ShowLoadDialogCoroutine()
        {
            // Show a load file dialog and wait for a response from user
            // Load file/folder: both, Allow multiple selection: true
            // Initial path: default (Documents), Initial filename: empty
            // Title: "Load File", Submit button text: "Load"
            yield return FileBrowser.WaitForLoadDialog( FileBrowser.PickMode.FilesAndFolders, false, null, null, "Load Files and Folders", "Load" );

            // Dialog is closed
            // Print whether the user has selected some files/folders or cancelled the operation (FileBrowser.Success)
            // Debug.Log( FileBrowser.Success );

            if( FileBrowser.Success )
            {
                // Print paths of the selected files (FileBrowser.Result) (null, if FileBrowser.Success is false)
                for( int i = 0; i < FileBrowser.Result.Length; i++ )
                    Debug.Log( FileBrowser.Result[i] );
                var fileSizeInMegabytes = BytesToMegabytes(FileBrowserHelpers.GetFilesize(FileBrowser.Result[0]));
                if (fileSizeInMegabytes > maxFileSizeInMegabytes)
                {
                    StartCoroutine(WhiteboardUIPanel.Instance.ToggleWhiteboardInfoPanel(
                        "Datei zu groß. Größe darf " + maxFileSizeInMegabytes + " MB nicht übersteigen.", new Color(0.85f, 0.37f, 0.44f, 1f)));
                }
                else
                {
                    OnUploadFileSelected(FileBrowser.Result);
                }

                // // Read the bytes of the first file via FileBrowserHelpers
                // // Contrary to File.ReadAllBytes, this function works on Android 10+, as well
                // byte[] bytes = FileBrowserHelpers.ReadBytesFromFile( FileBrowser.Result[0] );
                //
                // // Or, copy the first file to persistentDataPath
                // string destinationPath = Path.Combine( Application.persistentDataPath, FileBrowserHelpers.GetFilename( FileBrowser.Result[0] ) );
                // FileBrowserHelpers.CopyFile( FileBrowser.Result[0], destinationPath );
            }
        }

        public static double BytesToMegabytes(long bytes)
        {
            return bytes / 1048576.0; // 1 MB = 1,048,576 bytes
        }

        public void DownloadFile()
        {
            StartCoroutine(ShowFolderSelectCoroutine());
        }

        IEnumerator ShowFolderSelectCoroutine()
        {
            yield return FileBrowser.WaitForLoadDialog( FileBrowser.PickMode.Folders, false, null, null, "Select Folder", "Auswählen" );

            if( FileBrowser.Success )
            {
                StartCoroutine(DownloadFileCoroutine(FileBrowser.Result[0], currentWhiteboardObject.contentUrl));
            }
        }

        IEnumerator DownloadFileCoroutine(string folderPath,string url)
        {
            UnityWebRequest www = UnityWebRequest.Get(url);

            // Send the request and wait for a response
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("Error downloading file: " + www.error + " URL: " + www.url);
            }
            else
            {
                // Get the filename from the URL and save the content to a file
                string fileName = Path.GetFileName(url);
                // string savePath = Path.Combine(Application.persistentDataPath, fileName);
                string savePath = Path.Combine(folderPath, fileName);

                SaveToFile(savePath, www.downloadHandler.data);

                StartCoroutine(WhiteboardUIPanel.Instance.ToggleWhiteboardInfoPanel(
                    "Datei erfolgreich heruntergeladen unter " +savePath, new Color(0.53f, 0.72f, 0.09f, 1f)));

                Debug.Log("File downloaded and saved to: " + savePath);
            }
        }

        void SaveToFile(string path, byte[] data)
        {
            File.WriteAllBytes(path, data);
        }

        #endregion

        #region Private Functions
        private void SetCurrentWhiteboard(object obj)
        {
            var args = (OpenPanelEventArgs)obj;
            if (args.PanelID == PanelID.WhiteboardPanel)
            {
                currentWhiteboardObject = args.Parameter as WhiteboardObject;
            }
        }

        private WhiteboardObject FindWhiteboardWithMediaId(int mediaId)
        {
            return whiteboardObjects.FirstOrDefault(whiteboard => whiteboard.mediaId == mediaId);
        }

        private void InitializeWhiteboardMedia()
        {
            // Load media for all whiteboards
            foreach (var whiteboard in whiteboardObjects)
            {
                StartCoroutine(whiteboard.LoadMediaURL());
            }
        }

        private void OnUploadFileSelected(string[] paths)
        {
            // if (!isUploading)
            // {
            //     StartCoroutine(UploadCoroutine(paths));
            // }
            StartCoroutine(UploadCoroutine(paths));
        }

        private IEnumerator UploadCoroutine(string[] paths)
        {
            // isUploading = true;
            if (paths.Length > 0)
            {
                var request = CreateFileUploadRequest(paths[0]);

                yield return request.SendWebRequest();

                switch (request.responseCode)
                {
                    case 201:
                        HandleUploadSuccess(request);
                        StartCoroutine(WhiteboardUIPanel.Instance.ToggleWhiteboardInfoPanel(
                            "Datei erfolgreich hochgeladen", new Color(0.53f, 0.72f, 0.09f, 1f)));
                        break;
                    case 422:
                        HandleUploadSuccess(request);
                        StartCoroutine(WhiteboardUIPanel.Instance.ToggleWhiteboardInfoPanel(
                            "Datei erfolgreich hochgeladen", new Color(0.53f, 0.72f, 0.09f, 1f)));
                        break;
                    case 413:
                        HandleRequestError(request);
                        StartCoroutine(WhiteboardUIPanel.Instance.ToggleWhiteboardInfoPanel("Datei ist zu groß",
                            new Color(0.85f, 0.37f, 0.44f, 1f)));
                        break;
                    case 415:
                        HandleRequestError(request);
                        StartCoroutine(WhiteboardUIPanel.Instance.ToggleWhiteboardInfoPanel(
                            "Dateityp wird nicht unterstützt", new Color(0.85f, 0.37f, 0.44f, 1f)));
                        break;
                    default:
                        HandleRequestError(request);
                        Debug.Log("Default Case Response Code: " + request.responseCode);
                        break;
                }
            }

            // isUploading = false;
        }

        private UnityWebRequest CreateFileUploadRequest(string path)
        {
            var fileData = File.ReadAllBytes(path);
            var filename = Path.GetFileName(path);
            var formData = new List<IMultipartFormSection>
            {
                new MultipartFormFileSection("file", fileData, filename, "multipart/form-data")
            };
            var request =
                UnityWebRequest.Post(
                    $"{Config.Instance.NetworkSettings.url}/api/media/{currentWhiteboardObject.mediaId}", formData);
            request.SetRequestHeader("accept", "application/ld+json");

            return request;
        }

        private void HandleRequestError(UnityWebRequest request)
        {
            Debug.LogError(
                $"Request Error: {request.error}\nResponse Code: {request.responseCode} \n URL: {request.url}");
        }

        private void HandleUploadSuccess(UnityWebRequest request)
        {
            if (currentWhiteboardObject != null)
            {
                NetworkClient.Send(new WhiteboardMediaMessage(request.url, currentWhiteboardObject.mediaId));
            }
        }
        #endregion
    }
}