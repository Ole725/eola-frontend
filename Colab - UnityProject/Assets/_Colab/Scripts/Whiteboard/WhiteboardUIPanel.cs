using System.Collections;
using _Colab.Scripts.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace _Colab.Scripts.Whiteboard
{
    /// <summary>
    /// The `WhiteboardUIPanel` class is responsible for managing the UI panel for the whiteboard.
    /// </summary>
    public class WhiteboardUIPanel : UIPanel
    {
        public static WhiteboardUIPanel Instance;

        [SerializeField] private Button closeButton;
        [SerializeField] private Button uploadButton;
        [SerializeField] private Button downloadButton;
        [SerializeField] private GameObject errorWindow;
        [SerializeField] private TMP_Text errorText;

        [SerializeField]
        private RectTransform browserScreenParent;

        /// <summary>
        /// The currently selected whiteboard object.
        /// </summary>
        public WhiteboardObject currentWhiteboardObject;

        [SerializeField] private BrowserController browserController;

        [SerializeField] private GameObject contentControls;
        [SerializeField] private Button playPauseButton;
        [SerializeField] private Button stopButton;
        [SerializeField] private Image timelineBackground;
        [SerializeField] private Image timelineProgress;
        [SerializeField] private Sprite playImage;
        [SerializeField] private Sprite pauseImage;
        [SerializeField] private Toggle loopToggle;


        void Awake()
        {
            base.Awake();
            Instance = this;
            closeButton.onClick.AddListener(OnCloseButtonClicked);
            errorWindow.SetActive(false);
            SetupTimeline();
        }

        void Update()
        {
            if (Active)
            {
                if (currentWhiteboardObject.loadedContentType == ContentType.Video)
                {
                    UpdateVideoTimeline();
                } else if (currentWhiteboardObject.loadedContentType == ContentType.Audio)
                {
                    UpdateAudioTimeline();
                }
            }
        }

        #region Public Functions
        /// <summary>
        /// Toggles the error window with the given message and color.
        /// </summary>
        /// <param name="infoMessage"></param>
        /// <param name="infoColor"></param>
        /// <returns></returns>
        public IEnumerator ToggleWhiteboardInfoPanel(string infoMessage, Color infoColor)
        {
            errorWindow.GetComponent<Image>().color = infoColor;
            errorText.text = infoMessage;
            errorWindow.SetActive(true);
            yield return new WaitForSeconds(4f);
            errorWindow.SetActive(false);
        }
        #endregion

        #region Private Functions
        protected override void OnActivate(UIPanel previousPanel = null, object parameter = null)
        {
            base.OnActivate(previousPanel, parameter);
            if (parameter != null && parameter is WhiteboardObject whiteboard)
            {
                currentWhiteboardObject = whiteboard;
                currentWhiteboardObject.OnMediaContentChanged += OnMediaContentChanged;
                WhiteboardCanvasToScreenSpace();
                ToggleBrowserController();
                ToggleContentTypeDependentControls();
                UIGameplayHUD.Instance.Deactivate();
                uploadButton.onClick.AddListener(WhiteboardController.Instance.UploadFile);
                downloadButton.onClick.AddListener(WhiteboardController.Instance.DownloadFile);
                errorWindow.SetActive(false);
            }
        }

        private void OnMediaContentChanged(ContentType arg1, string arg2)
        {
            ToggleBrowserController();
        }

        private void ToggleBrowserController()
        {
            if(currentWhiteboardObject.loadedContentType == ContentType.Document)
            {
                browserController.DisplayPdf(currentWhiteboardObject.contentUrl);
            }
            else
            {
                browserController.HidePdf();
            }
        }

        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            if (currentWhiteboardObject != null)
            {
                playPauseButton.onClick.RemoveAllListeners();
                stopButton.onClick.RemoveAllListeners();
                WhiteboardCanvasToWorldSpace();
                browserController.HidePdf();
                UIGameplayHUD.Instance.Activate();
                currentWhiteboardObject.audioSource.spatialBlend = 1;
                currentWhiteboardObject.audioSource.volume = 1f;
                currentWhiteboardObject = null;
                WhiteboardController.Instance.RemoveCurrentWhiteboard();
                uploadButton.onClick.RemoveAllListeners();
                downloadButton.onClick.RemoveAllListeners();
            }
        }

        /// <summary>
        /// Toggles Video and Audio controls based on the content type of the whiteboard object.
        /// </summary>
        public void ToggleContentTypeDependentControls()
        {
            playPauseButton.onClick.RemoveAllListeners();
            stopButton.onClick.RemoveAllListeners();
            loopToggle.onValueChanged.RemoveAllListeners();
            switch (currentWhiteboardObject.loadedContentType)
            {
                case ContentType.Audio:
                    contentControls.SetActive(true);
                    SetupAudioControls();
                    break;
                case ContentType.Video:
                    contentControls.SetActive(true);
                    SetupVideoControls();
                    break;
                default:
                    contentControls.SetActive(false);
                    break;
            }
        }

        private void SetupAudioControls()
        {
            var audioSource = currentWhiteboardObject.audioSource;
            playPauseButton.image.sprite = audioSource.isPlaying ? pauseImage : playImage;
            playPauseButton.onClick.AddListener(() =>
            {
                if (audioSource.isPlaying)
                {
                    audioSource.Pause();
                    playPauseButton.image.sprite = playImage;
                }
                else
                {
                    audioSource.Play();
                    playPauseButton.image.sprite = pauseImage;
                }
            });
            stopButton.onClick.AddListener(() =>
            {
                audioSource.Pause();
                audioSource.time = 0;
                playPauseButton.image.sprite = playImage;
            });
            loopToggle.isOn = audioSource.loop;
            loopToggle.onValueChanged.AddListener((value) => audioSource.loop = value);
            currentWhiteboardObject.audioSource.spatialBlend = 0;
            currentWhiteboardObject.audioSource.volume = 0.7f;
        }

        private void SetupVideoControls()
        {
            var videoPlayer = currentWhiteboardObject.videoController.GetComponent<VideoPlayer>();
            playPauseButton.image.sprite = videoPlayer.isPlaying ? pauseImage : playImage;
            playPauseButton.onClick.AddListener(() =>
            {
                if (videoPlayer.isPlaying)
                {
                    videoPlayer.Pause();
                    playPauseButton.image.sprite = playImage;
                }
                else
                {
                    videoPlayer.Play();
                    playPauseButton.image.sprite = pauseImage;
                }
            });
            stopButton.onClick.AddListener(() =>
            {
                videoPlayer.Pause();
                videoPlayer.time = 0;
                playPauseButton.image.sprite = playImage;
            });
            loopToggle.isOn = videoPlayer.isLooping;
            loopToggle.onValueChanged.AddListener((value) =>
            {
                videoPlayer.isLooping = value;
            });
            currentWhiteboardObject.audioSource.spatialBlend = 0;
            currentWhiteboardObject.audioSource.volume = 0.7f;
        }

        private void WhiteboardCanvasToScreenSpace()
        {
            currentWhiteboardObject.browserWindow.SetParent(browserScreenParent);
            currentWhiteboardObject.browserWindow.SetSiblingIndex(0);
            currentWhiteboardObject.browserWindow.SetOffsetToZero();
            currentWhiteboardObject.browserWindow.ZeroOutTransform();
        }

        private void WhiteboardCanvasToWorldSpace()
        {
            currentWhiteboardObject.browserWindow.SetParent(currentWhiteboardObject.worldScreenTransform);
            currentWhiteboardObject.browserWindow.SetOffsetToZero();
            currentWhiteboardObject.browserWindow.ZeroOutTransform();
        }

        private void OnCloseButtonClicked()
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.CloseUIPanel,new ClosePanelEventArgs(PanelID.WhiteboardPanel, true));
        }
        #endregion

        #region Timeline
        private void SetupTimeline()
        {
            timelineProgress.fillMethod = Image.FillMethod.Horizontal;
            timelineProgress.fillOrigin = (int)Image.OriginHorizontal.Left;
            timelineProgress.type = Image.Type.Filled;
        }
        private void UpdateVideoTimeline()
        {
            var videoPlayer = currentWhiteboardObject.videoController.GetComponent<VideoPlayer>();
            var currentTimeLengthRatio = (float)(videoPlayer.time / videoPlayer.length);

            timelineProgress.rectTransform.sizeDelta = new Vector2(timelineBackground.rectTransform.sizeDelta.x * currentTimeLengthRatio, timelineProgress.rectTransform.sizeDelta.y);
        }
        private void UpdateAudioTimeline()
        {
            var audioSource = currentWhiteboardObject.audioSource;
            var currentTimeLengthRatio = (float)(audioSource.time / audioSource.clip.length);

            timelineProgress.rectTransform.sizeDelta = new Vector2(timelineBackground.rectTransform.sizeDelta.x * currentTimeLengthRatio, timelineProgress.rectTransform.sizeDelta.y);
        }
        #endregion
    }
}

