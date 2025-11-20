using System.Collections.Generic;
using _Colab.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/// <summary>
/// Handles the Options Menu with the individual settings
/// </summary>
public class UIOptionsMenu : UIPanel
{
    [Header("Control Settings")] 
    [SerializeField] private float mouseSensivityX = .5f;
    [SerializeField] private float mouseSensivityY = .5f;

    [Header("UI References")]
    [SerializeField] private List<UIMenuWindow> optionWindows = new();
    [SerializeField] private Button backButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button controlButton;
    [SerializeField] private Button hotkeyButton;
    [SerializeField] private Image headerIcon;
    
    [Space(5)]
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Slider chatVolumeSlider;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Slider mouseSensitivitySliderX;
    [SerializeField] private Slider mouseSensitivitySliderY;
    [Space(5)]
    [SerializeField] private Toggle muteMicrophoneToggle;
    [SerializeField] private Toggle PushToTalkToggle;
    [SerializeField] private TMP_Dropdown audioInputDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private GameObject micUnavailableWarning;
    [SerializeField] private TextMeshProUGUI headerGUI;
    [SerializeField] private AudioMixerGroup voiceMixer;
    [SerializeField] private AudioMixerGroup sfxMixer;
    [SerializeField] private Vector2 currentResolution;

    private bool micAvailable = false;
    private bool muteMicrophone = false;
    private bool ActivatePushToTalk = false;
    
    private float sfxVolume = .5f;
    private float chatVolume = .5f;
    private int activeWindowID = 0;

    private UserProfileSettings profileSettings;


    #region Unity Methods
    private void Start()
    {
        micAvailable = Microphone.devices.Length > 0;

        if (micAvailable)
        {
            EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.MicStateChanged, OnMicStateChanged);
        }

        SetupSlider();
        SetupButton();
        SetupToggles();
        SetupDropdown();
        GetPlayerOptions();
        InitiateWindows();
    }

    private void OnMicStateChanged(object obj)
    {
        var micState = (bool)obj;
        muteMicrophoneToggle.isOn = micState;
    }

    #endregion

    #region Logic

    private void GetPlayerOptions()
    {
        profileSettings = MainManager.Instance.UserProfileSettings;
        if(profileSettings != null)
        {
            sfxVolumeSlider.value = profileSettings.sfxVolume;
            chatVolumeSlider.value = profileSettings.chatVolume;
            muteMicrophoneToggle.isOn = profileSettings.muteMicrophone;
            PushToTalkToggle.isOn = profileSettings.pushToTalkEnabled;
            HotkeyController.Instance.pushToTalkEnabled = profileSettings.pushToTalkEnabled;
            mouseSensitivitySliderX.value = profileSettings.mouseSensivityX;
            mouseSensitivitySliderY.value = profileSettings.mouseSensivityY;
        }
        UpdateChatVolume();
        UpdateSFXVolume();
    }

    private void UpdateSFXVolume()
    {
        sfxVolume = sfxVolumeSlider.value;
        sfxMixer.audioMixer.SetFloat("sfxVolume", sfxVolume);
        MainManager.Instance.UserProfileSettings.sfxVolume = sfxVolume;
        MainManager.Instance.UserProfileSettings.Save();
    }
    private void UpdateChatVolume()
    {
        chatVolume = chatVolumeSlider.value;
        voiceMixer.audioMixer.SetFloat("chatVolume", chatVolume);
        MainManager.Instance.UserProfileSettings.chatVolume = chatVolume;
        MainManager.Instance.UserProfileSettings.Save();
    }
    private void UpdateMuteMicrophoneSetting()
    {
        muteMicrophone = muteMicrophoneToggle.isOn;
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.MicStateChanged, muteMicrophone); 
        MainManager.Instance.UserProfileSettings.muteMicrophone = muteMicrophone;
        MainManager.Instance.UserProfileSettings.Save();
    }
    private void UpdatePushToTalkSetting()
    {
        ActivatePushToTalk = PushToTalkToggle.isOn;
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.PushToTalkStateChanged, ActivatePushToTalk);
        MainManager.Instance.UserProfileSettings.pushToTalkEnabled = ActivatePushToTalk;
        MainManager.Instance.UserProfileSettings.Save();
    }

    private void UpdateMouseSensivityX()
    {
        mouseSensivityX = mouseSensitivitySliderX.value;
        if (SimplePlayerMovement.Instance != null)
        {
            SimplePlayerMovement.Instance.CameraRig.turnSpeedModifier = mouseSensivityX * 10;
        }
        MainManager.Instance.UserProfileSettings.mouseSensivityX = mouseSensivityX;
        MainManager.Instance.UserProfileSettings.Save();
    }
    private void UpdateMouseSensivityY()
    {
        mouseSensivityY = mouseSensitivitySliderY.value;
        if (SimplePlayerMovement.Instance != null)
        {
            SimplePlayerMovement.Instance.CameraRig.zoomSpeedModifier = mouseSensivityY * 10;
        }
        MainManager.Instance.UserProfileSettings.mouseSensivityY = mouseSensivityY;
        MainManager.Instance.UserProfileSettings.Save();
    }
    #endregion

    #region UI
    private void CloseOptionUIPanel()
    {
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.CloseUIPanel, new ClosePanelEventArgs(PanelID.OptionsMenu, false));
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.MainMenu, null, false));
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarPreview, null, false));
    }

    #region Slider
    private void SetupSlider()
    {
        sfxVolumeSlider.onValueChanged.AddListener(delegate { UpdateSFXVolume(); });
        chatVolumeSlider.onValueChanged.AddListener(delegate { UpdateChatVolume(); });
        mouseSensitivitySliderX.onValueChanged.RemoveAllListeners();
        mouseSensitivitySliderX.onValueChanged.AddListener(delegate { UpdateMouseSensivityX(); });
        mouseSensitivitySliderY.onValueChanged.RemoveAllListeners();
        mouseSensitivitySliderY.onValueChanged.AddListener(delegate { UpdateMouseSensivityY(); });
    }
    private void SetupButton()
    {
        backButton.onClick.RemoveAllListeners();
        backButton.onClick.AddListener(CloseOptionUIPanel);
        settingsButton.onClick.RemoveAllListeners();
        settingsButton.onClick.AddListener(() => ChangeOpenWindow(0));
        hotkeyButton.onClick.RemoveAllListeners();
        hotkeyButton.onClick.AddListener(() => ChangeOpenWindow(1));
        controlButton.onClick.RemoveAllListeners();
        controlButton.onClick.AddListener(() => ChangeOpenWindow(2));
    }
    private void SetupToggles()
    {
        if (micAvailable)
        {
            muteMicrophoneToggle.gameObject.SetActive(true);
            muteMicrophoneToggle.onValueChanged.RemoveAllListeners();
            muteMicrophoneToggle.onValueChanged.AddListener(delegate { UpdateMuteMicrophoneSetting(); });
            PushToTalkToggle.gameObject.SetActive(true);
            PushToTalkToggle.onValueChanged.RemoveAllListeners();
            PushToTalkToggle.onValueChanged.AddListener(delegate {UpdatePushToTalkSetting(); });
            micUnavailableWarning.SetActive(false);
        }
        else
        {
            muteMicrophoneToggle.gameObject.SetActive(false);
            PushToTalkToggle.gameObject.SetActive(false);
            micUnavailableWarning.SetActive(true);
        }

        fullscreenToggle.onValueChanged.AddListener(SetFullscreenMode);
    }

    private void SetFullscreenMode(bool state)
    {
        Screen.SetResolution((int)currentResolution.x, (int)currentResolution.y, Screen.fullScreen);
        Screen.fullScreen = state;
    }

    private void SetupDropdown()
    {
        //initialize dropdown with available audio input devices
        audioInputDropdown.ClearOptions();
        List<string> options = new List<string>();
        foreach (var device in Microphone.devices)
        {
            options.Add(device);
        }
        audioInputDropdown.AddOptions(options);
        audioInputDropdown.onValueChanged.AddListener(OnAudioInputDropdownValueChanged);

        // Initialize the dropdown with available options
        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(new List<string> { "4K", "FHD", "HD" });
        // Set default resolution (FHD)
        resolutionDropdown.value = 1;
        currentResolution = new Vector2Int(1920, 1080);
        resolutionDropdown.RefreshShownValue();
        OnResolutionChange(resolutionDropdown.value);
        
        // Add listener to handle resolution change
        resolutionDropdown.onValueChanged.AddListener(OnResolutionChange);
    }

    private void OnResolutionChange(int index)
    {
        switch (index)
        {
        case 0: // 4K
            currentResolution = new Vector2Int(3840, 2160);
            break;
        case 1: // FHD
            currentResolution = new Vector2Int(1920, 1080);
            break;
        case 2: // HD
            currentResolution = new Vector2Int(1280, 720);
            break;
        default:
            currentResolution = new Vector2Int(1920, 1080); // Fallback to FHD
            break;
    }

    // Apply the resolution change with current fullscreen setting
    Screen.SetResolution((int)currentResolution.x, (int)currentResolution.y, Screen.fullScreen);
    }

    private void OnAudioInputDropdownValueChanged(int index)
    {
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.MicDeviceChanged, index);
        MainManager.Instance.UserProfileSettings.inputDeviceIndex = index;
        MainManager.Instance.UserProfileSettings.Save();
    }

    private void ChangeOpenWindow(int nextOpenWindow)
    {
        optionWindows[activeWindowID].Deactivate();
        foreach (UIMenuWindow window in optionWindows) 
        {
            if (window.WindowID == nextOpenWindow)
            {
                window.Activate();
                headerGUI.text = "" + window.WindowTitle;
                activeWindowID = window.WindowID;
                return;
            }
        }
    }

    private void InitiateWindows()
    {
        foreach (UIMenuWindow window in optionWindows)
        {
            if (window.WindowID == 0)
            {
                window.Activate();
                headerGUI.text = "" + window.WindowTitle;
                activeWindowID = window.WindowID;
                headerIcon.sprite = window.WindowIcon;
            }
            else
            {
                window.Deactivate();
            }
        }
    }
    #endregion
    #endregion

    #region Overrides
    public override void Activate(UIPanel previousPanel = null, object parameter = null, float overrideFadeTime = 0)
    {
        base.Activate(previousPanel, parameter, overrideFadeTime);
    }
    public override void Deactivate(float overrideFadeTime = 0)
    {
        base.Deactivate(overrideFadeTime);
    }

    protected override void UpdateUI()
    {
        base.UpdateUI();
    }
    #endregion

}
