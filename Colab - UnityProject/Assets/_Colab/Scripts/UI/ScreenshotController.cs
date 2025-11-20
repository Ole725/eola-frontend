using System;
using System.IO;
using System.Collections;
using _Colab.Scripts.UI;
using SimpleFileBrowser;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenshotController : UIWindow
{
    public static ScreenshotController Instance;
    [SerializeField] public KeyCode hotkey;
    [SerializeField] private bool useDefaultPath = true;
    [SerializeField] private Button directoryButton;
    [SerializeField] private Button screenshotButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button globalCloseButton;

    [SerializeField] private Color32 disabledColor = new(0x9F, 0x9F, 0x9F, 255);
    [SerializeField] private Color32 enabledColor = new(0x89,0xBA,0x17,255);

    [SerializeField] private UITooltip screenshotFeedbackTooltip;
    [SerializeField] private TextMeshProUGUI screenshotTakenTextGUI;
    
    private string screenshotDirectory = null;
    private bool localPlayerSpawned = false;

    
    private string defaultDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
    private string defaultFolderName = "EOLA Screenshots";
    private void Awake()
    {
        base.Awake();
        Instance = this;
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, OnLocalPlayerObjectSpawned);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, OnLocalPlayerObjectDestroyed);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.CloseUIWindow, OnCloseUIWindow);
        globalCloseButton.onClick.AddListener(ToggleScreenshotUI);
        if (useDefaultPath)
        {
            screenshotDirectory = Path.Combine(defaultDirectory, defaultFolderName);
            directoryButton.gameObject.SetActive(false);
            screenshotButton.interactable = true;
            screenshotButton.targetGraphic.color = enabledColor;
        }
    }

    private void OnCloseUIWindow(object obj)
    {
        CloseScreenshotUI();
    }

    #region Functions
    private void SelectDirectoryPath()
    {
        if (!useDefaultPath)
        {
            StartCoroutine(SelectFolder());
        }
        if (screenshotDirectory != null)
        {
            screenshotButton.interactable = true;
            screenshotButton.targetGraphic.color = enabledColor;
            directoryButton.GetComponentInChildren<TMP_Text>().text = "Verzeichnis ändern";
        }
    }
    private void TakeScreenshot()
    {
        if (useDefaultPath)
        {
            if (!Directory.Exists(screenshotDirectory))
            {
                Directory.CreateDirectory(screenshotDirectory);
            }
        }
        StartCoroutine(ScreenshotCoroutine());
    }
    private IEnumerator ScreenshotCoroutine()
    {
        if (screenshotDirectory != null)
        {
            Deactivate();
            //UIGameplayHUD.Instance.Deactivate();
            yield return new WaitForEndOfFrame();
            var screenshotPath = GetUniqueScreenshotName();
            ScreenCapture.CaptureScreenshot(screenshotPath);
            yield return new WaitForEndOfFrame();
            //UIGameplayHUD.Instance.Activate();
            Activate();
            StartCoroutine(ShowScreenshotTakenFeedback());
        }
        else
        {
            Debug.Log("No directory selected");
        }
    }

    private IEnumerator ShowScreenshotTakenFeedback()
    {
        screenshotFeedbackTooltip.Activate();
        screenshotTakenTextGUI.text = "Screenshot unter " + screenshotDirectory + " gespeichert";
        yield return new WaitForSeconds(5);
        screenshotFeedbackTooltip.Deactivate();
    }
    private string GetUniqueScreenshotName()
    {
        DateTime now = DateTime.Now;
        string timestamp = now.ToString("yyyy-MM-dd_HH-mm-ss");
        string screenshotName = "Screenshot_" + timestamp + ".png";
        string fullPath = Path.Combine(screenshotDirectory, screenshotName);

        return fullPath;
    }
    private IEnumerator SelectFolder()
    {
        yield return FileBrowser.WaitForLoadDialog( FileBrowser.PickMode.Folders, false, null, null, "Select Folder", "Auswählen" );

        if( FileBrowser.Success )
        {
            screenshotDirectory = FileBrowser.Result[0];
        }
    }
    public void ToggleScreenshotUI()
    {
        if (Active)
        {
            CloseScreenshotUI();
        }
        else
        {
            OpenScreenshotUI();
        }
    }

    private void OpenScreenshotUI()
    {
        Activate();
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.GameStateChanged, GameState.ScreenShotMode);
    }

    private void CloseScreenshotUI()
    {
        Deactivate();
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.GameStateChanged, GameState.Normal);
    }

    #endregion

    #region Initialization Functions
    private void InitializeButtons()
    {
        screenshotButton.interactable = false;
        screenshotButton.targetGraphic.color = disabledColor;
    }
    private void AddButtonListeners()
    {
        directoryButton.onClick.AddListener(SelectDirectoryPath);
        screenshotButton.onClick.AddListener(TakeScreenshot);
        closeButton.onClick.AddListener(OnClickDeactivate);
    }
    private void RemoveButtonListeners()
    {
        directoryButton.onClick.RemoveAllListeners();
        screenshotButton.onClick.RemoveAllListeners();
        closeButton.onClick.RemoveAllListeners();
    }
    #endregion

    #region Event Handlers
    private void OnLocalPlayerObjectSpawned(object obj)
    {
        localPlayerSpawned = true;
        AddButtonListeners();
        if(!useDefaultPath) InitializeButtons();
    }
    private void OnLocalPlayerObjectDestroyed(object obj)
    {
        localPlayerSpawned = false;
        RemoveButtonListeners();
    }
    private void OnClickDeactivate()
    {
        if (Active)
        {
            Deactivate();
        }
    }
    #endregion
}
