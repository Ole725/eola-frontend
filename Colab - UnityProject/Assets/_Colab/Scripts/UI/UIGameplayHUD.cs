using _Colab.Scripts.AssetLibrary;
using Colab;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace _Colab.Scripts.UI
{
    public class UIGameplayHUD : UIWindow
    {
        public static UIGameplayHUD Instance;
        [Header("Buttons")]
        [SerializeField] private Button menuButton;
        [SerializeField] private Button tutorialButton;
        [SerializeField] private Button emoteButton;
        [SerializeField] private Button screenshotButton;
        [SerializeField] private Button assetLibraryButton;
        [SerializeField] private Button microphoneButton;
        [SerializeField] private Button announcementButton;

        [SerializeField] private Color defaultColor;
        [SerializeField] private Color selectedColor;
        [SerializeField] private Color highlightColor;
        [Header("UI Panel References")]
        [SerializeField] private UIPanel OptionsPanel;
        [SerializeField] private UIWindow TutorialWindow;
        [SerializeField] private UIWindow AssetLibraryWindow;
        [SerializeField] private UIWindow EmoteWheelWindow;
        [SerializeField] private UIWindow ScreenshotWindow;
        [SerializeField] private UIWindow FirstLoginWindow;

        [Space(10)]
        [Header("Icon & Sprite References")]
        [SerializeField] private Image microphoneImage;
        [SerializeField] private Sprite mutedMicrophoneSprite;
        [SerializeField] private Sprite unmutedMicrophoneSprite;

        [SerializeField] private Image announcementButtonImage;
        [SerializeField] private Sprite announcementEnabledSprite;
        [SerializeField] private Sprite announcementDisabledSprite;

        private ColorBlock colors;

        
        private void Awake()
        {
            base.Awake();
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            //Instance = this;
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerSpawned);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerDestroyed);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.MicStateChanged, OnMicStateChanged);
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.AnnouncementStateChanged, OnAnnouncementStateChanged);
        }

        #region EventHandlers
        private void OnLocalPlayerSpawned(object obj)
        {
            EnableButtonsByPermission();
            AddButtonListeners();
            InitializeButtons();
            AddStateChangedDelegates();
            Activate();
            if (MainManager.Instance.isFirstTimeUser == true)
            {
                FirstLoginWindow.Activate();
                MainManager.Instance.isFirstTimeUser = false;
            }
        }
        private void OnLocalPlayerDestroyed(object obj)
        {
            RemoveButtonListeners();
            RemoveStateChangedDelegates();
            Deactivate();
        }
        private void OnMicStateChanged(object obj)
        {
            var micMuted = (bool) obj;
            Debug.Log("Mic Mute State Changed: " + micMuted);
            microphoneImage.sprite = micMuted ? mutedMicrophoneSprite : unmutedMicrophoneSprite;
            ChangeButtonHighlight(!micMuted, microphoneButton);
        }
        private void OnAnnouncementStateChanged(object obj)
        {
            var announcementState = (bool)obj;
            announcementButtonImage.sprite = announcementState ? announcementDisabledSprite : announcementEnabledSprite;
            ChangeButtonHighlight(!announcementState, announcementButton);
        }
        private void OnPanelActiveStateChanged(bool state)
        {
            ChangeButtonHighlight(OptionsPanel.Active, menuButton);
            ChangeButtonHighlight(TutorialWindow.Active, tutorialButton);
            ChangeButtonHighlight(AssetLibraryWindow.Active, assetLibraryButton);
            ChangeButtonHighlight(EmoteWheelWindow.Active, emoteButton);
            ChangeButtonHighlight(ScreenshotWindow.Active, screenshotButton);
        }
        #endregion

        #region Initialize Functions

        private void EnableButtonsByPermission()
        {
            assetLibraryButton.gameObject.SetActive(MainManager.Instance.HasPrefabRights());
            microphoneButton.gameObject.SetActive(MainManager.Instance.HasVoiceChatRights());
            announcementButton.gameObject.SetActive(MainManager.Instance.HasAnnouncementRights());
            emoteButton.gameObject.SetActive(MainManager.Instance.HasEmoteRights());
        }

        private void AddButtonListeners()
        {
            menuButton.onClick.AddListener(OpenMenu);
            tutorialButton.onClick.AddListener(ToggleTutorialWindow);

            if (Microphone.devices.Length > 0)
            {
                microphoneButton.onClick.AddListener(ToggleMicrophone);
            }
            else
            {
                microphoneButton.onClick.AddListener(OpenAudioSettings);
            }


            announcementButton.onClick.AddListener(ToggleAnnouncement);
            emoteButton.onClick.AddListener(ToggleEmoteWheel);
            screenshotButton.onClick.AddListener(ToggleScreenshotWindow);
            assetLibraryButton.onClick.AddListener(ToggleAssetLibraryWindow);
        }
        private void RemoveButtonListeners()
        {
            menuButton.onClick.RemoveAllListeners();
            tutorialButton.onClick.RemoveAllListeners();
            microphoneButton.onClick.RemoveAllListeners();
            announcementButton.onClick.RemoveAllListeners();
            emoteButton.onClick.RemoveAllListeners();
            screenshotButton.onClick.RemoveAllListeners();
            assetLibraryButton.onClick.RemoveAllListeners();
        }
        private void AddStateChangedDelegates()
        {
            OptionsPanel.ActiveStateChanged += OnPanelActiveStateChanged;
            TutorialWindow.ActiveStateChanged += OnPanelActiveStateChanged;
            EmoteWheelWindow.ActiveStateChanged += OnPanelActiveStateChanged;
            ScreenshotWindow.ActiveStateChanged += OnPanelActiveStateChanged;
            AssetLibraryWindow.ActiveStateChanged += OnPanelActiveStateChanged;
        }
        private void RemoveStateChangedDelegates()
        {
            OptionsPanel.ActiveStateChanged -= OnPanelActiveStateChanged;
            TutorialWindow.ActiveStateChanged -= OnPanelActiveStateChanged;
            EmoteWheelWindow.ActiveStateChanged -= OnPanelActiveStateChanged;
            ScreenshotWindow.ActiveStateChanged -= OnPanelActiveStateChanged;
            AssetLibraryWindow.ActiveStateChanged -= OnPanelActiveStateChanged;
        }
        private void InitializeButtons()
        {
            var buttons = GetComponentsInChildren<Button>();

            foreach (var button in buttons)
            {
                if (button.CompareTag("GameplayHUDButton"))
                {
                    ChangeButtonHighlight(false, button);
                }
            }

            microphoneButton.enabled = MainManager.Instance.HasVoiceChatRights();
            announcementButton.enabled = MainManager.Instance.HasAnnouncementRights();
        }
        #endregion

        #region Base Functions
        public void ToggleGameplayHudWindow()
        {
            if (Active)
            {
                Deactivate();
            }
            else
            {
                Activate();
            }
        }
        private void ChangeButtonHighlight(bool state, Button targetButton)
        {
            colors = targetButton.colors;
            colors.normalColor = state ? selectedColor : defaultColor;
            colors.selectedColor = state ? selectedColor : defaultColor;
            colors.highlightedColor = highlightColor;
            targetButton.colors = colors;
        }
        #endregion

        #region Button Toggle Functions
        private void OpenMenu()
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.MainMenu, null, false));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarPreview, null, false));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.CloseUIWindow, GameState.Normal);
            Deactivate();
        }
        private void ToggleEmoteWheel()
        {
            EmoteWheelController.Instance.ToggleEmoteWheel();
        }
        private void ToggleScreenshotWindow()
        {
            ScreenshotController.Instance.ToggleScreenshotUI();
        }
        private void ToggleAssetLibraryWindow()
        {
            AssetLibraryUIManager.Instance.ToggleAssetLibraryUI();
        }
        private void ToggleMicrophone()
        {
            VoiceChatManager.Instance.ToggleOwnMuteState();
        }

        private void OpenAudioSettings()
        {
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.MainMenu, null, false));
            EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.OptionsMenu, null, false));
            Deactivate();
        }
        private void ToggleAnnouncement()
        {
            VoiceChatManager.Instance.ToggleAnnouncementState();
        }
        private void ToggleTutorialWindow()
        {
            TutorialUIWindow.Instance.ToggleTutorialWindow();
        }
        #endregion
    }
}