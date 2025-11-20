using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using _Colab.Scripts.UI;
using Mirror;
using TMPro;
using UnityEngine.EventSystems;

/// <summary>
/// Main Menu class that is also accessible during gameplay
/// </summary>
public class UIMainMenu : UIPanel
{     
    [SerializeField] private Button serverSelectionButton;
    [SerializeField] private Button closeMenuButton;
    [SerializeField] private Button avatarSelectionButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button disconnectButton;
    [SerializeField] private Button quitGameButton;
    [SerializeField] private Button legalNoticeButton;

    [SerializeField] private UIWindow GameplayHUDPanel;
    [SerializeField] private List<UIPanel> menuPanels;

    private bool localPlayerSpawned = false;

    private void Awake()
    {
        base.Awake();
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectSpawned, HandleLocalPlayerSpawned);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.LocalPlayerObjectDestroyed, HandleLocalPlayerDespawned);
    }

    private void HandleLocalPlayerSpawned(object obj)
    {
        localPlayerSpawned = true;
        var quitButtonText = quitGameButton.GetComponentInChildren<TMP_Text>();
        quitButtonText.text = "Raum verlassen";
        serverSelectionButton.gameObject.SetActive(false);
        closeMenuButton.gameObject.SetActive(true);
    }

    private void HandleLocalPlayerDespawned(object obj)
    {
        localPlayerSpawned = false;
        var quitButtonText = quitGameButton.GetComponentInChildren<TMP_Text>();
        quitButtonText.text = "Beenden";
        serverSelectionButton.gameObject.SetActive(true);
        closeMenuButton.gameObject.SetActive(false);
    }

    #region Unity Methods
    private void Start()
    {
        SetupButtons();
        closeMenuButton.gameObject.SetActive(false);
    }
    
    #endregion

    #region UI Logic
    
    #region Buttons
    private void SetupButtons()
    {
        Debug.Log("Setup Buttons");
        serverSelectionButton.onClick.RemoveAllListeners();
        serverSelectionButton.onClick.AddListener(OpenServerSelectionPanel);

        closeMenuButton.onClick.RemoveAllListeners();
        closeMenuButton.onClick.AddListener(CloseMenuPanel);

        avatarSelectionButton.onClick.RemoveAllListeners();
        avatarSelectionButton.onClick.AddListener(OpenAvatarSelectionPanel);

        quitGameButton.onClick.RemoveAllListeners();
        quitGameButton.onClick.AddListener(QuitGame);

        optionsButton.onClick.RemoveAllListeners();
        optionsButton.onClick.AddListener(OpenOptionsPanel);

        legalNoticeButton.onClick.RemoveAllListeners();
        legalNoticeButton.onClick.AddListener(OpenAboutAppPanel);
        
        disconnectButton.onClick.RemoveAllListeners();
        disconnectButton.onClick.AddListener(DisconnectUser);
    }
    #endregion

    private void DisconnectUser()
    {
        MainManager.Instance.DisconnectGame();
        //EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.LoginPanel, null, true));
    }

    private void CloseMenuPanel()
    {
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.None, null, true));
        GameplayHUDPanel.Activate();
    }

    private void StartGame()
    {
        Debug.Log("Start Game called!");
        //MainManager.Instance.JoinGame();
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.None, null, true));
        serverSelectionButton.gameObject.SetActive(false);
        closeMenuButton.gameObject.SetActive(true);
    }
    private void OpenOptionsPanel()
    {
        CloseMenuPanels();
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.OptionsMenu, null, false));
    }

    private void OpenAvatarSelectionPanel()
    {
        CloseMenuPanels();
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarPreview, null, false));
    }
    private void OpenAboutAppPanel()
    {
        CloseMenuPanels();
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AboutApp, null, false));
    }
    private void OpenServerSelectionPanel()
    {
        CloseMenuPanels();
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel,
            new OpenPanelEventArgs(PanelID.ServerSelectionPanel, null, false));
    }

    private void CloseMenuPanels()
    {
        foreach (var panel in menuPanels)
        {
            if (panel.Active)
            {
                EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.CloseUIPanel, new ClosePanelEventArgs(panel.PanelID, false));
            }
        }
    }
    
    private void QuitGame()
    {
        if (localPlayerSpawned)
        {
            MainManager.Instance.LeaveRoom();
            quitGameButton.GetComponent<ColorButtonElements>().Deselect();
        }
        else
        {
            Application.Quit();
        }
    }
    

    #endregion
}
