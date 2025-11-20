using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles the About App Menu and the individual windows for:
/// data protection, general information and legal notice
/// </summary>
public class UIAboutApp : UIPanel
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI headerGUI;
    [SerializeField] private List<UIMenuWindow> aboutAppWindows = new();
    [Space]
    [SerializeField] private Button generalInformationButton;
    [SerializeField] private Button dataProtectionButton;
    [SerializeField] private Button legalNoticeButton;
    [SerializeField] private Button closeButton;

    private int activeWindowID = 0;

    private void Start()
    {
        SetupButtons();
        InitiateWindows();
    }

    private void ChangeOpenWindow(int nextOpenWindow)
    {
        aboutAppWindows[activeWindowID].Deactivate();
        foreach (UIMenuWindow window in aboutAppWindows) 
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
        foreach (UIMenuWindow window in aboutAppWindows)
        {
            if (window.WindowID == 0)
            {
                window.Activate();
                headerGUI.text = "" + window.WindowTitle;
                activeWindowID = window.WindowID;
            }
            else
            {
                window.Deactivate();
            }
        }
    }
    private void CloseThisUI()
    {
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.CloseUIPanel, new ClosePanelEventArgs(PanelID.AboutApp, false));
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.MainMenu, null, false));
        EventHub.Instance.DispatchGlobalEvent(EGlobalEvent.OpenUIPanel, new OpenPanelEventArgs(PanelID.AvatarPreview, null, false));
    }

    private void SetupButtons()
    {
        generalInformationButton.onClick.RemoveAllListeners();
        generalInformationButton.onClick.AddListener(() => ChangeOpenWindow(0));
        dataProtectionButton.onClick.RemoveAllListeners();
        dataProtectionButton.onClick.AddListener(() => ChangeOpenWindow(1));
        legalNoticeButton.onClick.RemoveAllListeners();
        legalNoticeButton.onClick.AddListener(() => ChangeOpenWindow(2));
        closeButton.onClick.RemoveAllListeners();
        closeButton.onClick.AddListener(CloseThisUI);
    }
}
