using System.Collections;
using System.Collections.Generic;
using _Colab.Scripts.UI;
using UnityEngine;

public class UIPanelManager : MonoBehaviour
{
    public static UIPanelManager Instance;
    public List<UIPanel> UIPanels;
    public PanelID StartOnPanel;

    UIPanel lastOpenedPanel;
    public List<UIPanel> openPanels = new List<UIPanel>();

    public bool UIOpen
    {
        get
        {
            return openPanels.Count > 0;
        }
    }


    private void Awake()
    {
        Instance = this;
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.OpenUIPanel, HanldeOpenUIPanelEvent);
        EventHub.Instance.SubscribeGlobalEvent(EGlobalEvent.CloseUIPanel, HandleCloseUIPanelEvent);
    }
    private void Start()
    {
        StartCoroutine(InitializeStartPanel());
    }
    IEnumerator InitializeStartPanel()
    {
        var versionCheckController = VersionCheckController.Instance;
        var isCurrentVersion = false;
        
        yield return versionCheckController.GetServerVersionNumber(result =>
        {
            isCurrentVersion = Application.version == result.version;
        });
        
        var startPanel = isCurrentVersion ? StartOnPanel : PanelID.VersionCheckPanel;

        yield return startPanel;

        OpenPanel(startPanel, null, true);
    }
    
    private void HanldeOpenUIPanelEvent(object args)
    {
        OpenPanelEventArgs eventArgs = (OpenPanelEventArgs)args;
        OpenPanel(eventArgs.PanelID, eventArgs.Parameter, eventArgs.CloseOtherPanels);
    }
    private void HandleCloseUIPanelEvent(object args)
    {
        ClosePanelEventArgs eventArgs = (ClosePanelEventArgs)args;
        ClosePanel(eventArgs.PanelID, eventArgs.CloseOtherPanels);
    }
    private void OpenPanel(PanelID panelID, object parameter, bool closeAllOtherOpenPanels)
    {
        Debug.Log("Open Panel: " + panelID);
        foreach (UIPanel panel in UIPanels)
        {
            if (panel.PanelID == panelID && !openPanels.Contains(panel))
            {
                lastOpenedPanel = panel;
                panel.Activate(lastOpenedPanel, parameter);
                openPanels.Add(panel);
            }
            else if (openPanels.Contains(panel) && closeAllOtherOpenPanels)
            {
                panel.Deactivate();
                openPanels.Remove(panel);
            }
        }
    }
    private void ClosePanel(PanelID panelID, bool closeAllOtherOpenPanels)
    {
        Debug.Log("Close Panel: " + panelID);
        foreach (UIPanel panel in UIPanels)
        {
            if ((panel.PanelID == panelID || closeAllOtherOpenPanels) && openPanels.Contains(panel))
            {
                panel.Deactivate();
                openPanels.Remove(panel);
            }
        }
    }
}
